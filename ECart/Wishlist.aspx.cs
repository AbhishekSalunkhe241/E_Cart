
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace ECart
{
    public partial class Wishlist : Page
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
                LoadWishlist();
            }
        }

        private void LoadWishlist()
        {
            try
            {
                using (OracleConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query = @"
                        SELECT W.PRODUCT_ID,
                               P.PRODUCT_NAME,
                               P.IMAGE_URL,
                               P.PRICE,
                               P.STOCK_QUANTITY
                        FROM EC_WISHLIST W
                        INNER JOIN EC_PRODUCTS P
                            ON W.PRODUCT_ID = P.PRODUCT_ID
                        WHERE W.USER_ID = :USER_ID
                        ORDER BY W.ADDED_AT DESC";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.BindByName = true;

                        cmd.Parameters.Add(":USER_ID",
                            OracleDbType.Int32).Value =
                            Convert.ToInt32(Session["USER_ID"]);

                        DataTable dt = new DataTable();

                        using (OracleDataAdapter da =
                            new OracleDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }

                        gvWishlist.DataSource = dt;
                        gvWishlist.DataBind();
                    }
                }
            }
            catch (Exception)
            {
                ShowMessage("Unable to load wishlist.", false);
            }
        }

        protected void gvWishlist_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            int productId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "RemoveItem")
            {
                RemoveItem(productId);
            }
            else if (e.CommandName == "MoveToCart")
            {
                MoveToCart(productId);
            }
        }

        private void RemoveItem(int productId)
        {
            try
            {
                using (OracleConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query = @"
                        DELETE FROM EC_WISHLIST
                        WHERE USER_ID = :USER_ID
                        AND PRODUCT_ID = :PRODUCT_ID";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.BindByName = true;

                        cmd.Parameters.Add(":USER_ID",
                            OracleDbType.Int32).Value =
                            Convert.ToInt32(Session["USER_ID"]);

                        cmd.Parameters.Add(":PRODUCT_ID",
                            OracleDbType.Int32).Value = productId;

                        cmd.ExecuteNonQuery();
                    }
                }

                ShowMessage("Product removed from wishlist.", true);
                LoadWishlist();
            }
            catch (Exception)
            {
                ShowMessage("Unable to remove product.", false);
            }
        }

        private void MoveToCart(int productId)
        {
            using (OracleConnection con = DBConnection.GetConnection())
            {
                con.Open();

                OracleTransaction transaction = con.BeginTransaction();

                try
                {
                    int userId = Convert.ToInt32(Session["USER_ID"]);

                    // Check product availability
                    string stockQuery = @"
                        SELECT STOCK_QUANTITY
                        FROM EC_PRODUCTS
                        WHERE PRODUCT_ID = :PRODUCT_ID
                        AND IS_ACTIVE = 'Y'
                        FOR UPDATE";

                    int stock;

                    using (OracleCommand cmd =
                        new OracleCommand(stockQuery, con))
                    {
                        cmd.Transaction = transaction;
                        cmd.BindByName = true;

                        cmd.Parameters.Add(":PRODUCT_ID",
                            OracleDbType.Int32).Value = productId;

                        object result = cmd.ExecuteScalar();

                        if (result == null)
                        {
                            throw new Exception(
                                "Product is unavailable.");
                        }

                        stock = Convert.ToInt32(result);
                    }

                    if (stock <= 0)
                    {
                        throw new Exception("Product is out of stock.");
                    }

                    // Check existing cart quantity
                    string cartQuery = @"
                        SELECT QUANTITY
                        FROM EC_CART
                        WHERE USER_ID = :USER_ID
                        AND PRODUCT_ID = :PRODUCT_ID
                        FOR UPDATE";

                    int quantity = 0;

                    using (OracleCommand cmd =
                        new OracleCommand(cartQuery, con))
                    {
                        cmd.Transaction = transaction;
                        cmd.BindByName = true;

                        cmd.Parameters.Add(":USER_ID",
                            OracleDbType.Int32).Value = userId;

                        cmd.Parameters.Add(":PRODUCT_ID",
                            OracleDbType.Int32).Value = productId;

                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            quantity = Convert.ToInt32(result);
                        }
                    }

                    if (quantity >= stock)
                    {
                        throw new Exception(
                            "Maximum available stock is already in your cart.");
                    }

                    // Add one quantity to cart
                    string updateQuery;

                    if (quantity > 0)
                    {
                        updateQuery = @"
                            UPDATE EC_CART
                            SET QUANTITY = QUANTITY + 1
                            WHERE USER_ID = :USER_ID
                            AND PRODUCT_ID = :PRODUCT_ID";
                    }
                    else
                    {
                        updateQuery = @"
                            INSERT INTO EC_CART
                            (CART_ID, USER_ID, PRODUCT_ID, QUANTITY)
                            VALUES
                            (EC_CART_SEQ.NEXTVAL,
                             :USER_ID, :PRODUCT_ID, 1)";
                    }

                    using (OracleCommand cmd =
                        new OracleCommand(updateQuery, con))
                    {
                        cmd.Transaction = transaction;
                        cmd.BindByName = true;

                        cmd.Parameters.Add(":USER_ID",
                            OracleDbType.Int32).Value = userId;

                        cmd.Parameters.Add(":PRODUCT_ID",
                            OracleDbType.Int32).Value = productId;

                        cmd.ExecuteNonQuery();
                    }

                    // Remove from wishlist only after adding to cart
                    string deleteQuery = @"
                        DELETE FROM EC_WISHLIST
                        WHERE USER_ID = :USER_ID
                        AND PRODUCT_ID = :PRODUCT_ID";

                    using (OracleCommand cmd =
                        new OracleCommand(deleteQuery, con))
                    {
                        cmd.Transaction = transaction;
                        cmd.BindByName = true;

                        cmd.Parameters.Add(":USER_ID",
                            OracleDbType.Int32).Value = userId;

                        cmd.Parameters.Add(":PRODUCT_ID",
                            OracleDbType.Int32).Value = productId;

                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();

                    ShowMessage(
                        "Product successfully moved to cart!", true);

                    LoadWishlist();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();

                    ShowMessage(ex.Message, false);
                }
            }
        }

        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = message;
            lblMessage.Visible = true;

            lblMessage.CssClass = success
                ? "alert alert-success d-block"
                : "alert alert-danger d-block";
        }
    }
}
