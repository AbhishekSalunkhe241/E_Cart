
using System;
using System.Configuration;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using Oracle.ManagedDataAccess.Client;

namespace ECart
{
    public partial class ForgotPassword : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblMessage.Visible = false;
                txtEmail.Text = "";
            }
        }

        protected void btnSendOTP_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(email))
            {
                ShowMessage("Please enter your registered email address.", false);
                return;
            }

            try
            {
                MailAddress address = new MailAddress(email);

                if (address.Address != email)
                {
                    ShowMessage("Please enter a valid email address.", false);
                    return;
                }
            }
            catch
            {
                ShowMessage("Please enter a valid email address.", false);
                return;
            }

            int userId = 0;
            string otp = "";

            try
            {
                using (OracleConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string userQuery = @"
                        SELECT USER_ID
                        FROM EC_USERS
                        WHERE LOWER(EMAIL) = LOWER(:email)
                        AND ROWNUM = 1";

                    using (OracleCommand cmd = new OracleCommand(userQuery, con))
                    {
                        cmd.Parameters.Add("email",
                            OracleDbType.Varchar2).Value = email;

                        object result = cmd.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            ShowMessage(
                                "If this email is registered, an OTP will be sent.",
                                true);
                            return;
                        }

                        userId = Convert.ToInt32(result);
                    }

                    // Generate secure six-digit OTP.
                    otp = GenerateOTP();

                    string otpHash = HashOTP(otp);

                    using (OracleTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            // Invalidate previous unused OTPs.
                            string invalidateQuery = @"
                                UPDATE EC_PASSWORD_RESETS
                                SET IS_USED = 'Y'
                                WHERE USER_ID = :userId
                                AND IS_USED = 'N'";

                            using (OracleCommand cmd = new OracleCommand(
                                invalidateQuery, con))
                            {
                                cmd.Transaction = transaction;

                                cmd.Parameters.Add("userId",
                                    OracleDbType.Int32).Value = userId;

                                cmd.ExecuteNonQuery();
                            }

                            // Insert new OTP.
                            string insertQuery = @"
                                INSERT INTO EC_PASSWORD_RESETS
                                (
                                    RESET_ID,
                                    USER_ID,
                                    OTP_HASH,
                                    EXPIRES_AT,
                                    IS_USED,
                                    CREATED_AT,
                                    ATTEMPTS
                                )
                                VALUES
                                (
                                    EC_PASSWORD_RESETS_SEQ.NEXTVAL,
                                    :userId,
                                    :otpHash,
                                    SYSTIMESTAMP + INTERVAL '5' MINUTE,
                                    'N',
                                    SYSTIMESTAMP,
                                    0
                                )";

                            using (OracleCommand cmd = new OracleCommand(
                                insertQuery, con))
                            {
                                cmd.Transaction = transaction;

                                cmd.Parameters.Add("userId",
                                    OracleDbType.Int32).Value = userId;

                                cmd.Parameters.Add("otpHash",
                                    OracleDbType.Varchar2).Value = otpHash;

                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                // Send OTP using passwordless SMTP relay.
                bool emailSent = SendOTPEmail(email, otp);

                if (!emailSent)
                {
                    InvalidateOTP(userId);
                    return;
                }

                Session["RESET_USER_ID"] = userId;

                txtEmail.Text = "";

                Response.Redirect("VerifyOTP.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "FORGOT PASSWORD ERROR: " + ex.ToString());

                ShowMessage(
                    "Something went wrong. Please try again later.",
                    false);
            }
        }

        // Generate secure six-digit OTP.
        private string GenerateOTP()
        {
            byte[] randomBytes = new byte[4];

            using (RandomNumberGenerator rng =
                RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
            }

            uint randomNumber = BitConverter.ToUInt32(randomBytes, 0);

            return (100000 + (randomNumber % 900000)).ToString();
        }

        // Generate SHA-256 hash of OTP.
        private string HashOTP(string otp)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(otp);
                byte[] hash = sha256.ComputeHash(bytes);

                StringBuilder result = new StringBuilder();

                foreach (byte b in hash)
                {
                    result.Append(b.ToString("x2"));
                }

                return result.ToString();
            }
        }

        // Invalidate OTP if email delivery fails.
        private void InvalidateOTP(int userId)
        {
            try
            {
                using (OracleConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query = @"
                        UPDATE EC_PASSWORD_RESETS
                        SET IS_USED = 'Y'
                        WHERE USER_ID = :userId
                        AND IS_USED = 'N'";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add("userId",
                            OracleDbType.Int32).Value = userId;

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "OTP INVALIDATION ERROR: " + ex.ToString());
            }
        }

        // Send OTP using passwordless SMTP relay.
        private bool SendOTPEmail(string email, string otp)
        {
            try
            {
                string smtpHost =
                    ConfigurationManager.AppSettings["SmtpHost"];

                string smtpPortValue =
                    ConfigurationManager.AppSettings["SmtpPort"];

                string senderEmail =
                    ConfigurationManager.AppSettings["SmtpFrom"];

                string sslValue =
                    ConfigurationManager.AppSettings["SmtpEnableSsl"];

                if (string.IsNullOrWhiteSpace(smtpHost) ||
                    string.IsNullOrWhiteSpace(smtpPortValue) ||
                    string.IsNullOrWhiteSpace(senderEmail))
                {
                    throw new Exception(
                        "SMTP hostname, port, or sender email is missing.");
                }

                int smtpPort;

                if (!int.TryParse(smtpPortValue, out smtpPort))
                {
                    throw new Exception("Invalid SMTP port.");
                }

                bool enableSsl = string.Equals(
                    sslValue,
                    "true",
                    StringComparison.OrdinalIgnoreCase);

                using (MailMessage message = new MailMessage())
                {
                    message.From = new MailAddress(senderEmail);
                    message.To.Add(email);

                    message.Subject = "E-Cart Password Reset OTP";

                    message.Body =
                        "Hello,\n\n" +
                        "Your E-Cart password reset OTP is: " + otp + "\n\n" +
                        "This OTP is valid for 5 minutes.\n\n" +
                        "Do not share this OTP with anyone.\n\n" +
                        "If you did not request a password reset, " +
                        "please ignore this email.\n\n" +
                        "Regards,\nE-Cart Team";

                    message.IsBodyHtml = false;

                    using (SmtpClient smtp =
                        new SmtpClient(smtpHost, smtpPort))
                    {
                        // Passwordless SMTP relay.
                        smtp.UseDefaultCredentials = false;
                        smtp.Credentials = null;

                        smtp.EnableSsl = enableSsl;
                        smtp.DeliveryMethod =
                            SmtpDeliveryMethod.Network;

                        smtp.Timeout = 15000;

                        System.Diagnostics.Debug.WriteLine(
                            "SMTP: Attempting passwordless relay...");

                        smtp.Send(message);

                        System.Diagnostics.Debug.WriteLine(
                            "SMTP: OTP email sent successfully.");
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "SMTP RELAY ERROR: " + ex.ToString());

                ShowMessage(
                    "SMTP ERROR: " + ex.Message,
                    false);

                return false;
            }
        }

        // Display notification.
        private void ShowMessage(string message, bool isSuccess)
        {
            lblMessage.Text = message;
            lblMessage.Visible = true;

            lblMessage.CssClass = isSuccess
                ? "ec-auth-toast ec-auth-toast-success"
                : "ec-auth-toast ec-auth-toast-error";

            int hideDelay = message.StartsWith(
                "SMTP ERROR:",
                StringComparison.OrdinalIgnoreCase) ? 15000 : 2000;

            string script = @"
                setTimeout(function () {
                    var message = document.getElementById('" +
                    lblMessage.ClientID + @"');

                    if (message) {
                        message.style.display = 'none';
                    }
                }, " + hideDelay + @");";

            ClientScript.RegisterStartupScript(
                this.GetType(),
                "HideForgotPasswordMessage",
                script,
                true);
        }
    }
}
