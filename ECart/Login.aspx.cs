
using System;
using System.Security.Cryptography;
using Oracle.ManagedDataAccess.Client;

namespace ECart
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtEmail.Text = string.Empty;
                txtPassword.Text = string.Empty;

                lblMessage.Text = "";
            }

            txtEmail.Attributes["autocomplete"] = "off";
            txtPassword.Attributes["autocomplete"] = "off";
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string email =
                Request.Form[txtEmail.UniqueID]?.Trim() ?? "";

            string password =
                Request.Form[txtPassword.UniqueID] ?? "";

            // Validate before accessing the database.
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                ShowMessage("Please enter email and password.");
                return;
            }

            try
            {
                string loginQuery = @"
                    SELECT PRIORITY, ACCOUNT_TYPE, ACCOUNT_ID,
                           FULL_NAME, PASSWORD
                    FROM
                    (
                        SELECT
                            1 AS PRIORITY,
                            'CUSTOMER' AS ACCOUNT_TYPE,
                            USER_ID AS ACCOUNT_ID,
                            FULL_NAME,
                            PASSWORD
                        FROM EC_USERS
                        WHERE LOWER(EMAIL) = LOWER(:email)

                        UNION ALL

                        SELECT
                            2 AS PRIORITY,
                            'ADMIN' AS ACCOUNT_TYPE,
                            ADMIN_ID AS ACCOUNT_ID,
                            FULL_NAME,
                            PASSWORD
                        FROM EC_ADMINS
                        WHERE LOWER(EMAIL) = LOWER(:email)
                    )
                    ORDER BY PRIORITY";

                string accountType;
                string fullName;
                string storedPassword;
                int accountId;

                using (OracleConnection con =
                    DBConnection.GetConnection())
                {
                    con.Open();

                    using (OracleCommand cmd =
                        new OracleCommand(loginQuery, con))
                    {
                        cmd.BindByName = true;

                        cmd.Parameters.Add(
                            "email",
                            OracleDbType.Varchar2).Value = email;

                        using (OracleDataReader reader =
                            cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                ShowMessage(
                                    "Invalid email or password.");
                                return;
                            }

                            accountType =
                                reader["ACCOUNT_TYPE"].ToString();

                            accountId =
                                Convert.ToInt32(reader["ACCOUNT_ID"]);

                            fullName =
                                reader["FULL_NAME"].ToString();

                            storedPassword =
                                reader["PASSWORD"].ToString();
                        }
                    }
                }

                // Verify password.
                if (!VerifyPassword(password, storedPassword))
                {
                    ShowMessage("Invalid email or password.");
                    return;
                }

                // Create login session.
                Session.Clear();

                if (accountType == "CUSTOMER")
                {
                    Session["USER_ID"] = accountId;
                    Session["FULL_NAME"] = fullName;

                    ShowRedirect(
                        "Login successful!",
                        "Default.aspx");
                }
                else
                {
                    Session["ADMIN_ID"] = accountId;
                    Session["FULL_NAME"] = fullName;

                    ShowRedirect(
                        "Admin login successful!",
                        "AdminDashboard.aspx");
                }
            }
            catch (Exception)
            {
                ShowMessage(
                    "Something went wrong. Please try again.");
            }
        }

        // Verify existing E-Cart PBKDF2 password format.
        private bool VerifyPassword(
            string enteredPassword,
            string storedPassword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(storedPassword))
                    return false;

                string[] parts = storedPassword.Split(':');

                if (parts.Length != 2)
                    return false;

                byte[] salt =
                    Convert.FromBase64String(parts[0]);

                byte[] storedHash =
                    Convert.FromBase64String(parts[1]);

                if (salt.Length != 16 ||
                    storedHash.Length != 32)
                    return false;

                // First check SHA-256 (used by password reset).
                using (var pbkdf2 = new Rfc2898DeriveBytes(
                    enteredPassword,
                    salt,
                    100000,
                    HashAlgorithmName.SHA256))
                {
                    byte[] enteredHash =
                        pbkdf2.GetBytes(32);

                    int difference = 0;

                    for (int i = 0; i < storedHash.Length; i++)
                    {
                        difference |=
                            enteredHash[i] ^ storedHash[i];
                    }

                    if (difference == 0)
                        return true;
                }

                // Then check SHA-1 (used by existing registration).
                using (var pbkdf2 = new Rfc2898DeriveBytes(
                    enteredPassword,
                    salt,
                    100000,
                    HashAlgorithmName.SHA1))
                {
                    byte[] enteredHash =
                        pbkdf2.GetBytes(32);

                    int difference = 0;

                    for (int i = 0; i < storedHash.Length; i++)
                    {
                        difference |=
                            enteredHash[i] ^ storedHash[i];
                    }

                    return difference == 0;
                }
            }
            catch
            {
                return false;
            }
        }

        // Display error toast notification.
        private void ShowMessage(string message)
        {
            lblMessage.Visible = true;
            lblMessage.Text = message;

            string script =
                "showEcLoginToast('Error', 'error');";

            ClientScript.RegisterStartupScript(
                this.GetType(),
                "ShowLoginErrorToast",
                script,
                true);
        }

        // Display success toast and redirect.
        private void ShowRedirect(string message, string page)
        {
            lblMessage.Visible = true;
            lblMessage.Text = message;

            string safePage =
                System.Web.HttpUtility.JavaScriptStringEncode(page);

            string script = @"
                showEcLoginToast('Success', 'success');

                setTimeout(function () {
                    window.location.href = '" +
                    safePage + @"';
                }, 700);";

            ClientScript.RegisterStartupScript(
                this.GetType(),
                "LoginRedirect",
                script,
                true);
        }
    }
}
