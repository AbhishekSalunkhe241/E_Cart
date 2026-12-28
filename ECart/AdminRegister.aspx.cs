using System;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Web;
using Oracle.ManagedDataAccess.Client;

namespace ECart
{
    public partial class AdminRegister : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtFullName.Text = "";
                txtEmail.Text = "";
                txtPassword.Text = "";
                txtConfirmPassword.Text = "";
                lblMessage.Text = "";
            }

            txtFullName.Attributes["autocomplete"] = "off";
            txtEmail.Attributes["autocomplete"] = "off";
            txtPassword.Attributes["autocomplete"] = "new-password";
            txtConfirmPassword.Attributes["autocomplete"] = "new-password";

            EnforceRegistrationAccess();
        }

        private bool EnforceRegistrationAccess()
        {
            try
            {
                int adminCount = GetAdminCount();
                bool isAuthenticatedAdmin = Session["ADMIN_ID"] != null;

                if (adminCount > 0 && !isAuthenticatedAdmin)
                {
                    pnlRegisterForm.Visible = false;
                    pnlRegistrationLocked.Visible = true;
                    return false;
                }

                pnlRegisterForm.Visible = true;
                pnlRegistrationLocked.Visible = false;

                lblSubtitle.Text = adminCount == 0
                    ? "Register the initial administrator account for E-Cart."
                    : "Create an additional administrator account (authorized admin session).";

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                pnlRegisterForm.Visible = false;
                pnlRegistrationLocked.Visible = true;
                return false;
            }
        }

        private int GetAdminCount()
        {
            using (OracleConnection con = DBConnection.GetConnection())
            {
                con.Open();

                using (OracleCommand cmd = new OracleCommand("SELECT COUNT(*) FROM EC_ADMINS", con))
                {
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!EnforceRegistrationAccess())
            {
                return;
            }

            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                ShowMessage("Please fill in all required fields.", false);
                return;
            }

            if (fullName.Length > 100)
            {
                ShowMessage("Full name cannot exceed 100 characters.", false);
                return;
            }

            if (email.Length > 150 || !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                ShowMessage("Please enter a valid email address.", false);
                return;
            }

            if (password.Length < 8)
            {
                ShowMessage("Password must contain at least 8 characters.", false);
                return;
            }

            if (!string.Equals(password, confirmPassword, StringComparison.Ordinal))
            {
                ShowMessage("Password and Confirm Password do not match.", false);
                return;
            }

            string hashedPassword = HashPassword(password);

            try
            {
                using (OracleConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    using (OracleTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            // Re-verify inside transaction to prevent concurrent initial registrations
                            bool isAuthenticatedAdmin = Session["ADMIN_ID"] != null;
                            using (OracleCommand countCmd = new OracleCommand("SELECT COUNT(*) FROM EC_ADMINS", con))
                            {
                                countCmd.Transaction = transaction;
                                int currentAdmins = Convert.ToInt32(countCmd.ExecuteScalar());

                                if (currentAdmins > 0 && !isAuthenticatedAdmin)
                                {
                                    transaction.Rollback();
                                    pnlRegisterForm.Visible = false;
                                    pnlRegistrationLocked.Visible = true;
                                    return;
                                }
                            }

                            // Prevent duplicate email registration
                            using (OracleCommand dupCmd = new OracleCommand(
                                @"SELECT COUNT(*) FROM EC_ADMINS WHERE LOWER(EMAIL) = LOWER(:email)", con))
                            {
                                dupCmd.Transaction = transaction;
                                dupCmd.BindByName = true;
                                dupCmd.Parameters.Add("email", OracleDbType.Varchar2).Value = email;

                                if (Convert.ToInt32(dupCmd.ExecuteScalar()) > 0)
                                {
                                    transaction.Rollback();
                                    ShowMessage("This email address is already registered as an admin.", false);
                                    return;
                                }
                            }

                            string insertQuery = @"
                                INSERT INTO EC_ADMINS
                                (
                                    ADMIN_ID,
                                    FULL_NAME,
                                    EMAIL,
                                    PASSWORD,
                                    CREATED_AT
                                )
                                VALUES
                                (
                                    EC_ADMINS_SEQ.NEXTVAL,
                                    :fullName,
                                    :email,
                                    :password,
                                    CURRENT_TIMESTAMP
                                )";

                            using (OracleCommand insertCmd = new OracleCommand(insertQuery, con))
                            {
                                insertCmd.Transaction = transaction;
                                insertCmd.BindByName = true;
                                insertCmd.Parameters.Add("fullName", OracleDbType.Varchar2).Value = fullName;
                                insertCmd.Parameters.Add("email", OracleDbType.Varchar2).Value = email;
                                insertCmd.Parameters.Add("password", OracleDbType.Varchar2).Value = hashedPassword;

                                insertCmd.ExecuteNonQuery();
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

                string script = @"
                    var container = document.querySelector('.register-box');
                    var loader = document.getElementById('redirectLoader');
                    loader.style.width = container.offsetWidth + 'px';
                    loader.style.height = container.offsetHeight + 'px';
                    container.style.display = 'none';
                    loader.style.display = 'flex';
                    var count = 3;
                    var timer = setInterval(function () {
                        count--;
                        document.getElementById('countdown').innerText = count;
                        if (count <= 0) {
                            clearInterval(timer);
                            window.location.href = 'Login.aspx';
                        }
                    }, 1000);";

                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "AdminRegisterRedirect",
                    script,
                    true);
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                ShowMessage(
                    ex.Number == 1
                        ? "This email address is already registered."
                        : "Registration failed. Please try again.",
                    false);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                ShowMessage("Unable to complete registration. Please try again.", false);
            }
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            lblMessage.Text = HttpUtility.HtmlEncode(message);
            lblMessage.CssClass = isSuccess
                ? "ec-alert ec-alert-success text-center"
                : "ec-alert ec-alert-danger text-center";
        }

        // PBKDF2 hashing matching Login.aspx.cs and Register.aspx.cs
        private string HashPassword(string password)
        {
            byte[] salt = new byte[16];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100000))
            {
                byte[] hash = pbkdf2.GetBytes(32);
                return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
            }
        }
    }
}
