
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace ECart
{
    public partial class MyOrders : Page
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
                LoadOrders();
            }
        }

        // Load all orders belonging to the logged-in customer
        private void LoadOrders()
        {
            try
            {
                int userId = Convert.ToInt32(Session["USER_ID"]);

                using (OracleConnection con = DBConnection.GetConnection())
                {
                    if (con.State != ConnectionState.Open)
                        con.Open();

                    string query = @"
                        SELECT
                            ORDER_ID,
                            ORDER_DATE,
                            TOTAL_AMOUNT,
                            ORDER_STATUS,
                            PAYMENT_STATUS
                        FROM EC_ORDERS
                        WHERE USER_ID = :userId
                        ORDER BY ORDER_DATE DESC";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add("userId",
                            OracleDbType.Int32).Value = userId;

                        using (OracleDataAdapter da =
                            new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            rptOrders.DataSource = dt;
                            rptOrders.DataBind();

                            pnlNoOrders.Visible = dt.Rows.Count == 0;
                        }
                    }
                }
            }
            catch (Exception)
            {
                lblOrdersMessage.Text =
                    "Unable to load your orders. Please try again.";

                pnlNoOrders.Visible = false;
            }
        }

        // View products belonging to a selected order
        protected void rptOrders_ItemCommand(
            object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "ViewDetails")
            {
                try
                {
                    if (Session["USER_ID"] == null)
                    {
                        Response.Redirect("Login.aspx");
                        return;
                    }

                    int userId = Convert.ToInt32(Session["USER_ID"]);
                    int orderId = Convert.ToInt32(e.CommandArgument);

                    using (OracleConnection con = DBConnection.GetConnection())
                    {
                        if (con.State != ConnectionState.Open)
                            con.Open();

                        // Verify that this order belongs to the logged-in customer
                        string checkQuery = @"
                            SELECT COUNT(*)
                            FROM EC_ORDERS
                            WHERE ORDER_ID = :orderId
                            AND USER_ID = :userId";

                        using (OracleCommand checkCmd =
                            new OracleCommand(checkQuery, con))
                        {
                            checkCmd.Parameters.Add("orderId",
                                OracleDbType.Int32).Value = orderId;

                            checkCmd.Parameters.Add("userId",
                                OracleDbType.Int32).Value = userId;

                            int count = Convert.ToInt32(
                                checkCmd.ExecuteScalar());

                            if (count == 0)
                            {
                                lblOrdersMessage.Text =
                                    "You are not authorized to view this order.";
                                return;
                            }
                        }

                        // Fetch products for the selected order
                        string query = @"
                            SELECT
                                P.PRODUCT_NAME,
                                OD.PRICE,
                                OD.QUANTITY,
                                OD.SUBTOTAL
                            FROM EC_ORDER_DETAILS OD
                            INNER JOIN EC_PRODUCTS P
                                ON OD.PRODUCT_ID = P.PRODUCT_ID
                            WHERE OD.ORDER_ID = :orderId";

                        using (OracleCommand cmd =
                            new OracleCommand(query, con))
                        {
                            cmd.Parameters.Add("orderId",
                                OracleDbType.Int32).Value = orderId;

                            using (OracleDataAdapter da =
                                new OracleDataAdapter(cmd))
                            {
                                DataTable dt = new DataTable();
                                da.Fill(dt);

                                Panel pnlDetails =
                                    (Panel)e.Item.FindControl("pnlOrderDetails");

                                Repeater rptProducts =
                                    (Repeater)e.Item.FindControl("rptOrderProducts");

                                rptProducts.DataSource = dt;
                                rptProducts.DataBind();

                                pnlDetails.Visible = true;
                            }
                        }
                    }
                }
                catch (Exception)
                {
                    lblOrdersMessage.Text =
                        "Unable to load order details. Please try again.";
                }
            }
        }
    }
}
