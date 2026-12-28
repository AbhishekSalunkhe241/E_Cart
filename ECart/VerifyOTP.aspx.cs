
using Oracle.ManagedDataAccess.Client;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Web.UI;

namespace ECart
{
    public partial class VerifyOTP : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["RESET_USER_ID"] == null)
            {
                Response.Redirect("ForgotPassword.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                txtOTP.Text = "";
                lblMessage.Text = "";
                lblMessage.Visible = false;
            }

            // Get actual remaining OTP time from Oracle.
            int remainingSeconds = GetRemainingOtpSeconds();

            // Initialize countdown using the database expiry.
            string script =
                "startOtpCountdown(" +
                remainingSeconds.ToString() +
                ", '" + btnVerifyOTP.ClientID + "');";

            ClientScript.RegisterStartupScript(
                this.GetType(),
                "StartOtpCountdown",
                script,
                true
            );
        }

        // Get remaining OTP validity from Oracle.
        private int GetRemainingOtpSeconds()
        {
            try
            {
                int userId = Convert.ToInt32(
                    Session["RESET_USER_ID"]
                );

                using (OracleConnection con =
                    DBConnection.GetConnection())
                {
                    con.Open();

                    string query = @"
                        SELECT GREATEST(
                            0,
                            CEIL(
                                (CAST(EXPIRES_AT AS DATE) - SYSDATE)
                                * 86400
                            )
                        ) AS REMAINING_SECONDS
                        FROM
                        (
                            SELECT EXPIRES_AT
                            FROM EC_PASSWORD_RESETS
                            WHERE USER_ID = :userId
                              AND IS_USED = 'N'
                            ORDER BY RESET_ID DESC
                        )
                        WHERE ROWNUM = 1";

                    using (OracleCommand cmd =
                        new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(
                            "userId",
                            OracleDbType.Int32
                        ).Value = userId;

                        object result = cmd.ExecuteScalar();

                        if (result == null ||
                            result == DBNull.Value)
                        {
                            return 0;
                        }

                        return Math.Max(
                            0,
                            Convert.ToInt32(result)
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "OTP TIMER ERROR: " + ex.ToString()
                );

                return 0;
            }
        }

        protected void btnVerifyOTP_Click(object sender, EventArgs e)
        {
            string otp = txtOTP.Text.Trim();

            if (otp.Length != 6 || !IsSixDigitNumber(otp))
            {
                ShowMessage("Please enter a valid 6-digit OTP.");
                return;
            }

            int userId = Convert.ToInt32(
                Session["RESET_USER_ID"]
            );

            string enteredOtpHash = HashOTP(otp);

            try
            {
                using (OracleConnection con =
                    DBConnection.GetConnection())
                {
                    con.Open();

                    using (OracleTransaction transaction =
                        con.BeginTransaction())
                    {
                        try
                        {
                            // Step 1: Find latest unused OTP.
                            int resetId = 0;

                            string latestQuery = @"
                                SELECT RESET_ID
                                FROM
                                (
                                    SELECT RESET_ID
                                    FROM EC_PASSWORD_RESETS
                                    WHERE USER_ID = :userId
                                      AND IS_USED = 'N'
                                    ORDER BY RESET_ID DESC
                                )
                                WHERE ROWNUM = 1";

                            using (OracleCommand cmd =
                                new OracleCommand(
                                    latestQuery, con))
                            {
                                cmd.Transaction = transaction;

                                cmd.Parameters.Add(
                                    ":userId",
                                    OracleDbType.Int32
                                ).Value = userId;

                                object result = cmd.ExecuteScalar();

                                if (result == null ||
                                    result == DBNull.Value)
                                {
                                    transaction.Rollback();

                                    ShowMessage(
                                        "OTP is invalid or expired. Please request a new OTP."
                                    );

                                    return;
                                }

                                resetId = Convert.ToInt32(result);
                            }

                            // Step 2: Lock OTP record.
                            string verifyQuery = @"
                                SELECT RESET_ID,
                                       OTP_HASH,
                                       ATTEMPTS,
                                       CASE
                                           WHEN EXPIRES_AT > SYSTIMESTAMP
                                           THEN 1
                                           ELSE 0
                                       END AS OTP_VALID
                                FROM EC_PASSWORD_RESETS
                                WHERE RESET_ID = :resetId
                                  AND USER_ID = :userId
                                  AND IS_USED = 'N'
                                FOR UPDATE";

                            string storedOtpHash = "";

                            int attempts = 0;
                            int otpValid = 0;

                            bool recordFound = false;

                            using (OracleCommand cmd =
                                new OracleCommand(
                                    verifyQuery, con))
                            {
                                cmd.Transaction = transaction;

                                cmd.Parameters.Add(
                                    ":resetId",
                                    OracleDbType.Int32
                                ).Value = resetId;

                                cmd.Parameters.Add(
                                    ":userId",
                                    OracleDbType.Int32
                                ).Value = userId;

                                using (OracleDataReader reader =
                                    cmd.ExecuteReader())
                                {
                                    if (reader.Read())
                                    {
                                        recordFound = true;

                                        storedOtpHash =
                                            reader["OTP_HASH"].ToString();

                                        attempts =
                                            Convert.ToInt32(
                                                reader["ATTEMPTS"]
                                            );

                                        otpValid =
                                            Convert.ToInt32(
                                                reader["OTP_VALID"]
                                            );
                                    }
                                }
                            }

                            if (!recordFound)
                            {
                                transaction.Rollback();

                                ShowMessage(
                                    "OTP is invalid or expired. Please request a new OTP."
                                );

                                return;
                            }

                            // Maximum five attempts.
                            if (attempts >= 5)
                            {
                                MarkOTPUsed(
                                    con,
                                    transaction,
                                    resetId
                                );

                                transaction.Commit();

                                ShowMessage(
                                    "Maximum OTP attempts exceeded. Please request a new OTP."
                                );

                                return;
                            }

                            // Check database expiry.
                            if (otpValid == 0)
                            {
                                MarkOTPUsed(
                                    con,
                                    transaction,
                                    resetId
                                );

                                transaction.Commit();

                                ShowMessage(
                                    "OTP has expired. Please request a new OTP."
                                );

                                return;
                            }

                            // Verify entered OTP.
                            if (!string.Equals(
                                enteredOtpHash,
                                storedOtpHash,
                                StringComparison.OrdinalIgnoreCase))
                            {
                                int newAttempts = attempts + 1;

                                string updateQuery = @"
                                    UPDATE EC_PASSWORD_RESETS
                                    SET ATTEMPTS = :attempts,
                                        IS_USED =
                                            CASE
                                                WHEN :attempts >= 5
                                                THEN 'Y'
                                                ELSE 'N'
                                            END
                                    WHERE RESET_ID = :resetId";

                                using (OracleCommand cmd =
                                    new OracleCommand(
                                        updateQuery, con))
                                {
                                    cmd.Transaction = transaction;

                                    cmd.Parameters.Add(
                                        ":attempts",
                                        OracleDbType.Int32
                                    ).Value = newAttempts;

                                    cmd.Parameters.Add(
                                        ":resetId",
                                        OracleDbType.Int32
                                    ).Value = resetId;

                                    cmd.ExecuteNonQuery();
                                }

                                transaction.Commit();

                                if (newAttempts >= 5)
                                {
                                    ShowMessage(
                                        "Maximum OTP attempts exceeded. Please request a new OTP."
                                    );
                                }
                                else
                                {
                                    ShowMessage(
                                        "Incorrect OTP. " +
                                        (5 - newAttempts) +
                                        " attempts remaining."
                                    );
                                }

                                return;
                            }

                            // OTP correct. Mark it as used.
                            MarkOTPUsed(
                                con,
                                transaction,
                                resetId
                            );

                            transaction.Commit();

                            Session["VERIFIED_RESET_USER_ID"] =
                                userId;

                            Response.Redirect(
                                "ResetPassword.aspx",
                                false
                            );

                            Context.ApplicationInstance.CompleteRequest();
                        }
                        catch
                        {
                            try
                            {
                                transaction.Rollback();
                            }
                            catch
                            {
                                // Ignore rollback errors.
                            }

                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "VERIFY OTP ERROR: " + ex.ToString()
                );

                ShowMessage(
                    "Something went wrong while verifying OTP. Please try again."
                );
            }
        }

        // Mark OTP as used.
        private void MarkOTPUsed(
            OracleConnection con,
            OracleTransaction transaction,
            int resetId)
        {
            string query = @"
                UPDATE EC_PASSWORD_RESETS
                SET IS_USED = 'Y'
                WHERE RESET_ID = :resetId";

            using (OracleCommand cmd =
                new OracleCommand(query, con))
            {
                cmd.Transaction = transaction;

                cmd.Parameters.Add(
                    ":resetId",
                    OracleDbType.Int32
                ).Value = resetId;

                cmd.ExecuteNonQuery();
            }
        }

        // SHA-256 OTP hashing.
        private string HashOTP(string otp)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(otp);

                byte[] hash = sha256.ComputeHash(bytes);

                StringBuilder builder = new StringBuilder();

                foreach (byte b in hash)
                {
                    builder.Append(b.ToString("x2"));
                }

                return builder.ToString();
            }
        }

        // Validate six-digit OTP.
        private bool IsSixDigitNumber(string value)
        {
            foreach (char c in value)
            {
                if (c < '0' || c > '9')
                {
                    return false;
                }
            }

            return true;
        }

        // Display error notification.
        private void ShowMessage(string message)
        {
            lblMessage.Text = message;
            lblMessage.Visible = true;

            lblMessage.CssClass =
                "ec-auth-toast ec-auth-toast-error";

            lblMessage.Style["display"] = "block";

            string script = @"
                setTimeout(function () {
                    var message =
                        document.getElementById('" +
                        lblMessage.ClientID + @"');

                    if (message) {
                        message.style.display = 'none';
                    }
                }, 2000);";

            ClientScript.RegisterStartupScript(
       this.GetType(),
       "HideOTPMessage",
       script,
       true
   );
        }
    }
}
