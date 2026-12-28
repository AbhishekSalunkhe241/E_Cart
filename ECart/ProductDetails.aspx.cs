
using System;
using System.Web;
using System.Web.UI;
using Oracle.ManagedDataAccess.Client;

namespace ECart
{
    public partial class ProductDetails : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string id = Request.QueryString["id"];
                int productId;

                if (!int.TryParse(id, out productId) || productId <= 0)
                {
                    lblMessage.Text = "Invalid product ID.";
                    return;
                }

                ViewState["ProductID"] = productId;

                LoadProduct(productId);
            }
        }

        // Load selected product from Oracle
        private void LoadProduct(int productId)
        {
            try
            {
                using (OracleConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query = @"
                        SELECT p.PRODUCT_ID,
                               p.PRODUCT_NAME,
                               p.DESCRIPTION,
                               p.PRICE,
                               p.STOCK_QUANTITY,
                               p.IMAGE_URL,
                               c.CATEGORY_NAME
                        FROM EC_PRODUCTS p
                        INNER JOIN EC_CATEGORIES c
                            ON p.CATEGORY_ID = c.CATEGORY_ID
                        WHERE p.PRODUCT_ID = :productId
                        AND p.IS_ACTIVE = 'Y'";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.BindByName = true;

                        cmd.Parameters.Add(
                            "productId",
                            OracleDbType.Int32).Value = productId;

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                pnlProduct.Visible = true;

                                imgProduct.ImageUrl =
                                    reader["IMAGE_URL"].ToString();

                                imgProduct.AlternateText =
                                    reader["PRODUCT_NAME"].ToString();

                                lblCategory.Text =
                                    HttpUtility.HtmlEncode(reader["CATEGORY_NAME"].ToString());

                                lblProductName.Text =
                                    HttpUtility.HtmlEncode(reader["PRODUCT_NAME"].ToString());

                                lblDescription.Text =
                                    HttpUtility.HtmlEncode(reader["DESCRIPTION"].ToString());

                                lblPrice.Text =
                                    Convert.ToDecimal(reader["PRICE"]).ToString("N2");

                                int stock = Convert.ToInt32(reader["STOCK_QUANTITY"]);

                                lblStock.Text = stock > 0
                                    ? "In Stock: " + stock
                                    : "Out of Stock";

                                lblStock.CssClass = stock > 0
                                    ? "details-stock"
                                    : "details-stock out-of-stock";

                                txtQuantity.Text = "1";
                                txtQuantity.Attributes["min"] = "1";
                                txtQuantity.Attributes["max"] = stock.ToString();

                                pnlQuantity.Visible = stock > 0;
                                btnAddToCart.Enabled = stock > 0;

                                if (stock == 0)
                                {
                                    btnAddToCart.Text = "Out of Stock";
                                }
                                else
                                {
                                    btnAddToCart.Text = "Add to Cart";
                                }
                            }
                            else
                            {
                                pnlProduct.Visible = false;
                                lblMessage.Text =
                                    "Product not found or unavailable.";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());

                lblMessage.Text =
                    "Unable to load product details.";
            }
        }

        // Add selected product quantity to cart
        protected void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (Session["USER_ID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (ViewState["ProductID"] == null)
            {
                lblMessage.Text = "Invalid product.";
                return;
            }

            int quantity;

            if (!int.TryParse(txtQuantity.Text, out quantity) || quantity <= 0)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Please select a valid quantity.";
                return;
            }

            int userId = Convert.ToInt32(Session["USER_ID"]);
            int productId = Convert.ToInt32(ViewState["ProductID"]);

            try
            {
                using (OracleConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    // Check current stock and existing cart quantity
                    string checkQuery = @"
                        SELECT p.STOCK_QUANTITY,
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
                            "userId",
                            OracleDbType.Int32).Value = userId;

                        checkCmd.Parameters.Add(
                            "productId",
                            OracleDbType.Int32).Value = productId;

                        using (OracleDataReader reader = checkCmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                lblMessage.ForeColor = System.Drawing.Color.Red;
                                lblMessage.Text = "Product is unavailable.";
                                return;
                            }

                            stock = Convert.ToInt32(reader["STOCK_QUANTITY"]);
                            cartQuantity = Convert.ToInt32(reader["CART_QUANTITY"]);
                        }
                    }

                    if (stock <= 0)
                    {
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        lblMessage.Text = "Out of Stock.";
                        LoadProduct(productId);
                        return;
                    }

                    if (quantity + cartQuantity > stock)
                    {
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        lblMessage.Text =
                            "Only " + stock +
                            " item(s) available. You already have " +
                            cartQuantity + " in your cart.";
                        return;
                    }

                    string query = @"
                        MERGE INTO EC_CART c
                        USING
                        (
                            SELECT :userId AS USER_ID,
                                   :productId AS PRODUCT_ID
                            FROM DUAL
                        ) src
                        ON
                        (
                            c.USER_ID = src.USER_ID
                            AND c.PRODUCT_ID = src.PRODUCT_ID
                        )
                        WHEN MATCHED THEN
                            UPDATE SET c.QUANTITY = c.QUANTITY + :quantity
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
                                :quantity
                            )";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.BindByName = true;

                        cmd.Parameters.Add(
                            "userId",
                            OracleDbType.Int32).Value = userId;

                        cmd.Parameters.Add(
                            "productId",
                            OracleDbType.Int32).Value = productId;

                        cmd.Parameters.Add(
                            "quantity",
                            OracleDbType.Int32).Value = quantity;

                        cmd.ExecuteNonQuery();

                        lblMessage.ForeColor =
                            System.Drawing.Color.Green;

                        lblMessage.Text =
                            "Product added to cart successfully!";
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());

                lblMessage.ForeColor =
                    System.Drawing.Color.Red;

                lblMessage.Text =
                    "Unable to add product to cart. Please try again.";
            }
        }
    }
}
