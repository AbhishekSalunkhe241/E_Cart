
using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace ECart
{
    public partial class Checkout : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["USER_ID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            int userId = Convert.ToInt32(Session["USER_ID"]);

            if (!HasCartProducts(userId))
            {
                Response.Redirect("Cart.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadAddresses();
            }
        }

        // Check whether cart contains products
        private bool HasCartProducts(int userId)
        {
            using (OracleConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string query = @"
                    SELECT COUNT(*)
                    FROM EC_CART
                    WHERE USER_ID = :userId";

                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    cmd.Parameters.Add(
                        "userId", OracleDbType.Int32).Value = userId;

                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        // Load all saved addresses
        private void LoadAddresses()
        {
            int userId = Convert.ToInt32(Session["USER_ID"]);

            DataTable dt = new DataTable();

            using (OracleConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string query = @"
                    SELECT ADDRESS_ID,
                           FULL_NAME,
                           PHONE,
                           ADDRESS_LINE,
                           CITY,
                           STATE,
                           PINCODE,
                           IS_DEFAULT
                    FROM EC_ADDRESSES
                    WHERE USER_ID = :userId
                    ORDER BY
                        CASE WHEN IS_DEFAULT = 'Y' THEN 0 ELSE 1 END,
                        ADDRESS_ID DESC";

                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    cmd.Parameters.Add(
                        "userId", OracleDbType.Int32).Value = userId;

                    using (OracleDataAdapter adapter =
                        new OracleDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }

            // Select default address initially
            if (Session["SELECTED_ADDRESS_ID"] == null ||
                !AddressBelongsToUser(
                    Convert.ToInt32(Session["SELECTED_ADDRESS_ID"]), userId))
            {
                DataRow[] defaultRows =
                    dt.Select("IS_DEFAULT = 'Y'");

                if (defaultRows.Length > 0)
                {
                    Session["SELECTED_ADDRESS_ID"] =
                        Convert.ToInt32(defaultRows[0]["ADDRESS_ID"]);
                }
                else if (dt.Rows.Count > 0)
                {
                    Session["SELECTED_ADDRESS_ID"] =
                        Convert.ToInt32(dt.Rows[0]["ADDRESS_ID"]);
                }
            }

            int selectedId = Session["SELECTED_ADDRESS_ID"] == null
                ? 0
                : Convert.ToInt32(Session["SELECTED_ADDRESS_ID"]);

            dt.Columns.Add("IS_SELECTED", typeof(bool));

            foreach (DataRow row in dt.Rows)
            {
                row["IS_SELECTED"] =
                    Convert.ToInt32(row["ADDRESS_ID"]) == selectedId;
            }

            rptAddresses.DataSource = dt;
            rptAddresses.DataBind();

            pnlNoAddress.Visible = dt.Rows.Count == 0;

            // Continue only when an address is selected
            btnContinue.Enabled = selectedId > 0;

            if (dt.Rows.Count == 0)
            {
                Session.Remove("SELECTED_ADDRESS_ID");
            }
        }

        // Verify address ownership
        private bool AddressBelongsToUser(int addressId, int userId)
        {
            using (OracleConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string query = @"
                    SELECT COUNT(*)
                    FROM EC_ADDRESSES
                    WHERE ADDRESS_ID = :addressId
                    AND USER_ID = :userId";

                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    cmd.Parameters.Add(
                        "addressId", OracleDbType.Int32).Value = addressId;

                    cmd.Parameters.Add(
                        "userId", OracleDbType.Int32).Value = userId;

                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        // Handle address selection and editing
        protected void rptAddresses_ItemCommand(
            object source, RepeaterCommandEventArgs e)
        {
            int userId = Convert.ToInt32(Session["USER_ID"]);

            int addressId;

            if (!int.TryParse(e.CommandArgument.ToString(), out addressId))
            {
                return;
            }

            if (!AddressBelongsToUser(addressId, userId))
            {
                lblMessage.Text = "Invalid delivery address.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (e.CommandName == "SelectAddress")
            {
                Session["SELECTED_ADDRESS_ID"] = addressId;

                pnlAddressForm.Visible = false;

                LoadAddresses();

                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "Delivery address selected successfully.";
            }
            else if (e.CommandName == "EditAddress")
            {
                LoadAddressForEdit(addressId);
            }
        }

        // Load existing address into edit form
        private void LoadAddressForEdit(int addressId)
        {
            int userId = Convert.ToInt32(Session["USER_ID"]);

            using (OracleConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string query = @"
                    SELECT ADDRESS_ID,
                           FULL_NAME,
                           PHONE,
                           ADDRESS_LINE,
                           CITY,
                           STATE,
                           PINCODE,
                           IS_DEFAULT
                    FROM EC_ADDRESSES
                    WHERE ADDRESS_ID = :addressId
                    AND USER_ID = :userId";

                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    cmd.Parameters.Add(
                        "addressId", OracleDbType.Int32).Value = addressId;

                    cmd.Parameters.Add(
                        "userId", OracleDbType.Int32).Value = userId;

                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            hfAddressId.Value =
                                reader["ADDRESS_ID"].ToString();

                            txtFullName.Text =
                                reader["FULL_NAME"].ToString();

                            txtPhone.Text =
                                reader["PHONE"].ToString();

                            txtAddress.Text =
                                reader["ADDRESS_LINE"].ToString();

                            txtCity.Text =
                                reader["CITY"].ToString();

                            txtState.Text =
                                reader["STATE"].ToString();

                            txtPincode.Text =
                                reader["PINCODE"].ToString();

                            chkDefaultAddress.Checked =
                                reader["IS_DEFAULT"].ToString() == "Y";

                            lblFormTitle.Text = "Edit Delivery Address";

                            btnSaveAddress.Text = "Update Address";

                            pnlAddressForm.Visible = true;

                            lblMessage.Text = "";
                        }
                    }
                }
            }
        }

        // Open new address form
        protected void btnAddNewAddress_Click(object sender, EventArgs e)
        {
            ClearAddressForm();

            lblFormTitle.Text = "Add New Address";

            btnSaveAddress.Text = "Save Address";

            pnlAddressForm.Visible = true;

            lblMessage.Text = "";
        }

        // Save or update address
        protected void btnSaveAddress_Click(object sender, EventArgs e)
        {
            int userId = Convert.ToInt32(Session["USER_ID"]);

            string fullName = txtFullName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string address = txtAddress.Text.Trim();
            string city = txtCity.Text.Trim();
            string state = txtState.Text.Trim();
            string pincode = txtPincode.Text.Trim();

            // Validate required fields
            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(address) ||
                string.IsNullOrWhiteSpace(city) ||
                string.IsNullOrWhiteSpace(state) ||
                string.IsNullOrWhiteSpace(pincode))
            {
                ShowError("Please fill all address fields.");
                return;
            }

            if (!Regex.IsMatch(phone, @"^\d{10,15}$"))
            {
                ShowError("Enter a valid phone number.");
                return;
            }

            if (!Regex.IsMatch(pincode, @"^\d{6}$"))
            {
                ShowError("Enter a valid 6-digit PIN code.");
                return;
            }

            bool isEditing = !string.IsNullOrWhiteSpace(hfAddressId.Value);

            int addressId = 0;

            if (isEditing)
            {
                if (!int.TryParse(hfAddressId.Value, out addressId) ||
                    !AddressBelongsToUser(addressId, userId))
                {
                    ShowError("Invalid address selected.");
                    return;
                }
            }

            using (OracleConnection con = DBConnection.GetConnection())
            {
                con.Open();

                OracleTransaction transaction = con.BeginTransaction();

                try
                {
                    int existingAddressCount;

                    using (OracleCommand cmd = new OracleCommand(
                        @"SELECT COUNT(*)
                          FROM EC_ADDRESSES
                          WHERE USER_ID = :userId", con))
                    {
                        cmd.Transaction = transaction;

                        cmd.Parameters.Add(
                            "userId", OracleDbType.Int32).Value = userId;

                        existingAddressCount =
                            Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    bool makeDefault =
                        chkDefaultAddress.Checked ||
                        existingAddressCount == 0;

                    // If setting default, remove old default first
                    if (makeDefault)
                    {
                        using (OracleCommand cmd = new OracleCommand(
                            @"UPDATE EC_ADDRESSES
                              SET IS_DEFAULT = 'N'
                              WHERE USER_ID = :userId", con))
                        {
                            cmd.Transaction = transaction;

                            cmd.Parameters.Add(
                                "userId", OracleDbType.Int32).Value = userId;

                            cmd.ExecuteNonQuery();
                        }
                    }

                    if (isEditing)
                    {
                        // Update existing address
                        string updateQuery = @"
                            UPDATE EC_ADDRESSES
                            SET FULL_NAME = :fullName,
                                PHONE = :phone,
                                ADDRESS_LINE = :address,
                                CITY = :city,
                                STATE = :state,
                                PINCODE = :pincode,
                                IS_DEFAULT = :isDefault
                            WHERE ADDRESS_ID = :addressId
                            AND USER_ID = :userId";

                        using (OracleCommand cmd =
                            new OracleCommand(updateQuery, con))
                        {
                            cmd.Transaction = transaction;

                            cmd.Parameters.Add(
                                "fullName", OracleDbType.Varchar2).Value = fullName;

                            cmd.Parameters.Add(
                                "phone", OracleDbType.Varchar2).Value = phone;

                            cmd.Parameters.Add(
                                "address", OracleDbType.Varchar2).Value = address;

                            cmd.Parameters.Add(
                                "city", OracleDbType.Varchar2).Value = city;

                            cmd.Parameters.Add(
                                "state", OracleDbType.Varchar2).Value = state;

                            cmd.Parameters.Add(
                                "pincode", OracleDbType.Varchar2).Value = pincode;

                            cmd.Parameters.Add(
                                "isDefault", OracleDbType.Char).Value =
                                makeDefault ? "Y" : "N";

                            cmd.Parameters.Add(
                                "addressId", OracleDbType.Int32).Value = addressId;

                            cmd.Parameters.Add(
                                "userId", OracleDbType.Int32).Value = userId;

                            if (cmd.ExecuteNonQuery() == 0)
                            {
                                throw new Exception("Address update failed.");
                            }
                        }
                    }
                    else
                    {
                        // Insert new address
                        string insertQuery = @"
                            INSERT INTO EC_ADDRESSES
                            (
                                ADDRESS_ID,
                                USER_ID,
                                FULL_NAME,
                                PHONE,
                                ADDRESS_LINE,
                                CITY,
                                STATE,
                                PINCODE,
                                IS_DEFAULT
                            )
                            VALUES
                            (
                                EC_ADDRESSES_SEQ.NEXTVAL,
                                :userId,
                                :fullName,
                                :phone,
                                :address,
                                :city,
                                :state,
                                :pincode,
                                :isDefault
                            )";

                        using (OracleCommand cmd =
                            new OracleCommand(insertQuery, con))
                        {
                            cmd.Transaction = transaction;

                            cmd.Parameters.Add(
                                "userId", OracleDbType.Int32).Value = userId;

                            cmd.Parameters.Add(
                                "fullName", OracleDbType.Varchar2).Value = fullName;

                            cmd.Parameters.Add(
                                "phone", OracleDbType.Varchar2).Value = phone;

                            cmd.Parameters.Add(
                                "address", OracleDbType.Varchar2).Value = address;

                            cmd.Parameters.Add(
                                "city", OracleDbType.Varchar2).Value = city;

                            cmd.Parameters.Add(
                                "state", OracleDbType.Varchar2).Value = state;

                            cmd.Parameters.Add(
                                "pincode", OracleDbType.Varchar2).Value = pincode;

                            cmd.Parameters.Add(
                                "isDefault", OracleDbType.Char).Value =
                                makeDefault ? "Y" : "N";

                            cmd.ExecuteNonQuery();
                        }

                        // Get newly created address ID
                        using (OracleCommand cmd = new OracleCommand(
                            "SELECT EC_ADDRESSES_SEQ.CURRVAL FROM DUAL", con))
                        {
                            cmd.Transaction = transaction;

                            addressId = Convert.ToInt32(
                                cmd.ExecuteScalar());
                        }
                    }

                    transaction.Commit();

                    Session["SELECTED_ADDRESS_ID"] = addressId;

                    pnlAddressForm.Visible = false;

                    ClearAddressForm();

                    LoadAddresses();

                    lblMessage.ForeColor = System.Drawing.Color.Green;

                    lblMessage.Text = isEditing
                        ? "Address updated successfully."
                        : "New address saved successfully.";
                }
                catch (Exception)
                {
                    transaction.Rollback();

                    ShowError(
                        "Unable to save address. Please try again.");
                }
                finally
                {
                    transaction.Dispose();
                }
            }
        }

        // Cancel address form
        protected void btnCancelAddress_Click(object sender, EventArgs e)
        {
            ClearAddressForm();

            pnlAddressForm.Visible = false;

            LoadAddresses();

            lblMessage.Text = "";
        }

        // Continue to order summary
        protected void btnContinue_Click(object sender, EventArgs e)
        {
            int userId = Convert.ToInt32(Session["USER_ID"]);

            if (!HasCartProducts(userId))
            {
                Response.Redirect("Cart.aspx");
                return;
            }

            if (Session["SELECTED_ADDRESS_ID"] == null)
            {
                ShowError("Please select a delivery address.");
                return;
            }

            int addressId = Convert.ToInt32(
                Session["SELECTED_ADDRESS_ID"]);

            if (!AddressBelongsToUser(addressId, userId))
            {
                Session.Remove("SELECTED_ADDRESS_ID");

                LoadAddresses();

                ShowError("Please select a valid delivery address.");
                return;
            }

            Response.Redirect("OrderSummary.aspx");
        }

        // Clear form fields
        private void ClearAddressForm()
        {
            hfAddressId.Value = "";

            txtFullName.Text = "";
            txtPhone.Text = "";
            txtAddress.Text = "";
            txtCity.Text = "";
            txtState.Text = "";
            txtPincode.Text = "";

            chkDefaultAddress.Checked = false;
        }

        // Display validation errors
        private void ShowError(string message)
        {
            lblMessage.ForeColor = System.Drawing.Color.Red;
            lblMessage.Text = message;
        }
    }
}
