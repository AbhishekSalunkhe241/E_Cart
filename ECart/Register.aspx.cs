
using Oracle.ManagedDataAccess.Client;
using System;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace ECart
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtFullName.Text = "";
                txtEmail.Text = "";
                txtPassword.Text = "";
                txtPhone.Text = "";

                lblMessage.Text = "";
            }

            txtFullName.Attributes["autocomplete"] = "off";
            txtEmail.Attributes["autocomplete"] = "off";
            txtPassword.Attributes["autocomplete"] = "new-password";
            txtPhone.Attributes["autocomplete"] = "off";
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string phone = txtPhone.Text.Trim();

            // Required field validation
            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(phone))
            {
                ShowMessage("Please fill all required fields.");
                return;
            }

            // Email format validation
            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                ShowMessage("Please enter a valid email address.");
                return;
            }

            // Password validation
            if (password.Length < 8)
            {
                ShowMessage("Password must contain at least 8 characters.");
                return;
            }

            // Phone number validation
            if (!Regex.IsMatch(phone, @"^[0-9]{10}$"))
            {
                ShowMessage("Please enter a valid 10-digit phone number.");
                return;
            }

            string hashedPassword = HashPassword(password);

            try
            {
                using (OracleConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    // Check duplicate email in EC_USERS
                    using (OracleCommand cmd = new OracleCommand(
                        @"SELECT COUNT(*)
                          FROM EC_USERS
                          WHERE LOWER(TRIM(EMAIL)) = LOWER(:EMAIL)", con))
                    {
                        cmd.Parameters.Add(
                            "EMAIL", OracleDbType.Varchar2).Value = email;

                        int count = Convert.ToInt32(cmd.ExecuteScalar());

                        if (count > 0)
                        {
                            ShowMessage("This email address is already registered.");
                            return;
                        }
                    }

                    // Check duplicate email in EC_ADMINS
                    using (OracleCommand cmd = new OracleCommand(
                        @"SELECT COUNT(*)
                          FROM EC_ADMINS
                          WHERE LOWER(TRIM(EMAIL)) = LOWER(:EMAIL)", con))
                    {
                        cmd.Parameters.Add(
                            "EMAIL", OracleDbType.Varchar2).Value = email;

                        int count = Convert.ToInt32(cmd.ExecuteScalar());

                        if (count > 0)
                        {
                            ShowMessage("This email address is already registered.");
                            return;
                        }
                    }

                    // Check duplicate phone number in EC_USERS
                    using (OracleCommand cmd = new OracleCommand(
                        @"SELECT COUNT(*)
                          FROM EC_USERS
                          WHERE TRIM(PHONE) = :PHONE", con))
                    {
                        cmd.Parameters.Add(
                            "PHONE", OracleDbType.Varchar2).Value = phone;

                        int count = Convert.ToInt32(cmd.ExecuteScalar());

                        if (count > 0)
                        {
                            ShowMessage("This phone number is already registered.");
                            return;
                        }
                    }

                    // Insert new customer
                    using (OracleTransaction transaction = con.BeginTransaction())
                    {
                        string query = @"
                            INSERT INTO EC_USERS
                            (
                                USER_ID,
                                FULL_NAME,
                                EMAIL,
                                PASSWORD,
                                PHONE,
                                ROLE
                            )
                            VALUES
                            (
                                EC_USERS_SEQ.NEXTVAL,
                                :fullName,
                                :email,
                                :password,
                                :phone,
                                'CUSTOMER'
                            )";

                        using (OracleCommand cmd = new OracleCommand(query, con))
                        {
                            cmd.Transaction = transaction;
                            cmd.BindByName = true;

                            cmd.Parameters.Add(
                                "fullName", OracleDbType.Varchar2).Value = fullName;

                            cmd.Parameters.Add(
                                "email", OracleDbType.Varchar2).Value = email;

                            cmd.Parameters.Add(
                                "password", OracleDbType.Varchar2).Value = hashedPassword;

                            cmd.Parameters.Add(
                                "phone", OracleDbType.Varchar2).Value = phone;

                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                }

                // Registration successful notification
                ShowMessage("Registration successful!", true);

                // Redirect after notification
                string script = @"
                    setTimeout(function () {
                        window.location.href = 'Login.aspx';
                    }, 2200);";

                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "RegisterSuccessRedirect",
                    script,
                    true
                );
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());

                if (ex.Number == 1)
                {
                    ShowMessage(
                        "This email or phone number is already registered.");
                }
                else
                {
                    ShowMessage(
                        "Registration failed. Please try again.");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());

                ShowMessage(
                    "Registration failed. Please try again.");
            }
        }

        // Display toast notification
        private void ShowMessage(string message, bool isSuccess = false)
        {
            lblMessage.Text = message;
            lblMessage.Visible = true;

            string title = isSuccess ? "Success" : "Error";
            string type = isSuccess ? "success" : "error";

            string script =
                "showEcRegisterToast('" + title + "', '" + type + "');";

            ClientScript.RegisterStartupScript(
                this.GetType(),
                "RegisterToast_" + Guid.NewGuid().ToString("N"),
                script,
                true
            );
        }

        // Password hashing using PBKDF2
        private string HashPassword(string password)
        {
            byte[] salt = new byte[16];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(
                password, salt, 100000))
            {
                byte[] hash = pbkdf2.GetBytes(32);

                return Convert.ToBase64String(salt) + ":" +
                       Convert.ToBase64String(hash);
            }
        }
    }
}
