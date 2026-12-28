
using System;
using System.Globalization;
using System.Data;
using System.Web.UI;
using Oracle.ManagedDataAccess.Client;

namespace ECart
{
    public partial class AddProduct : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["ADMIN_ID"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadCategories();
            }
        }

        // Load existing categories from Oracle
        private void LoadCategories()
        {
            using (OracleConnection con = DBConnection.GetConnection())
            {
                string query = @"
                    SELECT CATEGORY_ID, CATEGORY_NAME
                    FROM EC_CATEGORIES
                    ORDER BY CATEGORY_NAME";

                using (OracleDataAdapter da =
                    new OracleDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ddlCategory.DataSource = dt;
                    ddlCategory.DataTextField = "CATEGORY_NAME";
                    ddlCategory.DataValueField = "CATEGORY_ID";
                    ddlCategory.DataBind();
                }
            }

            ddlCategory.Items.Insert(
                0, new System.Web.UI.WebControls.ListItem(
                    "-- Select Category --", ""));
        }

        // Add product
        protected void btnAddProduct_Click(object sender, EventArgs e)
        {
            string productName = txtProductName.Text.Trim();
            string description = txtDescription.Text.Trim();
            string imageUrl = txtImageUrl.Text.Trim();

            decimal price;
            int stock;
            decimal categoryId;

            if (string.IsNullOrWhiteSpace(productName))
            {
                ShowMessage("Please enter product name.", false);
                return;
            }

            if (!decimal.TryParse(
                txtPrice.Text.Trim(),
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out price) || price <= 0)
            {
                ShowMessage("Please enter a valid product price.", false);
                return;
            }

            if (!int.TryParse(txtStock.Text.Trim(), out stock) || stock < 0)
            {
                ShowMessage("Please enter a valid stock quantity.", false);
                return;
            }

            if (!decimal.TryParse(ddlCategory.SelectedValue, out categoryId))
            {
                ShowMessage("Please select a category.", false);
                return;
            }

            if (productName.Length > 150 ||
                description.Length > 1000 ||
                imageUrl.Length > 500)
            {
                ShowMessage("One or more fields exceed the allowed length.", false);
                return;
            }

            using (OracleConnection con = DBConnection.GetConnection())
            {
                con.Open();

                using (OracleTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        // Verify that the selected category still exists
                        string categoryQuery = @"
                            SELECT COUNT(*)
                            FROM EC_CATEGORIES
                            WHERE CATEGORY_ID = :categoryId";

                        using (OracleCommand cmd =
                            new OracleCommand(categoryQuery, con))
                        {
                            cmd.Transaction = transaction;
                            cmd.Parameters.Add("categoryId",
                                OracleDbType.Decimal).Value = categoryId;

                            int count = Convert.ToInt32(cmd.ExecuteScalar());

                            if (count == 0)
                            {
                                transaction.Rollback();
                                LoadCategories();
                                ShowMessage("Selected category does not exist.", false);
                                return;
                            }
                        }

                        // Generate a product ID safely without assuming a sequence exists
                        using (OracleCommand lockCmd = new OracleCommand(
                            "LOCK TABLE EC_PRODUCTS IN EXCLUSIVE MODE", con))
                        {
                            lockCmd.Transaction = transaction;
                            lockCmd.ExecuteNonQuery();
                        }

                        decimal productId;

                        string idQuery = @"
                            SELECT NVL(MAX(PRODUCT_ID), 0) + 1
                            FROM EC_PRODUCTS";

                        using (OracleCommand cmd =
                            new OracleCommand(idQuery, con))
                        {
                            cmd.Transaction = transaction;
                            productId = Convert.ToDecimal(cmd.ExecuteScalar());
                        }

                        string insertQuery = @"
                            INSERT INTO EC_PRODUCTS
                            (
                                PRODUCT_ID,
                                CATEGORY_ID,
                                PRODUCT_NAME,
                                DESCRIPTION,
                                PRICE,
                                STOCK_QUANTITY,
                                IMAGE_URL,
                                IS_ACTIVE,
                                CREATED_AT
                            )
                            VALUES
                            (
                                :productId,
                                :categoryId,
                                :productName,
                                :description,
                                :price,
                                :stock,
                                :imageUrl,
                                'Y',
                                CURRENT_TIMESTAMP
                            )";

                        using (OracleCommand cmd =
                            new OracleCommand(insertQuery, con))
                        {
                            cmd.Transaction = transaction;
                            cmd.BindByName = true;

                            cmd.Parameters.Add("productId",
                                OracleDbType.Decimal).Value = productId;

                            cmd.Parameters.Add("categoryId",
                                OracleDbType.Decimal).Value = categoryId;

                            cmd.Parameters.Add("productName",
                                OracleDbType.Varchar2, 150).Value = productName;

                            cmd.Parameters.Add("description",
                                OracleDbType.Varchar2, 1000).Value =
                                string.IsNullOrWhiteSpace(description)
                                    ? (object)DBNull.Value
                                    : description;

                            cmd.Parameters.Add("price",
                                OracleDbType.Decimal).Value = price;

                            cmd.Parameters.Add("stock",
                                OracleDbType.Int32).Value = stock;

                            cmd.Parameters.Add("imageUrl",
                                OracleDbType.Varchar2, 500).Value =
                                string.IsNullOrWhiteSpace(imageUrl)
                                    ? (object)DBNull.Value
                                    : imageUrl;

                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        ClearFields();

                        ShowMessage("Product added successfully!", true);
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        ShowMessage(
                            "Unable to add product. Please check the database and try again.",
                            false);
                    }
                }
            }
        }

        private void ClearFields()
        {
            txtProductName.Text = "";
            txtDescription.Text = "";
            txtPrice.Text = "";
            txtStock.Text = "";
            txtImageUrl.Text = "";

            if (ddlCategory.Items.Count > 0)
                ddlCategory.SelectedIndex = 0;
        }

        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = message;

            lblMessage.CssClass = success
                ? "alert alert-success d-block mb-3"
                : "alert alert-danger d-block mb-3";
        }
    }
}
