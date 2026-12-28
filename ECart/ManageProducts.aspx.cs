
using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ECart
{
    public partial class ManageProducts : System.Web.UI.Page
    {
        // Preserve the current search term across postbacks.
        private string CurrentSearchTerm
        {
            get
            {
                return ViewState["ProductSearchTerm"] as string ?? "";
            }
            set
            {
                ViewState["ProductSearchTerm"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["ADMIN_ID"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                CurrentSearchTerm = "";
                LoadProducts();
            }
        }

        // Load products, with optional name/category search.
        private void LoadProducts()
        {
            using (OracleConnection con = DBConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        P.PRODUCT_ID,
                        P.PRODUCT_NAME,
                        P.CATEGORY_ID,
                        C.CATEGORY_NAME,
                        P.DESCRIPTION,
                        P.PRICE,
                        P.STOCK_QUANTITY,
                        P.IMAGE_URL,
                        P.IS_ACTIVE
                    FROM EC_PRODUCTS P
                    INNER JOIN EC_CATEGORIES C
                        ON P.CATEGORY_ID = C.CATEGORY_ID";

                if (!string.IsNullOrWhiteSpace(CurrentSearchTerm))
                {
                    query += @"
                        WHERE
                            INSTR(LOWER(P.PRODUCT_NAME),
                                  LOWER(:searchProduct)) > 0
                            OR
                            INSTR(LOWER(C.CATEGORY_NAME),
                                  LOWER(:searchCategory)) > 0";
                }

                query += " ORDER BY P.PRODUCT_ID";

                using (OracleCommand cmd =
                    new OracleCommand(query, con))
                {
                    cmd.BindByName = true;

                    if (!string.IsNullOrWhiteSpace(CurrentSearchTerm))
                    {
                        cmd.Parameters.Add(
                            "searchProduct",
                            OracleDbType.Varchar2).Value =
                            CurrentSearchTerm;

                        cmd.Parameters.Add(
                            "searchCategory",
                            OracleDbType.Varchar2).Value =
                            CurrentSearchTerm;
                    }

                    using (OracleDataAdapter da =
                        new OracleDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        gvProducts.DataSource = dt;
                        gvProducts.DataBind();
                    }
                }
            }
        }

        // Search products.
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            CurrentSearchTerm = txtSearch.Text.Trim();

            gvProducts.EditIndex = -1;

            LoadProducts();
        }

        // Clear search.
        protected void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            CurrentSearchTerm = "";

            gvProducts.EditIndex = -1;

            LoadProducts();
        }

        // Enter edit mode.
        protected void gvProducts_RowEditing(
            object sender,
            GridViewEditEventArgs e)
        {
            gvProducts.EditIndex = e.NewEditIndex;
            LoadProducts();
        }

        // Cancel editing.
        protected void gvProducts_RowCancelingEdit(
            object sender,
            GridViewCancelEditEventArgs e)
        {
            gvProducts.EditIndex = -1;
            LoadProducts();
        }

        // Update product.
        protected void gvProducts_RowUpdating(
            object sender,
            GridViewUpdateEventArgs e)
        {
            int productId = Convert.ToInt32(
                gvProducts.DataKeys[e.RowIndex].Value);

            GridViewRow row = gvProducts.Rows[e.RowIndex];

            string productName =
                ((TextBox)row.Cells[1].Controls[0]).Text.Trim();

            string description =
                ((TextBox)row.Cells[3].Controls[0]).Text.Trim();

            string priceText =
                ((TextBox)row.Cells[4].Controls[0]).Text.Trim();

            string stockText =
                ((TextBox)row.Cells[5].Controls[0]).Text.Trim();

            string imageUrl =
                ((TextBox)row.Cells[6].Controls[0]).Text.Trim();

            decimal price;
            int stock;

            // Product name validation.
            if (string.IsNullOrWhiteSpace(productName))
            {
                ShowMessage(
                    "Product name cannot be empty.", false);
                return;
            }

            // Price validation.
            if (!decimal.TryParse(priceText, out price) || price <= 0)
            {
                ShowMessage(
                    "Enter a valid product price.", false);
                return;
            }

            // Stock validation.
            if (!int.TryParse(stockText, out stock) || stock < 0)
            {
                ShowMessage(
                    "Enter a valid stock quantity.", false);
                return;
            }

            // Maximum length validation.
            if (productName.Length > 150 ||
                description.Length > 1000 ||
                imageUrl.Length > 500)
            {
                ShowMessage(
                    "One or more fields exceed the allowed length.",
                    false);
                return;
            }

            using (OracleConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string query = @"
                    UPDATE EC_PRODUCTS
                    SET PRODUCT_NAME = :productName,
                        DESCRIPTION = :description,
                        PRICE = :price,
                        STOCK_QUANTITY = :stock,
                        IMAGE_URL = :imageUrl
                    WHERE PRODUCT_ID = :productId";

                using (OracleCommand cmd =
                    new OracleCommand(query, con))
                {
                    cmd.BindByName = true;

                    cmd.Parameters.Add(
                        "productName",
                        OracleDbType.Varchar2).Value = productName;

                    cmd.Parameters.Add(
                        "description",
                        OracleDbType.Varchar2).Value =
                        string.IsNullOrWhiteSpace(description)
                            ? (object)DBNull.Value
                            : description;

                    cmd.Parameters.Add(
                        "price",
                        OracleDbType.Decimal).Value = price;

                    cmd.Parameters.Add(
                        "stock",
                        OracleDbType.Int32).Value = stock;

                    cmd.Parameters.Add(
                        "imageUrl",
                        OracleDbType.Varchar2).Value =
                        string.IsNullOrWhiteSpace(imageUrl)
                            ? (object)DBNull.Value
                            : imageUrl;

                    cmd.Parameters.Add(
                        "productId",
                        OracleDbType.Int32).Value = productId;

                    cmd.CommandTimeout = 15;

                    int rows = cmd.ExecuteNonQuery();

                    if (rows == 0)
                    {
                        ShowMessage("Product not found.", false);
                        return;
                    }
                }
            }

            // Close edit mode and stay on the same page.
            gvProducts.EditIndex = -1;

            // Reload the current search results.
            LoadProducts();

            ShowMessage(
                "Product updated successfully.", true);
        }

        // Display toast without full-page refresh.
        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = message;
            lblMessage.Visible = true;

            string title = success ? "Success" : "Error";
            string type = success ? "success" : "error";

            string script =
                "showManageProductToast('" +
                title + "', '" + type + "');";

            ScriptManager.RegisterStartupScript(
                upManageProducts,
                upManageProducts.GetType(),
                "ManageProductToast_" +
                    Guid.NewGuid().ToString("N"),
                script,
                true);
        }

        // Activate or deactivate products.
        protected void gvProducts_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            int productId;

            if (e.CommandName == "ToggleStatus")
            {
                productId = Convert.ToInt32(e.CommandArgument);

                using (OracleConnection con =
                    DBConnection.GetConnection())
                {
                    con.Open();

                    string query = @"
                        UPDATE EC_PRODUCTS
                        SET IS_ACTIVE =
                            CASE
                                WHEN IS_ACTIVE = 'Y' THEN 'N'
                                ELSE 'Y'
                            END
                        WHERE PRODUCT_ID = :productId";

                    using (OracleCommand cmd =
                        new OracleCommand(query, con))
                    {
                        cmd.BindByName = true;

                        cmd.Parameters.Add(
                            "productId",
                            OracleDbType.Int32).Value = productId;

                        cmd.ExecuteNonQuery();
                    }
                }

                LoadProducts();

                ShowMessage(
                    "Product status updated successfully.", true);
            }
            else if (e.CommandName == "DeleteProduct")
            {
                productId = Convert.ToInt32(e.CommandArgument);
                DeleteProduct(productId);
            }
        }

        // Delete only products not referenced by carts or orders.
        private void DeleteProduct(int productId)
        {
            using (OracleConnection con =
                DBConnection.GetConnection())
            {
                con.Open();

                // Check whether product exists.
                string checkQuery = @"
                    SELECT COUNT(*)
                    FROM EC_PRODUCTS
                    WHERE PRODUCT_ID = :productId";

                using (OracleCommand checkCmd =
                    new OracleCommand(checkQuery, con))
                {
                    checkCmd.BindByName = true;

                    checkCmd.Parameters.Add(
                        "productId",
                        OracleDbType.Int32).Value = productId;

                    int productExists = Convert.ToInt32(
                        checkCmd.ExecuteScalar());

                    if (productExists == 0)
                    {
                        ShowMessage("Product not found.", false);
                        return;
                    }
                }

                // Delete only if no cart or order references exist.
                string deleteQuery = @"
                    DELETE FROM EC_PRODUCTS
                    WHERE PRODUCT_ID = :productId
                    AND NOT EXISTS
                    (
                        SELECT 1
                        FROM EC_CART
                        WHERE EC_CART.PRODUCT_ID =
                              EC_PRODUCTS.PRODUCT_ID
                    )
                    AND NOT EXISTS
                    (
                        SELECT 1
                        FROM EC_ORDER_DETAILS
                        WHERE EC_ORDER_DETAILS.PRODUCT_ID =
                              EC_PRODUCTS.PRODUCT_ID
                    )";

                using (OracleCommand cmd =
                    new OracleCommand(deleteQuery, con))
                {
                    cmd.BindByName = true;
                    cmd.CommandTimeout = 15;

                    cmd.Parameters.Add(
                        "productId",
                        OracleDbType.Int32).Value = productId;

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        ShowMessage(
                            "Product deleted successfully.", true);
                    }
                    else
                    {
                        ShowMessage(
                            "Product is used in a cart or order and cannot be deleted.",
                            false);
                    }
                }
            }

            LoadProducts();
        }
    }
}
