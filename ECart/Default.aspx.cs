using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace ECart
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCategories();
                LoadProducts();
            }
        }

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
            }
        }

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
                        WHERE p.IS_ACTIVE = 'Y'
                        ORDER BY p.PRODUCT_ID";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        rptProducts.DataSource = dt;
                        rptProducts.DataBind();

                        lblProductMessage.Text =
                            dt.Rows.Count == 0
                            ? "No products available."
                            : "";
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());

                lblProductMessage.Text =
                    "Unable to load products. Please try again later.";
            }
        }

        protected string GetCategoryIcon(object categoryName)
        {
            string category = Convert.ToString(categoryName)
                .Trim().ToLowerInvariant();

            switch (category)
            {
                case "electronics":
                    return @"<svg width='22' height='22' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round'>
                    <rect x='2' y='3' width='20' height='14' rx='2' ry='2'></rect>
                    <line x1='8' y1='21' x2='16' y2='21'></line>
                    <line x1='12' y1='17' x2='12' y2='21'></line>
                    </svg>";

                case "fashion":
                    return @"<svg width='22' height='22' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round'>
                    <path d='M20.38 3.46L16 2a4 4 0 0 1-8 0L3.62 3.46a2 2 0 0 0-1.34 2.23l.58 3.47a1 1 0 0 0 .99.84H6v10c0 1.1.9 2 2 2h8a2 2 0 0 0 2-2V10h2.15a1 1 0 0 0 .99-.84l.58-3.47a2 2 0 0 0-1.34-2.23z'></path>
                    </svg>";

                case "home":
                case "home and kitchen":
                case "home & kitchen":
                    return @"<svg width='22' height='22' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round'>
                    <path d='M3 9l9-7 9 7v11a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2z'></path>
                    <polyline points='9 22 9 12 15 12 15 22'></polyline>
                    </svg>";

                case "books":
                    return @"<svg width='22' height='22' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round'>
                    <path d='M4 19.5A2.5 2.5 0 0 1 6.5 17H20'></path>
                    <path d='M6.5 2H20v20H6.5A2.5 2.5 0 0 1 4 19.5v-15A2.5 2.5 0 0 1 6.5 2z'></path>
                    </svg>";

                default:
                    return @"<svg width='22' height='22' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2'>
                    <rect x='3' y='3' width='18' height='18' rx='3'></rect>
                    </svg>";
            }
        }

        protected string GetCategorySubtitle(object categoryName)
        {
            string category = Convert.ToString(categoryName)
                .Trim().ToLowerInvariant();

            switch (category)
            {
                case "electronics":
                    return "Gadgets & Tech";

                case "fashion":
                    return "Apparel & Style";

                case "home":
                case "home and kitchen":
                case "home & kitchen":
                    return "Daily Essentials";

                case "books":
                    return "Reads & Guides";

                default:
                    return "Explore Products";
            }
        }

        protected string GetCategoryKey(object categoryName)
        {
            string category = Convert.ToString(categoryName)
                .Trim().ToLowerInvariant();

            switch (category)
            {
                case "electronics":
                    return "electronics";

                case "fashion":
                    return "fashion";

                case "home":
                case "home and kitchen":
                case "home & kitchen":
                    return "home";

                case "books":
                    return "books";

                default:
                    return "";
            }
        }

        protected string GetStockBadgeText(object stockObj)
        {
            int stock;

            if (!int.TryParse(Convert.ToString(stockObj), out stock)
                || stock <= 0)
                return "Out of Stock";

            if (stock <= 5)
                return "Only " + stock + " left";

            return "In Stock: " + stock;
        }

        protected string GetStockBadgeCss(object stockObj)
        {
            int stock;

            if (!int.TryParse(Convert.ToString(stockObj), out stock)
                || stock <= 0)
                return "ec-stock-badge ec-stock-out";

            if (stock <= 5)
                return "ec-stock-badge ec-stock-low";

            return "ec-stock-badge";
        }

        // Display temporary toast notification
        private void ShowMessage(string message, bool success, string title)
        {
            lblProductMessage.Text = Server.HtmlEncode(message);

            string safeTitle =
                System.Web.HttpUtility.JavaScriptStringEncode(title);

            string script =
                "var title = document.getElementById('ecToastTitle');" +
                "var icon = document.getElementById('ecToastIcon');" +

                "if (title) title.innerText = '" + safeTitle + "';" +

                "if (icon) {" +
                    "icon.innerHTML = '" +
                    (success ? "&#10003;" : "&#10005;") + "';" +

                    "icon.style.background = '" +
                    (success ? "#dcfce7" : "#fee2e2") + "';" +

                    "icon.style.color = '" +
                    (success ? "#16a34a" : "#dc2626") + "';" +
                "}" +

                "showEcToast();";

            ScriptManager.RegisterStartupScript(
                upProducts,
                upProducts.GetType(),
                "ecToastNotification",
                script,
                true);
        }

        // Add to Wishlist
        private void AddToWishlist(RepeaterCommandEventArgs e)
        {
            if (Session["USER_ID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            int userId = Convert.ToInt32(Session["USER_ID"]);
            int productId;

            if (!int.TryParse(Convert.ToString(e.CommandArgument), out productId)
                || productId <= 0)
            {
                ShowMessage("Invalid product.", false, "Invalid Product");
                return;
            }

            try
            {
                using (OracleConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string checkQuery = @"
                        SELECT COUNT(*)
                        FROM EC_PRODUCTS
                        WHERE PRODUCT_ID = :productId
                        AND IS_ACTIVE = 'Y'";

                    using (OracleCommand checkCmd =
                        new OracleCommand(checkQuery, con))
                    {
                        checkCmd.BindByName = true;
                        checkCmd.Parameters.Add(
                            "productId", OracleDbType.Int32).Value = productId;

                        int productExists =
                            Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (productExists == 0)
                        {
                            ShowMessage(
                                "This product is currently unavailable.",
                                false,
                                "Product Unavailable");
                            return;
                        }
                    }

                    string duplicateQuery = @"
                        SELECT COUNT(*)
                        FROM EC_WISHLIST
                        WHERE USER_ID = :userId
                        AND PRODUCT_ID = :productId";

                    using (OracleCommand duplicateCmd =
                        new OracleCommand(duplicateQuery, con))
                    {
                        duplicateCmd.BindByName = true;

                        duplicateCmd.Parameters.Add(
                            "userId", OracleDbType.Int32).Value = userId;

                        duplicateCmd.Parameters.Add(
                            "productId", OracleDbType.Int32).Value = productId;

                        int count =
                            Convert.ToInt32(duplicateCmd.ExecuteScalar());

                        if (count > 0)
                        {
                            ShowMessage(
                                "This product is already in your wishlist.",
                                false,
                                "Already in Wishlist");
                            return;
                        }
                    }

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
                            :userId,
                            :productId,
                            CURRENT_TIMESTAMP
                        )";

                    using (OracleCommand insertCmd =
                        new OracleCommand(insertQuery, con))
                    {
                        insertCmd.BindByName = true;

                        insertCmd.Parameters.Add(
                            "userId", OracleDbType.Int32).Value = userId;

                        insertCmd.Parameters.Add(
                            "productId", OracleDbType.Int32).Value = productId;

                        insertCmd.ExecuteNonQuery();
                    }
                }

                ShowMessage(
                    "Product added to your wishlist successfully!",
                    true,
                    "Added to Wishlist");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());

                ShowMessage(
                    "Unable to add product to wishlist. Please try again.",
                    false,
                    "Something Went Wrong");
            }
        }

        // Repeater Button Events
        protected void rptProducts_ItemCommand(
            object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "AddToWishlist")
            {
                AddToWishlist(e);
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
                ShowMessage("Invalid product.", false, "Invalid Product");
                return;
            }

            string message = "";
            bool success = false;

            try
            {
                using (OracleConnection con = DBConnection.GetConnection())
                {
                    con.Open();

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
                        message = "Product is unavailable.";
                    else if (stock <= 0)
                        message = "Out of Stock.";
                    else if (cartQuantity >= stock)
                        message = "You already have the maximum available quantity in your cart.";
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
                                UPDATE SET c.QUANTITY = c.QUANTITY + 1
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
                                ? "Product added to your cart successfully!"
                                : "Stock is no longer available.";
                        }
                    }
                }

                ShowMessage(
                    message,
                    success,
                    success ? "Added to Cart" : "Unable to Add to Cart");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());

                ShowMessage(
                    "Unable to add product to cart. Please try again.",
                    false,
                    "Something Went Wrong");
            }
        }
    }
}