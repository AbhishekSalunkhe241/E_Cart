using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace ECart
{
    public partial class MyAccount : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["USER_ID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadCustomerProfile();
                LoadSavedAddresses();
            }
        }

        // Load customer profile details from EC_USERS
        private void LoadCustomerProfile()
        {
            int userId = Convert.ToInt32(Session["USER_ID"]);

            try
            {
                using (OracleConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query = @"
                        SELECT FULL_NAME, EMAIL, PHONE
                        FROM EC_USERS
                        WHERE USER_ID = :userId";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.BindByName = true;
                        cmd.Parameters.Add("userId", OracleDbType.Int32).Value = userId;

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string fullName = Convert.ToString(reader["FULL_NAME"]);
                                string email = Convert.ToString(reader["EMAIL"]);
                                string phone = reader["PHONE"] == DBNull.Value
                                    ? ""
                                    : Convert.ToString(reader["PHONE"]);

                                lblHeaderName.Text = HttpUtility.HtmlEncode(fullName);
                                lblAvatarInitial.Text = string.IsNullOrWhiteSpace(fullName)
                                    ? "U"
                                    : HttpUtility.HtmlEncode(fullName.Trim().Substring(0, 1).ToUpperInvariant());

                                lblProfileFullName.Text = HttpUtility.HtmlEncode(fullName);
                                lblProfileEmail.Text = HttpUtility.HtmlEncode(email);
                                lblProfilePhone.Text = string.IsNullOrWhiteSpace(phone)
                                    ? "Not provided"
                                    : HttpUtility.HtmlEncode(phone);

                                txtProfileFullName.Text = fullName;
                                txtProfileEmail.Text = email;
                                txtProfilePhone.Text = phone;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                ShowProfileMessage("Unable to load your profile details.", false);
            }
        }

        protected void btnEditProfile_Click(object sender, EventArgs e)
        {
            ClearProfileMessage();
            LoadCustomerProfile();
            pnlProfileView.Visible = false;
            pnlProfileEdit.Visible = true;
        }

        protected void btnCancelProfile_Click(object sender, EventArgs e)
        {
            ClearProfileMessage();
            LoadCustomerProfile();
            pnlProfileEdit.Visible = false;
            pnlProfileView.Visible = true;
        }

        protected void btnSaveProfile_Click(object sender, EventArgs e)
        {
            if (Session["USER_ID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            int userId = Convert.ToInt32(Session["USER_ID"]);

            string fullName = txtProfileFullName.Text.Trim();
            string email = txtProfileEmail.Text.Trim();
            string phone = txtProfilePhone.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(phone))
            {
                ShowProfileMessage("Please fill in all profile fields.", false);
                return;
            }

            if (fullName.Length > 100)
            {
                ShowProfileMessage("Full name cannot exceed 100 characters.", false);
                return;
            }

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                ShowProfileMessage("Please enter a valid email address.", false);
                return;
            }

            if (email.Length > 150)
            {
                ShowProfileMessage("Email address cannot exceed 150 characters.", false);
                return;
            }

            if (!Regex.IsMatch(phone, @"^[0-9]{10}$"))
            {
                ShowProfileMessage("Phone number must contain exactly 10 digits.", false);
                return;
            }

            try
            {
                using (OracleConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string emailQuery = @"
                        SELECT COUNT(*)
                        FROM EC_USERS
                        WHERE LOWER(EMAIL) = LOWER(:email)
                        AND USER_ID <> :userId";

                    using (OracleCommand emailCmd = new OracleCommand(emailQuery, con))
                    {
                        emailCmd.BindByName = true;
                        emailCmd.Parameters.Add("email", OracleDbType.Varchar2).Value = email;
                        emailCmd.Parameters.Add("userId", OracleDbType.Int32).Value = userId;

                        if (Convert.ToInt32(emailCmd.ExecuteScalar()) > 0)
                        {
                            ShowProfileMessage("This email address is already registered.", false);
                            return;
                        }
                    }

                    string phoneQuery = @"
                        SELECT COUNT(*)
                        FROM EC_USERS
                        WHERE PHONE = :phone
                        AND USER_ID <> :userId";

                    using (OracleCommand phoneCmd = new OracleCommand(phoneQuery, con))
                    {
                        phoneCmd.BindByName = true;
                        phoneCmd.Parameters.Add("phone", OracleDbType.Varchar2).Value = phone;
                        phoneCmd.Parameters.Add("userId", OracleDbType.Int32).Value = userId;

                        if (Convert.ToInt32(phoneCmd.ExecuteScalar()) > 0)
                        {
                            ShowProfileMessage("This phone number is already registered.", false);
                            return;
                        }
                    }

                    string updateQuery = @"
                        UPDATE EC_USERS
                        SET FULL_NAME = :fullName,
                            EMAIL = :email,
                            PHONE = :phone
                        WHERE USER_ID = :userId";

                    using (OracleCommand updateCmd = new OracleCommand(updateQuery, con))
                    {
                        updateCmd.BindByName = true;
                        updateCmd.Parameters.Add("fullName", OracleDbType.Varchar2).Value = fullName;
                        updateCmd.Parameters.Add("email", OracleDbType.Varchar2).Value = email;
                        updateCmd.Parameters.Add("phone", OracleDbType.Varchar2).Value = phone;
                        updateCmd.Parameters.Add("userId", OracleDbType.Int32).Value = userId;

                        int result = updateCmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            Session["FULL_NAME"] = fullName;

                            if (Master != null)
                            {
                                Label masterWelcome = Master.FindControl("lblWelcome") as Label;
                                if (masterWelcome != null)
                                {
                                    masterWelcome.Text = HttpUtility.HtmlEncode(fullName);
                                }
                            }

                            LoadCustomerProfile();
                            pnlProfileEdit.Visible = false;
                            pnlProfileView.Visible = true;
                            ShowProfileMessage("Profile updated successfully.", true);
                        }
                        else
                        {
                            ShowProfileMessage("Unable to update your profile.", false);
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                ShowProfileMessage(
                    ex.Number == 1
                        ? "This email address or phone number is already registered."
                        : "Database error. Please try again.",
                    false);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                ShowProfileMessage("Unable to update profile. Please try again.", false);
            }
        }

        // Load all saved addresses for the logged-in user
        private void LoadSavedAddresses()
        {
            int userId = Convert.ToInt32(Session["USER_ID"]);

            try
            {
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
                               NVL(IS_DEFAULT, 'N') AS IS_DEFAULT
                        FROM EC_ADDRESSES
                        WHERE USER_ID = :userId
                        ORDER BY CASE WHEN UPPER(NVL(IS_DEFAULT, 'N')) = 'Y' THEN 0 ELSE 1 END,
                                 CREATED_AT DESC,
                                 ADDRESS_ID DESC";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.BindByName = true;
                        cmd.Parameters.Add("userId", OracleDbType.Int32).Value = userId;

                        using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            rptAddresses.DataSource = dt;
                            rptAddresses.DataBind();

                            lblAddressCount.Text = dt.Rows.Count.ToString();
                            pnlNoAddresses.Visible = dt.Rows.Count == 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                ShowAddressMessage("Unable to load saved addresses.", false);
            }
        }

        protected void btnShowAddAddress_Click(object sender, EventArgs e)
        {
            ClearAddressMessage();
            ResetAddressForm();

            txtAddrFullName.Text = Convert.ToString(Session["FULL_NAME"]);
            txtAddrPhone.Text = txtProfilePhone.Text.Trim();
            lblAddressFormTitle.Text = "Add New Delivery Address";
            btnSaveAddress.Text = "Save Address";
            pnlAddressForm.Visible = true;
        }

        protected void btnCancelAddress_Click(object sender, EventArgs e)
        {
            ClearAddressMessage();
            ResetAddressForm();
            pnlAddressForm.Visible = false;
        }

        protected void btnSaveAddress_Click(object sender, EventArgs e)
        {
            if (Session["USER_ID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            int userId = Convert.ToInt32(Session["USER_ID"]);

            string fullName = txtAddrFullName.Text.Trim();
            string phone = txtAddrPhone.Text.Trim();
            string addressLine = txtAddrLine.Text.Trim();
            string city = txtAddrCity.Text.Trim();
            string state = txtAddrState.Text.Trim();
            string pincode = txtAddrPincode.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(addressLine) ||
                string.IsNullOrWhiteSpace(city) ||
                string.IsNullOrWhiteSpace(state) ||
                string.IsNullOrWhiteSpace(pincode))
            {
                ShowAddressMessage("Please fill in all delivery address fields.", false);
                return;
            }

            if (fullName.Length > 100)
            {
                ShowAddressMessage("Recipient name cannot exceed 100 characters.", false);
                return;
            }

            if (!Regex.IsMatch(phone, @"^\d{10,15}$"))
            {
                ShowAddressMessage("Please enter a valid 10 to 15 digit phone number.", false);
                return;
            }

            if (addressLine.Length > 500)
            {
                ShowAddressMessage("Street address cannot exceed 500 characters.", false);
                return;
            }

            if (!Regex.IsMatch(pincode, @"^\d{6}$"))
            {
                ShowAddressMessage("Please enter a valid 6-digit PIN code.", false);
                return;
            }

            int editingAddressId = 0;
            bool isEdit = int.TryParse(hfEditingAddressId.Value, out editingAddressId) && editingAddressId > 0;

            try
            {
                using (OracleConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    using (OracleTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            if (isEdit)
                            {
                                string ownerQuery = @"
                                    SELECT COUNT(*)
                                    FROM EC_ADDRESSES
                                    WHERE ADDRESS_ID = :addressId
                                    AND USER_ID = :userId";

                                using (OracleCommand ownerCmd = new OracleCommand(ownerQuery, con))
                                {
                                    ownerCmd.Transaction = transaction;
                                    ownerCmd.BindByName = true;
                                    ownerCmd.Parameters.Add("addressId", OracleDbType.Int32).Value = editingAddressId;
                                    ownerCmd.Parameters.Add("userId", OracleDbType.Int32).Value = userId;

                                    if (Convert.ToInt32(ownerCmd.ExecuteScalar()) == 0)
                                    {
                                        transaction.Rollback();
                                        ShowAddressMessage("Address not found or access denied.", false);
                                        return;
                                    }
                                }

                                string isDefaultFlag = chkSetDefault.Checked ? "Y" : "N";

                                if (chkSetDefault.Checked)
                                {
                                    ClearDefaultFlagForUser(con, transaction, userId);
                                }

                                string updateQuery = @"
                                    UPDATE EC_ADDRESSES
                                    SET FULL_NAME = :fullName,
                                        PHONE = :phone,
                                        ADDRESS_LINE = :addressLine,
                                        CITY = :city,
                                        STATE = :state,
                                        PINCODE = :pincode,
                                        IS_DEFAULT = :isDefault
                                    WHERE ADDRESS_ID = :addressId
                                    AND USER_ID = :userId";

                                using (OracleCommand updateCmd = new OracleCommand(updateQuery, con))
                                {
                                    updateCmd.Transaction = transaction;
                                    updateCmd.BindByName = true;
                                    updateCmd.Parameters.Add("fullName", OracleDbType.Varchar2).Value = fullName;
                                    updateCmd.Parameters.Add("phone", OracleDbType.Varchar2).Value = phone;
                                    updateCmd.Parameters.Add("addressLine", OracleDbType.Varchar2).Value = addressLine;
                                    updateCmd.Parameters.Add("city", OracleDbType.Varchar2).Value = city;
                                    updateCmd.Parameters.Add("state", OracleDbType.Varchar2).Value = state;
                                    updateCmd.Parameters.Add("pincode", OracleDbType.Varchar2).Value = pincode;
                                    updateCmd.Parameters.Add("isDefault", OracleDbType.Char).Value = isDefaultFlag;
                                    updateCmd.Parameters.Add("addressId", OracleDbType.Int32).Value = editingAddressId;
                                    updateCmd.Parameters.Add("userId", OracleDbType.Int32).Value = userId;

                                    updateCmd.ExecuteNonQuery();
                                }

                                transaction.Commit();
                                ResetAddressForm();
                                pnlAddressForm.Visible = false;
                                LoadSavedAddresses();
                                ShowAddressMessage("Delivery address updated successfully.", true);
                            }
                            else
                            {
                                int existingCount = 0;
                                using (OracleCommand countCmd = new OracleCommand(
                                    "SELECT COUNT(*) FROM EC_ADDRESSES WHERE USER_ID = :userId", con))
                                {
                                    countCmd.Transaction = transaction;
                                    countCmd.BindByName = true;
                                    countCmd.Parameters.Add("userId", OracleDbType.Int32).Value = userId;
                                    existingCount = Convert.ToInt32(countCmd.ExecuteScalar());
                                }

                                bool makeDefault = chkSetDefault.Checked || existingCount == 0;
                                string isDefaultFlag = makeDefault ? "Y" : "N";

                                if (makeDefault)
                                {
                                    ClearDefaultFlagForUser(con, transaction, userId);
                                }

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
                                        :addressLine,
                                        :city,
                                        :state,
                                        :pincode,
                                        :isDefault
                                    )";

                                using (OracleCommand insertCmd = new OracleCommand(insertQuery, con))
                                {
                                    insertCmd.Transaction = transaction;
                                    insertCmd.BindByName = true;
                                    insertCmd.Parameters.Add("userId", OracleDbType.Int32).Value = userId;
                                    insertCmd.Parameters.Add("fullName", OracleDbType.Varchar2).Value = fullName;
                                    insertCmd.Parameters.Add("phone", OracleDbType.Varchar2).Value = phone;
                                    insertCmd.Parameters.Add("addressLine", OracleDbType.Varchar2).Value = addressLine;
                                    insertCmd.Parameters.Add("city", OracleDbType.Varchar2).Value = city;
                                    insertCmd.Parameters.Add("state", OracleDbType.Varchar2).Value = state;
                                    insertCmd.Parameters.Add("pincode", OracleDbType.Varchar2).Value = pincode;
                                    insertCmd.Parameters.Add("isDefault", OracleDbType.Char).Value = isDefaultFlag;

                                    insertCmd.ExecuteNonQuery();
                                }

                                transaction.Commit();
                                ResetAddressForm();
                                pnlAddressForm.Visible = false;
                                LoadSavedAddresses();
                                ShowAddressMessage("New delivery address added successfully.", true);
                            }
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                ShowAddressMessage("Unable to save delivery address. Please try again.", false);
            }
        }

        protected void rptAddresses_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (Session["USER_ID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            int userId = Convert.ToInt32(Session["USER_ID"]);
            int addressId;

            if (!int.TryParse(Convert.ToString(e.CommandArgument), out addressId) || addressId <= 0)
            {
                ShowAddressMessage("Invalid address selection.", false);
                return;
            }

            if (e.CommandName == "SetDefault")
            {
                SetDefaultAddress(userId, addressId);
            }
            else if (e.CommandName == "EditAddress")
            {
                LoadAddressForEdit(userId, addressId);
            }
            else if (e.CommandName == "DeleteAddress")
            {
                DeleteAddress(userId, addressId);
            }
        }

        private void SetDefaultAddress(int userId, int addressId)
        {
            try
            {
                using (OracleConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    using (OracleTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            string ownerQuery = @"
                                SELECT COUNT(*)
                                FROM EC_ADDRESSES
                                WHERE ADDRESS_ID = :addressId
                                AND USER_ID = :userId";

                            using (OracleCommand ownerCmd = new OracleCommand(ownerQuery, con))
                            {
                                ownerCmd.Transaction = transaction;
                                ownerCmd.BindByName = true;
                                ownerCmd.Parameters.Add("addressId", OracleDbType.Int32).Value = addressId;
                                ownerCmd.Parameters.Add("userId", OracleDbType.Int32).Value = userId;

                                if (Convert.ToInt32(ownerCmd.ExecuteScalar()) == 0)
                                {
                                    transaction.Rollback();
                                    ShowAddressMessage("Address not found.", false);
                                    return;
                                }
                            }

                            ClearDefaultFlagForUser(con, transaction, userId);

                            string setQuery = @"
                                UPDATE EC_ADDRESSES
                                SET IS_DEFAULT = 'Y'
                                WHERE ADDRESS_ID = :addressId
                                AND USER_ID = :userId";

                            using (OracleCommand setCmd = new OracleCommand(setQuery, con))
                            {
                                setCmd.Transaction = transaction;
                                setCmd.BindByName = true;
                                setCmd.Parameters.Add("addressId", OracleDbType.Int32).Value = addressId;
                                setCmd.Parameters.Add("userId", OracleDbType.Int32).Value = userId;
                                setCmd.ExecuteNonQuery();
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

                LoadSavedAddresses();
                ShowAddressMessage("Default delivery address updated.", true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                ShowAddressMessage("Unable to update default address.", false);
            }
        }

        private void LoadAddressForEdit(int userId, int addressId)
        {
            ClearAddressMessage();

            try
            {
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
                               NVL(IS_DEFAULT, 'N') AS IS_DEFAULT
                        FROM EC_ADDRESSES
                        WHERE ADDRESS_ID = :addressId
                        AND USER_ID = :userId";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.BindByName = true;
                        cmd.Parameters.Add("addressId", OracleDbType.Int32).Value = addressId;
                        cmd.Parameters.Add("userId", OracleDbType.Int32).Value = userId;

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                ShowAddressMessage("Address not found.", false);
                                return;
                            }

                            hfEditingAddressId.Value = Convert.ToString(reader["ADDRESS_ID"]);
                            txtAddrFullName.Text = Convert.ToString(reader["FULL_NAME"]);
                            txtAddrPhone.Text = Convert.ToString(reader["PHONE"]);
                            txtAddrLine.Text = Convert.ToString(reader["ADDRESS_LINE"]);
                            txtAddrCity.Text = Convert.ToString(reader["CITY"]);
                            txtAddrState.Text = Convert.ToString(reader["STATE"]);
                            txtAddrPincode.Text = Convert.ToString(reader["PINCODE"]);
                            chkSetDefault.Checked =
                                Convert.ToString(reader["IS_DEFAULT"]).Trim().ToUpperInvariant() == "Y";

                            lblAddressFormTitle.Text = "Edit Delivery Address";
                            btnSaveAddress.Text = "Update Address";
                            pnlAddressForm.Visible = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                ShowAddressMessage("Unable to load address for editing.", false);
            }
        }

        private void DeleteAddress(int userId, int addressId)
        {
            try
            {
                using (OracleConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    using (OracleTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            string isDefault = "N";

                            string ownerQuery = @"
                                SELECT NVL(IS_DEFAULT, 'N') AS IS_DEFAULT
                                FROM EC_ADDRESSES
                                WHERE ADDRESS_ID = :addressId
                                AND USER_ID = :userId";

                            using (OracleCommand ownerCmd = new OracleCommand(ownerQuery, con))
                            {
                                ownerCmd.Transaction = transaction;
                                ownerCmd.BindByName = true;
                                ownerCmd.Parameters.Add("addressId", OracleDbType.Int32).Value = addressId;
                                ownerCmd.Parameters.Add("userId", OracleDbType.Int32).Value = userId;

                                object result = ownerCmd.ExecuteScalar();
                                if (result == null)
                                {
                                    transaction.Rollback();
                                    ShowAddressMessage("Address not found.", false);
                                    return;
                                }

                                isDefault = Convert.ToString(result).Trim().ToUpperInvariant();
                            }

                            // Preserve foreign key integrity with EC_ORDERS
                            string orderCheckQuery = @"
                                SELECT COUNT(*)
                                FROM EC_ORDERS
                                WHERE ADDRESS_ID = :addressId
                                AND USER_ID = :userId";

                            using (OracleCommand orderCmd = new OracleCommand(orderCheckQuery, con))
                            {
                                orderCmd.Transaction = transaction;
                                orderCmd.BindByName = true;
                                orderCmd.Parameters.Add("addressId", OracleDbType.Int32).Value = addressId;
                                orderCmd.Parameters.Add("userId", OracleDbType.Int32).Value = userId;

                                if (Convert.ToInt32(orderCmd.ExecuteScalar()) > 0)
                                {
                                    transaction.Rollback();
                                    ShowAddressMessage(
                                        "This address is linked to an existing order and cannot be deleted. You can edit it or add a new address instead.",
                                        false);
                                    return;
                                }
                            }

                            string deleteQuery = @"
                                DELETE FROM EC_ADDRESSES
                                WHERE ADDRESS_ID = :addressId
                                AND USER_ID = :userId";

                            using (OracleCommand deleteCmd = new OracleCommand(deleteQuery, con))
                            {
                                deleteCmd.Transaction = transaction;
                                deleteCmd.BindByName = true;
                                deleteCmd.Parameters.Add("addressId", OracleDbType.Int32).Value = addressId;
                                deleteCmd.Parameters.Add("userId", OracleDbType.Int32).Value = userId;
                                deleteCmd.ExecuteNonQuery();
                            }

                            if (isDefault == "Y")
                            {
                                string promoteQuery = @"
                                    UPDATE EC_ADDRESSES
                                    SET IS_DEFAULT = 'Y'
                                    WHERE ADDRESS_ID = (
                                        SELECT ADDRESS_ID
                                        FROM (
                                            SELECT ADDRESS_ID
                                            FROM EC_ADDRESSES
                                            WHERE USER_ID = :userId
                                            ORDER BY CREATED_AT DESC, ADDRESS_ID DESC
                                        )
                                        WHERE ROWNUM = 1
                                    )
                                    AND USER_ID = :userId";

                                using (OracleCommand promoteCmd = new OracleCommand(promoteQuery, con))
                                {
                                    promoteCmd.Transaction = transaction;
                                    promoteCmd.BindByName = true;
                                    promoteCmd.Parameters.Add("userId", OracleDbType.Int32).Value = userId;
                                    promoteCmd.ExecuteNonQuery();
                                }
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

                if (hfEditingAddressId.Value == addressId.ToString())
                {
                    ResetAddressForm();
                    pnlAddressForm.Visible = false;
                }

                LoadSavedAddresses();
                ShowAddressMessage("Saved address deleted successfully.", true);
            }
            catch (OracleException ex) when (ex.Number == 2292)
            {
                ShowAddressMessage(
                    "This address is linked to an existing order and cannot be deleted.",
                    false);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                ShowAddressMessage("Unable to delete address. Please try again.", false);
            }
        }

        private void ClearDefaultFlagForUser(OracleConnection con, OracleTransaction transaction, int userId)
        {
            string resetQuery = @"
                UPDATE EC_ADDRESSES
                SET IS_DEFAULT = 'N'
                WHERE USER_ID = :userId";

            using (OracleCommand resetCmd = new OracleCommand(resetQuery, con))
            {
                resetCmd.Transaction = transaction;
                resetCmd.BindByName = true;
                resetCmd.Parameters.Add("userId", OracleDbType.Int32).Value = userId;
                resetCmd.ExecuteNonQuery();
            }
        }

        private void ResetAddressForm()
        {
            hfEditingAddressId.Value = "";
            txtAddrFullName.Text = "";
            txtAddrPhone.Text = "";
            txtAddrLine.Text = "";
            txtAddrCity.Text = "";
            txtAddrState.Text = "";
            txtAddrPincode.Text = "";
            chkSetDefault.Checked = false;
        }

        private void ShowProfileMessage(string message, bool isSuccess)
        {
            lblProfileMessage.Text = HttpUtility.HtmlEncode(message);
            lblProfileMessage.CssClass = isSuccess
                ? "ec-alert ec-alert-success"
                : "ec-alert ec-alert-danger";
        }

        private void ClearProfileMessage()
        {
            lblProfileMessage.Text = "";
            lblProfileMessage.CssClass = "ec-alert";
        }

        private void ShowAddressMessage(string message, bool isSuccess)
        {
            lblAddressMessage.Text = HttpUtility.HtmlEncode(message);
            lblAddressMessage.CssClass = isSuccess
                ? "ec-alert ec-alert-success"
                : "ec-alert ec-alert-danger";
        }

        private void ClearAddressMessage()
        {
            lblAddressMessage.Text = "";
            lblAddressMessage.CssClass = "ec-alert";
        }
    }
}
