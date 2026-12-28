
using System;
using System.Data;
using System.Web;
using System.Web.UI;
using Oracle.ManagedDataAccess.Client;

namespace ECart
{
    public partial class OrderSummary : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["USER_ID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (Session["SELECTED_ADDRESS_ID"] == null)
            {
                Response.Redirect("Checkout.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadOrderSummary();
            }
        }

        private void LoadOrderSummary()
        {
            int userId = Convert.ToInt32(Session["USER_ID"]);
            int addressId = Convert.ToInt32(
                Session["SELECTED_ADDRESS_ID"]);

            try
            {
                using (OracleConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    // Get the selected address belonging to this user
                    string addressQuery = @"
                        SELECT FULL_NAME,
                               PHONE,
                               ADDRESS_LINE,
                               CITY,
                               STATE,
                               PINCODE
                        FROM EC_ADDRESSES
                        WHERE ADDRESS_ID = :addressId
                        AND USER_ID = :userId";

                    using (OracleCommand cmd =
                        new OracleCommand(addressQuery, con))
                    {
                        cmd.Parameters.Add(
                            "addressId", OracleDbType.Int32).Value = addressId;

                        cmd.Parameters.Add(
                            "userId", OracleDbType.Int32).Value = userId;

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblAddress.Text =
                                    HttpUtility.HtmlEncode(
                                        reader["FULL_NAME"].ToString()) + "<br/>" +

                                    HttpUtility.HtmlEncode(
                                        reader["PHONE"].ToString()) + "<br/>" +

                                    HttpUtility.HtmlEncode(
                                        reader["ADDRESS_LINE"].ToString()) + ", " +

                                    HttpUtility.HtmlEncode(
                                        reader["CITY"].ToString()) + ", " +

                                    HttpUtility.HtmlEncode(
                                        reader["STATE"].ToString()) + " - " +

                                    HttpUtility.HtmlEncode(
                                        reader["PINCODE"].ToString());
                            }
                            else
                            {
                                lblAddress.Text = "Selected address not found.";

                                btnPlaceOrder.Enabled = false;

                                lblMessage.Text =
                                    "Please select a valid delivery address.";

                                return;
                            }
                        }
                    }

                    // Load cart products
                    string cartQuery = @"
                        SELECT p.PRODUCT_NAME,
                               p.PRICE,
                               c.QUANTITY,
                               (p.PRICE * c.QUANTITY) AS SUBTOTAL
                        FROM EC_CART c
                        INNER JOIN EC_PRODUCTS p
                            ON c.PRODUCT_ID = p.PRODUCT_ID
                        WHERE c.USER_ID = :userId
                        ORDER BY c.CART_ID";

                    using (OracleCommand cmd =
                        new OracleCommand(cartQuery, con))
                    {
                        cmd.Parameters.Add(
                            "userId", OracleDbType.Int32).Value = userId;

                        using (OracleDataAdapter adapter =
                            new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();

                            adapter.Fill(dt);

                            rptOrderSummary.DataSource = dt;
                            rptOrderSummary.DataBind();

                            decimal total = 0;

                            foreach (DataRow row in dt.Rows)
                            {
                                total += Convert.ToDecimal(
                                    row["SUBTOTAL"]);
                            }

                            lblGrandTotal.Text = total.ToString("N2");

                            if (dt.Rows.Count == 0)
                            {
                                btnPlaceOrder.Enabled = false;

                                lblMessage.Text =
                                    "Your cart is empty.";
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                lblMessage.ForeColor =
                    System.Drawing.Color.Red;

                lblMessage.Text =
                    "Unable to load order details. Please try again.";

                btnPlaceOrder.Enabled = false;
            }
        }

        protected void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            if (Session["USER_ID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (Session["SELECTED_ADDRESS_ID"] == null)
            {
                Response.Redirect("Checkout.aspx");
                return;
            }

            int userId = Convert.ToInt32(Session["USER_ID"]);

            int addressId = Convert.ToInt32(
                Session["SELECTED_ADDRESS_ID"]);

            using (OracleConnection con = DBConnection.GetConnection())
            {
                con.Open();

                OracleTransaction transaction = con.BeginTransaction();

                try
                {
                    // Verify selected address belongs to logged-in user
                    string addressQuery = @"
                        SELECT COUNT(*)
                        FROM EC_ADDRESSES
                        WHERE ADDRESS_ID = :addressId
                        AND USER_ID = :userId";

                    using (OracleCommand cmd =
                        new OracleCommand(addressQuery, con))
                    {
                        cmd.Transaction = transaction;

                        cmd.Parameters.Add(
                            "addressId", OracleDbType.Int32).Value = addressId;

                        cmd.Parameters.Add(
                            "userId", OracleDbType.Int32).Value = userId;

                        int addressExists =
                            Convert.ToInt32(cmd.ExecuteScalar());

                        if (addressExists == 0)
                        {
                            throw new Exception(
                                "Selected delivery address not found.");
                        }
                    }

                    // Read cart products
                    string cartQuery = @"
                        SELECT c.PRODUCT_ID,
                               p.PRODUCT_NAME,
                               p.PRICE,
                               c.QUANTITY,
                               (p.PRICE * c.QUANTITY) AS SUBTOTAL
                        FROM EC_CART c
                        INNER JOIN EC_PRODUCTS p
                            ON c.PRODUCT_ID = p.PRODUCT_ID
                        WHERE c.USER_ID = :userId
                        ORDER BY c.CART_ID";

                    DataTable cart = new DataTable();

                    using (OracleCommand cmd =
                        new OracleCommand(cartQuery, con))
                    {
                        cmd.Transaction = transaction;

                        cmd.Parameters.Add(
                            "userId", OracleDbType.Int32).Value = userId;

                        using (OracleDataAdapter adapter =
                            new OracleDataAdapter(cmd))
                        {
                            adapter.SelectCommand.Transaction = transaction;
                            adapter.Fill(cart);
                        }
                    }

                    if (cart.Rows.Count == 0)
                    {
                        throw new Exception("Your cart is empty.");
                    }

                    decimal totalAmount = 0;

                    foreach (DataRow row in cart.Rows)
                    {
                        totalAmount += Convert.ToDecimal(
                            row["SUBTOTAL"]);
                    }

                    // Insert order using selected address
                    string orderQuery = @"
                        INSERT INTO EC_ORDERS
                        (
                            ORDER_ID,
                            USER_ID,
                            ADDRESS_ID,
                            TOTAL_AMOUNT,
                            ORDER_STATUS,
                            PAYMENT_STATUS
                        )
                        VALUES
                        (
                            EC_ORDERS_SEQ.NEXTVAL,
                            :userId,
                            :addressId,
                            :totalAmount,
                            'PENDING',
                            'PENDING'
                        )";

                    using (OracleCommand cmd =
                        new OracleCommand(orderQuery, con))
                    {
                        cmd.Transaction = transaction;

                        cmd.Parameters.Add(
                            "userId", OracleDbType.Int32).Value = userId;

                        cmd.Parameters.Add(
                            "addressId", OracleDbType.Int32).Value = addressId;

                        cmd.Parameters.Add(
                            "totalAmount", OracleDbType.Decimal).Value =
                            totalAmount;

                        cmd.ExecuteNonQuery();
                    }

                    // Get generated order ID
                    int orderId;

                    using (OracleCommand cmd =
                        new OracleCommand(
                            "SELECT EC_ORDERS_SEQ.CURRVAL FROM DUAL", con))
                    {
                        cmd.Transaction = transaction;

                        orderId = Convert.ToInt32(
                            cmd.ExecuteScalar());
                    }

                    // Save order products and update stock
                    foreach (DataRow row in cart.Rows)
                    {
                        int productId =
                            Convert.ToInt32(row["PRODUCT_ID"]);

                        int quantity =
                            Convert.ToInt32(row["QUANTITY"]);

                        decimal price =
                            Convert.ToDecimal(row["PRICE"]);

                        decimal subtotal =
                            Convert.ToDecimal(row["SUBTOTAL"]);

                        // Reduce stock only when sufficient stock exists
                        string stockQuery = @"
                            UPDATE EC_PRODUCTS
                            SET STOCK_QUANTITY =
                                STOCK_QUANTITY - :quantity
                            WHERE PRODUCT_ID = :productId
                            AND STOCK_QUANTITY >= :quantity
                            AND IS_ACTIVE = 'Y'";

                        using (OracleCommand cmd =
                            new OracleCommand(stockQuery, con))
                        {
                            cmd.Transaction = transaction;

                            cmd.Parameters.Add(
                                "quantity", OracleDbType.Int32).Value =
                                quantity;

                            cmd.Parameters.Add(
                                "productId", OracleDbType.Int32).Value =
                                productId;

                            int updated = cmd.ExecuteNonQuery();

                            if (updated == 0)
                            {
                                throw new Exception(
                                    "Insufficient stock for " +
                                    row["PRODUCT_NAME"].ToString());
                            }
                        }

                        // Insert order detail
                        string detailQuery = @"
                            INSERT INTO EC_ORDER_DETAILS
                            (
                                ORDER_DETAIL_ID,
                                ORDER_ID,
                                PRODUCT_ID,
                                QUANTITY,
                                PRICE,
                                SUBTOTAL
                            )
                            VALUES
                            (
                                EC_ORDER_DETAILS_SEQ.NEXTVAL,
                                :orderId,
                                :productId,
                                :quantity,
                                :price,
                                :subtotal
                            )";

                        using (OracleCommand cmd =
                            new OracleCommand(detailQuery, con))
                        {
                            cmd.Transaction = transaction;

                            cmd.Parameters.Add(
                                "orderId", OracleDbType.Int32).Value =
                                orderId;

                            cmd.Parameters.Add(
                                "productId", OracleDbType.Int32).Value =
                                productId;

                            cmd.Parameters.Add(
                                "quantity", OracleDbType.Int32).Value =
                                quantity;

                            cmd.Parameters.Add(
                                "price", OracleDbType.Decimal).Value =
                                price;

                            cmd.Parameters.Add(
                                "subtotal", OracleDbType.Decimal).Value =
                                subtotal;

                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Clear cart after successful order creation
                    string clearCartQuery = @"
                        DELETE FROM EC_CART
                        WHERE USER_ID = :userId";

                    using (OracleCommand cmd =
                        new OracleCommand(clearCartQuery, con))
                    {
                        cmd.Transaction = transaction;

                        cmd.Parameters.Add(
                            "userId", OracleDbType.Int32).Value = userId;

                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();

                    Session["LAST_ORDER_ID"] = orderId;

                    Response.Redirect("Cart.aspx", false);

                    Context.ApplicationInstance.CompleteRequest();

                    return;
                }
                catch (Exception)
                {
                    transaction.Rollback();

                    lblMessage.ForeColor =
                        System.Drawing.Color.Red;

                    lblMessage.Text =
                        "Unable to place order. Please check your cart and stock, then try again.";
                }
                finally
                {
                    transaction.Dispose();
                }
            }
        }
    }
}
