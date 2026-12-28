
using System;
using System.Security.Cryptography;
using System.Text;
using Oracle.ManagedDataAccess.Client;

namespace ECart
{
    public partial class ResetPassword : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["VERIFIED_RESET_USER_ID"] == null)
            {
                Response.Redirect("ForgotPassword.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                lblMessage.Visible = false;
                txtNewPassword.Text = "";
                txtConfirmPassword.Text = "";
            }
        }

        protected void btnResetPassword_Click(object sender, EventArgs e)
        {
            if (Session["VERIFIED_RESET_USER_ID"] == null)
            {
                Response.Redirect("ForgotPassword.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(newPassword) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                ShowMessage("Please enter and confirm your new password.", false);
                return;
            }

            if (newPassword.Length < 8)
            {
                ShowMessage("Password must contain at least 8 characters.", false);
                return;
            }

            if (newPassword != confirmPassword)
            {
                ShowMessage("Passwords do not match.", false);
                return;
            }

            try
            {
                int userId = Convert.ToInt32(
                    Session["VERIFIED_RESET_USER_ID"]);

                // Generate a secure random 16-byte salt.
                byte[] salt = new byte[16];

                using (RandomNumberGenerator rng =
                    RandomNumberGenerator.Create())
                {
                    rng.GetBytes(salt);
                }

                // Generate PBKDF2 password hash.
                byte[] passwordHash;

                using (Rfc2898DeriveBytes pbkdf2 =
                    new Rfc2898DeriveBytes(
                        newPassword,
                        salt,
                        100000,
                        HashAlgorithmName.SHA256))
                {
                    passwordHash = pbkdf2.GetBytes(32);
                }

                // Store salt and hash in the existing format.
                string storedPassword =
                    Convert.ToBase64String(salt) + ":" +
                    Convert.ToBase64String(passwordHash);

                using (OracleConnection con =
                    DBConnection.GetConnection())
                {
                    con.Open();

                    string query = @"
                        UPDATE EC_USERS
                        SET PASSWORD = :password
                        WHERE USER_ID = :userId";

                    using (OracleCommand cmd =
                        new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(
                            "password",
                            OracleDbType.Varchar2).Value = storedPassword;

                        cmd.Parameters.Add(
                            "userId",
                            OracleDbType.Int32).Value = userId;

                        int rowsUpdated = cmd.ExecuteNonQuery();

                        if (rowsUpdated == 0)
                        {
                            ShowMessage(
                                "Unable to reset password. Please try again.",
                                false);
                            return;
                        }
                    }
                }

                // Clear password reset sessions after success.
                Session.Remove("VERIFIED_RESET_USER_ID");
                Session.Remove("RESET_USER_ID");

                txtNewPassword.Text = "";
                txtConfirmPassword.Text = "";

                ShowMessage(
                    "Your password has been reset successfully!",
                    true);

                // Redirect to Login after showing success notification.
                string script = @"
                    setTimeout(function () {
                        window.location.href = 'Login.aspx';
                    }, 2200);";

                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "ResetPasswordRedirect",
                    script,
                    true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "RESET PASSWORD ERROR: " + ex.ToString());

                ShowMessage(
                    "Something went wrong. Please try again later.",
                    false);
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

            string script = @"
                setTimeout(function () {
                    var message = document.getElementById('" +
                    lblMessage.ClientID + @"');

                    if (message) {
                        message.style.display = 'none';
                    }
                }, 2500);";

            ClientScript.RegisterStartupScript(
                this.GetType(),
                "HideResetPasswordMessage",
                script,
                true);
        }
    }
}
