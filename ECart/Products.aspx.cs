using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace ECart
{
    public partial class Products : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCategories();
                LoadProducts();
            }
        }

        // Display Toast Message
        private void ShowMessage(string message, bool success, string title)
        {
            lblMessage.Text = Server.HtmlEncode(message);

            string script = success
                ? "showProductsToast('Success', true);"
                : "showProductsToast('Error', false);";

            ScriptManager.RegisterStartupScript(
                upProducts,
                upProducts.GetType(),
                "productsToast" + Guid.NewGuid().ToString("N"),
                script,
                true
            );
        }

        // Load Categories from Database
        private void LoadCategories()
        {
            try
            {
                using (OracleConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query = @"
                        SELECT CATEGORY_ID, CATEGORY_NAME
                        FROM EC_CATEGORIES
                        ORDER BY CATEGORY_ID";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        rptCategories.DataSource = dt;
                        rptCategories.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());

                ShowMessage(
                    "Unable to load categories.",
                    false,
                    "Error"
                );
            }
        }

        // Load Products
        private void LoadProducts()
        {
            try
            {
                using (OracleConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query = @"
                        SELECT
                            p.PRODUCT_ID,
                            p.PRODUCT_NAME,
                            p.DESCRIPTION,
                            p.PRICE,
                            p.STOCK_QUANTITY,
                            p.IMAGE_URL,
                            c.CATEGORY_NAME
                        FROM EC_PRODUCTS p
                        INNER JOIN EC_CATEGORIES c
                            ON p.CATEGORY_ID = c.CATEGORY_ID
                        WHERE p.IS_ACTIVE = 'Y'";

                    if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                    {
                        query += @"
                            AND (
                                LOWER(p.PRODUCT_NAME) LIKE :search
                                OR LOWER(p.DESCRIPTION) LIKE :search
                            )";
                    }

                    if (ViewState["SelectedCategoryId"] != null)
                    {
                        query += " AND c.CATEGORY_ID = :categoryId";
                    }

                    query += " ORDER BY p.PRODUCT_ID";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.BindByName = true;

                        if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                        {
                            string searchText =
                                "%" + txtSearch.Text.Trim().ToLowerInvariant() + "%";

                            cmd.Parameters.Add(
                                "search", OracleDbType.Varchar2).Value = searchText;
                        }

                        if (ViewState["SelectedCategoryId"] != null)
                        {
                            cmd.Parameters.Add(
                                "categoryId", OracleDbType.Int32).Value =
                                Convert.ToInt32(ViewState["SelectedCategoryId"]);
                        }

                        using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            rptProducts.DataSource = dt;
                            rptProducts.DataBind();

                            lblProductCount.Text =
                                dt.Rows.Count + " product(s) found.";

                            if (dt.Rows.Count == 0)
                            {
                                ShowMessage(
                                    "No products found.",
                                    false,
                                    "Error"
                                );
                            }
                            else
                            {
                                lblMessage.Text = "";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());

                ShowMessage(
                    "Unable to load products.",
                    false,
                    "Error"
                );
            }
        }

        // Search
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadProducts();
        }

        // Clear Search and Filters
        protected void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            ViewState["SelectedCategoryId"] = null;

            LoadProducts();
        }

        // All Products
        protected void btnAll_Click(object sender, EventArgs e)
        {
            ViewState["SelectedCategoryId"] = null;

            LoadProducts();
        }

        // Dynamic Category Filter
        protected void rptCategories_ItemCommand(
            object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "FilterCategory")
            {
                int categoryId;

                if (int.TryParse(
                    Convert.ToString(e.CommandArgument), out categoryId)
                    && categoryId > 0)
                {
                    ViewState["SelectedCategoryId"] = categoryId;

                    LoadProducts();
                }
            }
        }

        // Add to Cart / Add to Wishlist
        protected void rptProducts_ItemCommand(
            object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "AddToWishlist")
            {
                AddToWishlist(e.CommandArgument);
                return;
            }

            if (e.CommandName != "AddToCart")
                return;

            if (Session["USER_ID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            int userId = Convert.ToInt32(Session["USER_ID"]);
            int productId;

            if (!int.TryParse(
                Convert.ToString(e.CommandArgument), out productId)
                || productId <= 0)
            {
                ShowMessage(
                    "Invalid product.",
                    false,
                    "Error"
                );
                return;
            }

            string message = "";
            bool success = false;

            try
            {
                using (OracleConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    // Check product stock and existing cart quantity
                    string checkQuery = @"
                        SELECT
                            p.STOCK_QUANTITY,
                            NVL(c.QUANTITY, 0) AS CART_QUANTITY
                        FROM EC_PRODUCTS p
                        LEFT JOIN EC_CART c
                            ON p.PRODUCT_ID = c.PRODUCT_ID
                            AND c.USER_ID = :userId
                        WHERE p.PRODUCT_ID = :productId
                        AND p.IS_ACTIVE = 'Y'";

                    int stock;
                    int cartQuantity;

                    using (OracleCommand checkCmd =
                        new OracleCommand(checkQuery, con))
                    {
                        checkCmd.BindByName = true;

                        checkCmd.Parameters.Add(
                            "userId", OracleDbType.Int32).Value = userId;

                        checkCmd.Parameters.Add(
                            "productId", OracleDbType.Int32).Value = productId;

                        using (OracleDataReader reader =
                            checkCmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                stock = -1;
                                cartQuantity = 0;
                            }
                            else
                            {
                                stock = Convert.ToInt32(
                                    reader["STOCK_QUANTITY"]);

                                cartQuantity = Convert.ToInt32(
                                    reader["CART_QUANTITY"]);
                            }
                        }
                    }

                    if (stock == -1)
                    {
                        message = "Product is unavailable.";
                    }
                    else if (stock <= 0)
                    {
                        message = "Out of Stock.";
                    }
                    else if (cartQuantity >= stock)
                    {
                        message =
                            "You already have the maximum available quantity in your cart.";
                    }
                    else
                    {
                        string query = @"
                            MERGE INTO EC_CART c
                            USING
                            (
                                SELECT
                                    p.PRODUCT_ID,
                                    :userId AS USER_ID
                                FROM EC_PRODUCTS p
                                WHERE p.PRODUCT_ID = :productId
                                AND p.IS_ACTIVE = 'Y'
                                AND p.STOCK_QUANTITY > 0
                            ) src
                            ON
                            (
                                c.USER_ID = src.USER_ID
                                AND c.PRODUCT_ID = src.PRODUCT_ID
                            )
                            WHEN MATCHED THEN
                                UPDATE SET
                                    c.QUANTITY = c.QUANTITY + 1
                                WHERE c.QUANTITY <
                                (
                                    SELECT STOCK_QUANTITY
                                    FROM EC_PRODUCTS
                                    WHERE PRODUCT_ID = src.PRODUCT_ID
                                    AND IS_ACTIVE = 'Y'
                                )
                            WHEN NOT MATCHED THEN
                                INSERT
                                (
                                    CART_ID,
                                    USER_ID,
                                    PRODUCT_ID,
                                    QUANTITY
                                )
                                VALUES
                                (
                                    EC_CART_SEQ.NEXTVAL,
                                    src.USER_ID,
                                    src.PRODUCT_ID,
                                    1
                                )";

                        using (OracleCommand cmd =
                            new OracleCommand(query, con))
                        {
                            cmd.BindByName = true;

                            cmd.Parameters.Add(
                                "userId", OracleDbType.Int32).Value = userId;

                            cmd.Parameters.Add(
                                "productId", OracleDbType.Int32).Value = productId;

                            int result = cmd.ExecuteNonQuery();

                            success = result > 0;

                            message = success
                                ? "Cart updated successfully!"
                                : "Stock is no longer available.";
                        }
                    }
                }

                LoadProducts();

                ShowMessage(
                    message,
                    success,
                    success ? "Success" : "Error"
                );
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());

                ShowMessage(
                    "Unable to add product to cart. Please try again.",
                    false,
                    "Error"
                );
            }
        }

        // Add to Wishlist
        private void AddToWishlist(object commandArgument)
        {
            if (Session["USER_ID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            int userId = Convert.ToInt32(Session["USER_ID"]);
            int productId;

            if (!int.TryParse(
                Convert.ToString(commandArgument), out productId)
                || productId <= 0)
            {
                ShowMessage(
                    "Invalid product.",
                    false,
                    "Error"
                );
                return;
            }

            try
            {
                using (OracleConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    // Check product availability
                    string checkQuery = @"
                        SELECT COUNT(*)
                        FROM EC_PRODUCTS
                        WHERE PRODUCT_ID = :PRODUCT_ID
                        AND IS_ACTIVE = 'Y'";

                    using (OracleCommand checkCmd =
                        new OracleCommand(checkQuery, con))
                    {
                        checkCmd.BindByName = true;

                        checkCmd.Parameters.Add(
                            "PRODUCT_ID", OracleDbType.Int32).Value = productId;

                        int count = Convert.ToInt32(
                            checkCmd.ExecuteScalar());

                        if (count == 0)
                        {
                            ShowMessage(
                                "Product is unavailable.",
                                false,
                                "Error"
                            );
                            return;
                        }
                    }

                    // Check duplicate wishlist item
                    string duplicateQuery = @"
                        SELECT COUNT(*)
                        FROM EC_WISHLIST
                        WHERE USER_ID = :USER_ID
                        AND PRODUCT_ID = :PRODUCT_ID";

                    using (OracleCommand duplicateCmd =
                        new OracleCommand(duplicateQuery, con))
                    {
                        duplicateCmd.BindByName = true;

                        duplicateCmd.Parameters.Add(
                            "USER_ID", OracleDbType.Int32).Value = userId;

                        duplicateCmd.Parameters.Add(
                            "PRODUCT_ID", OracleDbType.Int32).Value = productId;

                        int count = Convert.ToInt32(
                            duplicateCmd.ExecuteScalar());

                        if (count > 0)
                        {
                            ShowMessage(
                                "This product is already in your wishlist.",
                                false,
                                "Error"
                            );
                            return;
                        }
                    }

                    // Insert into wishlist
                    string insertQuery = @"
                        INSERT INTO EC_WISHLIST
                        (
                            WISHLIST_ID,
                            USER_ID,
                            PRODUCT_ID,
                            ADDED_AT
                        )
                        VALUES
                        (
                            EC_WISHLIST_SEQ.NEXTVAL,
                            :USER_ID,
                            :PRODUCT_ID,
                            CURRENT_TIMESTAMP
                        )";

                    using (OracleCommand cmd =
                        new OracleCommand(insertQuery, con))
                    {
                        cmd.BindByName = true;

                        cmd.Parameters.Add(
                            "USER_ID", OracleDbType.Int32).Value = userId;

                        cmd.Parameters.Add(
                            "PRODUCT_ID", OracleDbType.Int32).Value = productId;

                        cmd.ExecuteNonQuery();
                    }
                }

                ShowMessage(
                    "♥ Product added to your wishlist successfully!",
                    true,
                    "Success"
                );
            }
            catch (OracleException ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());

                ShowMessage(
                    ex.Number == 1
                        ? "This product is already in your wishlist."
                        : "Unable to add product to wishlist. Please try again.",
                    false,
                    "Error"
                );
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());

                ShowMessage(
                    "Unable to add product to wishlist. Please try again.",
                    false,
                    "Error"
                );
            }
        }
    }
}
