
using System;
using System.Data;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;
using Newtonsoft.Json.Linq;

namespace ECart
{
    public partial class Cart : Page
    {
        private string LatestOrderStatus
        {
            get
            {
                return Convert.ToString(
                    ViewState["LatestOrderStatus"] ?? "PENDING");
            }
            set
            {
                ViewState["LatestOrderStatus"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["USER_ID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadCart();
                LoadLatestOrder();

                if (Request.QueryString["cashfree_return"] == "1")
                {
                    RegisterAsyncTask(
                        new PageAsyncTask(VerifyCashfreeReturnAsync));
                }
            }
        }

        // Load current shopping cart
        private void LoadCart()
        {
            int userId = Convert.ToInt32(Session["USER_ID"]);

            try
            {
                using (OracleConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query = @"
                        SELECT c.CART_ID,
                               p.PRODUCT_ID,
                               p.PRODUCT_NAME,
                               p.IMAGE_URL,
                               p.PRICE,
                               p.STOCK_QUANTITY,
                               c.QUANTITY,
                               (p.PRICE * c.QUANTITY) AS SUBTOTAL
                        FROM EC_CART c
                        INNER JOIN EC_PRODUCTS p
                            ON c.PRODUCT_ID = p.PRODUCT_ID
                        WHERE c.USER_ID = :userId
                        ORDER BY c.CART_ID";

                    using (OracleCommand cmd =
                        new OracleCommand(query, con))
                    {
                        cmd.BindByName = true;

                        cmd.Parameters.Add(
                            "userId", OracleDbType.Int32).Value = userId;

                        using (OracleDataAdapter adapter =
                            new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            rptCart.DataSource = dt;
                            rptCart.DataBind();

                            decimal total = 0;
                            int itemCount = 0;

                            foreach (DataRow row in dt.Rows)
                            {
                                total += Convert.ToDecimal(row["SUBTOTAL"]);
                                itemCount += Convert.ToInt32(row["QUANTITY"]);
                            }

                            lblCartItemCount.Text = itemCount.ToString();
                            lblSubtotal.Text = total.ToString("N2");
                            lblTotal.Text = total.ToString("N2");

                            bool hasItems = dt.Rows.Count > 0;

                            btnCheckout.Enabled = hasItems;
                            pnlEmptyCart.Visible = !hasItems;

                            if (!hasItems)
                            {
                                lblDeliveryCharge.Text = "&#8377;0.00";

                                lblDeliveryNote.Text =
                                    "Add items to unlock free delivery over &#8377;499";

                                ecDeliveryProgressFill.Style["width"] = "0%";
                                lblCartMessage.Text = "";
                            }
                            else
                            {
                                if (total >= 499m)
                                {
                                    lblDeliveryCharge.Text = "FREE";

                                    lblDeliveryNote.Text =
                                        "You unlocked FREE doorstep delivery!";

                                    ecDeliveryProgressFill.Style["width"] = "100%";
                                }
                                else
                                {
                                    decimal remaining = 499m - total;

                                    int pct = (int)Math.Min(
                                        95,
                                        Math.Max(
                                            10,
                                            Math.Round((total / 499m) * 100m)));

                                    lblDeliveryCharge.Text = "FREE (Standard)";

                                    lblDeliveryNote.Text =
                                        "Add &#8377;" +
                                        remaining.ToString("N2") +
                                        " more for priority free shipping";

                                    ecDeliveryProgressFill.Style["width"] =
                                        pct + "%";
                                }

                                if (string.IsNullOrEmpty(lblCartMessage.Text))
                                {
                                    lblCartMessage.Text = "";
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());

                lblCartMessage.ForeColor =
                    System.Drawing.Color.Red;

                lblCartMessage.Text =
                    "Unable to load your cart. Please try again.";
            }
        }

        // Load latest order
        private void LoadLatestOrder()
        {
            int userId = Convert.ToInt32(Session["USER_ID"]);
            int orderId;

            try
            {
                using (OracleConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string orderQuery = @"
                        SELECT *
                        FROM
                        (
                            SELECT o.ORDER_ID,
                                   o.ORDER_DATE,
                                   o.TOTAL_AMOUNT,
                                   o.ORDER_STATUS,
                                   o.PAYMENT_STATUS,
                                   a.FULL_NAME,
                                   a.PHONE,
                                   a.ADDRESS_LINE,
                                   a.CITY,
                                   a.STATE,
                                   a.PINCODE
                            FROM EC_ORDERS o
                            INNER JOIN EC_ADDRESSES a
                                ON o.ADDRESS_ID = a.ADDRESS_ID
                            WHERE o.USER_ID = :userId
                            ORDER BY o.ORDER_DATE DESC, o.ORDER_ID DESC
                        )
                        WHERE ROWNUM = 1";

                    using (OracleCommand cmd =
                        new OracleCommand(orderQuery, con))
                    {
                        cmd.BindByName = true;

                        cmd.Parameters.Add(
                            "userId", OracleDbType.Int32).Value = userId;

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                pnlLatestOrder.Visible = false;
                                return;
                            }

                            pnlLatestOrder.Visible = true;

                            orderId = Convert.ToInt32(reader["ORDER_ID"]);

                            lblOrderId.Text = orderId.ToString();

                            lblOrderDate.Text =
                                Convert.ToDateTime(reader["ORDER_DATE"])
                                .ToString("dd-MMM-yyyy hh:mm tt");

                            string status =
                                reader["ORDER_STATUS"].ToString().ToUpper();

                            LatestOrderStatus = status;

                            string paymentStatus =
                                reader["PAYMENT_STATUS"].ToString().ToUpper();

                            lblOrderStatus.Text =
                                HttpUtility.HtmlEncode(status);

                            lblPaymentStatus.Text =
                                HttpUtility.HtmlEncode(paymentStatus);

                            btnCompletePayment.Visible =
                                paymentStatus == "PENDING";

                            lblOrderAddress.Text =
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

                            lblOrderTotal.Text =
                                Convert.ToDecimal(reader["TOTAL_AMOUNT"])
                                .ToString("N2");

                            if (status == "PENDING")
                            {
                                lblTrackingStatus.Text =
                                    "Order placed - Awaiting processing";
                            }
                            else if (status == "PROCESSING")
                            {
                                lblTrackingStatus.Text =
                                    "Your order is being prepared.";
                            }
                            else if (status == "SHIPPED")
                            {
                                lblTrackingStatus.Text =
                                    "Your order has been shipped.";
                            }
                            else if (status == "DELIVERED")
                            {
                                lblTrackingStatus.Text =
                                    "Your order has been delivered.";
                            }
                            else if (status == "CANCELLED")
                            {
                                lblTrackingStatus.Text =
                                    "Your order has been cancelled.";
                            }
                            else
                            {
                                lblTrackingStatus.Text =
                                    "Current status: " +
                                    HttpUtility.HtmlEncode(status);
                            }
                        }
                    }

                    // Load products belonging to the latest order
                    string detailsQuery = @"
                        SELECT p.PRODUCT_NAME,
                               d.PRICE,
                               d.QUANTITY,
                               d.SUBTOTAL
                        FROM EC_ORDER_DETAILS d
                        INNER JOIN EC_PRODUCTS p
                            ON d.PRODUCT_ID = p.PRODUCT_ID
                        WHERE d.ORDER_ID = :orderId
                        ORDER BY d.ORDER_DETAIL_ID";

                    using (OracleCommand cmd =
                        new OracleCommand(detailsQuery, con))
                    {
                        cmd.BindByName = true;

                        cmd.Parameters.Add(
                            "orderId", OracleDbType.Int32).Value = orderId;

                        using (OracleDataAdapter adapter =
                            new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            rptLatestOrder.DataSource = dt;
                            rptLatestOrder.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());

                pnlLatestOrder.Visible = false;

                lblCartMessage.ForeColor =
                    System.Drawing.Color.Red;

                lblCartMessage.Text =
                    "Unable to load your latest order details.";
            }
        }

        // Increase, decrease or remove cart products
        protected void rptCart_ItemCommand(
            object source, RepeaterCommandEventArgs e)
        {
            if (Session["USER_ID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            int userId = Convert.ToInt32(Session["USER_ID"]);
            int cartId;

            if (!int.TryParse(
                Convert.ToString(e.CommandArgument), out cartId)
                || cartId <= 0)
            {
                lblCartMessage.ForeColor =
                    System.Drawing.Color.Red;

                lblCartMessage.Text = "Invalid cart item.";
                return;
            }

            string message = "";
            bool showMessage = false;
            bool success = false;

            try
            {
                using (OracleConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    if (e.CommandName == "Increase")
                    {
                        string query = @"
                            UPDATE EC_CART c
                            SET QUANTITY = QUANTITY + 1
                            WHERE c.CART_ID = :cartId
                            AND c.USER_ID = :userId
                            AND c.QUANTITY <
                            (
                                SELECT p.STOCK_QUANTITY
                                FROM EC_PRODUCTS p
                                WHERE p.PRODUCT_ID = c.PRODUCT_ID
                                AND p.IS_ACTIVE = 'Y'
                            )";

                        using (OracleCommand cmd =
                            new OracleCommand(query, con))
                        {
                            cmd.BindByName = true;

                            cmd.Parameters.Add(
                                "cartId", OracleDbType.Int32).Value = cartId;

                            cmd.Parameters.Add(
                                "userId", OracleDbType.Int32).Value = userId;

                            int result = cmd.ExecuteNonQuery();

                            if (result > 0)
                            {
                                success = true;
                            }
                            else
                            {
                                string checkQuery = @"
                                    SELECT p.STOCK_QUANTITY,
                                           c.QUANTITY
                                    FROM EC_CART c
                                    INNER JOIN EC_PRODUCTS p
                                        ON c.PRODUCT_ID = p.PRODUCT_ID
                                    WHERE c.CART_ID = :cartId
                                    AND c.USER_ID = :userId";

                                using (OracleCommand checkCmd =
                                    new OracleCommand(checkQuery, con))
                                {
                                    checkCmd.BindByName = true;

                                    checkCmd.Parameters.Add(
                                        "cartId", OracleDbType.Int32).Value = cartId;

                                    checkCmd.Parameters.Add(
                                        "userId", OracleDbType.Int32).Value = userId;

                                    using (OracleDataReader reader =
                                        checkCmd.ExecuteReader())
                                    {
                                        if (!reader.Read())
                                        {
                                            message = "Cart item not found.";
                                        }
                                        else
                                        {
                                            int stock = Convert.ToInt32(
                                                reader["STOCK_QUANTITY"]);

                                            if (stock <= 0)
                                            {
                                                message = "Out of Stock.";
                                            }
                                            else
                                            {
                                                message =
                                                    "You already have the maximum available quantity in your cart.";
                                            }
                                        }
                                    }
                                }

                                showMessage = true;
                            }
                        }
                    }
                    else if (e.CommandName == "Decrease")
                    {
                        string query = @"
                            UPDATE EC_CART
                            SET QUANTITY = QUANTITY - 1
                            WHERE CART_ID = :cartId
                            AND USER_ID = :userId
                            AND QUANTITY > 1";

                        using (OracleCommand cmd =
                            new OracleCommand(query, con))
                        {
                            cmd.BindByName = true;

                            cmd.Parameters.Add(
                                "cartId", OracleDbType.Int32).Value = cartId;

                            cmd.Parameters.Add(
                                "userId", OracleDbType.Int32).Value = userId;

                            cmd.ExecuteNonQuery();
                        }
                    }
                    else if (e.CommandName == "Remove")
                    {
                        string query = @"
                            DELETE FROM EC_CART
                            WHERE CART_ID = :cartId
                            AND USER_ID = :userId";

                        using (OracleCommand cmd =
                            new OracleCommand(query, con))
                        {
                            cmd.BindByName = true;

                            cmd.Parameters.Add(
                                "cartId", OracleDbType.Int32).Value = cartId;

                            cmd.Parameters.Add(
                                "userId", OracleDbType.Int32).Value = userId;

                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                LoadCart();

                if (showMessage)
                {
                    lblCartMessage.ForeColor =
                        System.Drawing.Color.Red;

                    lblCartMessage.Text = message;
                }
                else if (success)
                {
                    lblCartMessage.ForeColor =
                        System.Drawing.Color.Green;

                    lblCartMessage.Text =
                        "Cart quantity updated successfully!";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());

                lblCartMessage.ForeColor =
                    System.Drawing.Color.Red;

                lblCartMessage.Text =
                    "Unable to update cart. Please try again.";
            }
        }

        // Proceed to checkout
        protected void btnCheckout_Click(object sender, EventArgs e)
        {
            Response.Redirect("Checkout.aspx");
        }

        // Create Cashfree Sandbox payment order
        protected async void btnCompletePayment_Click(
            object sender, EventArgs e)
        {
            if (Session["USER_ID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            int userId = Convert.ToInt32(Session["USER_ID"]);

            try
            {
                int orderId;
                decimal amount;
                string customerId;
                string customerPhone;
                string customerEmail;

                // Read pending order and customer information
                using (OracleConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query = @"
                        SELECT ORDER_ID,
                               TOTAL_AMOUNT,
                               USER_ID,
                               FULL_NAME,
                               EMAIL,
                               PHONE
                        FROM
                        (
                            SELECT o.ORDER_ID,
                                   o.TOTAL_AMOUNT,
                                   u.USER_ID,
                                   u.FULL_NAME,
                                   u.EMAIL,
                                   u.PHONE,
                                   o.ORDER_DATE
                            FROM EC_ORDERS o
                            INNER JOIN EC_USERS u
                                ON o.USER_ID = u.USER_ID
                            WHERE o.USER_ID = :userId
                            AND o.PAYMENT_STATUS = 'PENDING'
                            ORDER BY o.ORDER_DATE DESC, o.ORDER_ID DESC
                        )
                        WHERE ROWNUM = 1";

                    using (OracleCommand cmd =
                        new OracleCommand(query, con))
                    {
                        cmd.BindByName = true;

                        cmd.Parameters.Add(
                            "userId", OracleDbType.Int32).Value = userId;

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                lblCartMessage.Text =
                                    "No pending payment was found.";

                                return;
                            }

                            orderId = Convert.ToInt32(reader["ORDER_ID"]);

                            amount =
                                Convert.ToDecimal(reader["TOTAL_AMOUNT"]);

                            customerId = reader["USER_ID"].ToString();
                            customerPhone = reader["PHONE"].ToString();
                            customerEmail = reader["EMAIL"].ToString();
                        }
                    }
                }

                // Validate customer details
                if (string.IsNullOrWhiteSpace(customerPhone) ||
                    customerPhone.Length != 10)
                {
                    lblCartMessage.ForeColor =
                        System.Drawing.Color.Red;

                    lblCartMessage.Text =
                        "Please update your account with a valid 10-digit phone number before payment.";

                    return;
                }

                if (string.IsNullOrWhiteSpace(customerEmail))
                {
                    lblCartMessage.ForeColor =
                        System.Drawing.Color.Red;

                    lblCartMessage.Text =
                        "A valid email address is required for payment.";

                    return;
                }

                // Generate a unique Cashfree order ID
                string cashfreeOrderId =
                    "EC_" + orderId + "_" +
                    Guid.NewGuid().ToString("N").Substring(0, 12);

                // Cashfree replaces {order_id} after payment
                string returnUrl =
                    Request.Url.GetLeftPart(UriPartial.Authority) +
                    ResolveUrl("~/Cart.aspx") +
                    "?cashfree_return=1&order_id={order_id}";

                // Create order through Cashfree API
                JObject response =
                    await CashfreeService.CreateOrderAsync(
                        cashfreeOrderId,
                        amount,
                        customerId,
                        customerPhone,
                        customerEmail,
                        returnUrl);

                string paymentSessionId =
                    Convert.ToString(response["payment_session_id"]);

                string returnedOrderId =
                    Convert.ToString(response["order_id"]);

                if (string.IsNullOrWhiteSpace(paymentSessionId))
                {
                    throw new Exception(
                        "Cashfree did not return a payment session.");
                }

                if (!string.IsNullOrWhiteSpace(returnedOrderId))
                {
                    cashfreeOrderId = returnedOrderId;
                }

                // Save Cashfree details against the pending order
                using (OracleConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string updateQuery = @"
                        UPDATE EC_ORDERS
                        SET CASHFREE_ORDER_ID = :cashfreeOrderId,
                            CASHFREE_PAYMENT_SESSION_ID = :sessionId
                        WHERE ORDER_ID = :orderId
                        AND USER_ID = :userId
                        AND PAYMENT_STATUS = 'PENDING'";

                    using (OracleCommand cmd =
                        new OracleCommand(updateQuery, con))
                    {
                        cmd.BindByName = true;

                        cmd.Parameters.Add(
                            "cashfreeOrderId", OracleDbType.Varchar2, 50)
                            .Value = cashfreeOrderId;

                        cmd.Parameters.Add(
                            "sessionId", OracleDbType.Varchar2, 1000)
                            .Value = paymentSessionId;

                        cmd.Parameters.Add(
                            "orderId", OracleDbType.Int32).Value = orderId;

                        cmd.Parameters.Add(
                            "userId", OracleDbType.Int32).Value = userId;

                        int updated = cmd.ExecuteNonQuery();

                        if (updated != 1)
                        {
                            throw new Exception(
                                "Unable to save payment session for this order.");
                        }
                    }
                }

                // Open Cashfree hosted checkout
                string safeSessionId =
                    HttpUtility.JavaScriptStringEncode(paymentSessionId);

                string script = @"
                    var cashfree = Cashfree({ mode: 'sandbox' });

                    cashfree.checkout({
                        paymentSessionId: '" + safeSessionId + @"',
                        redirectTarget: '_self'
                    });";

                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "CashfreeCheckout",
                    script,
                    true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());

                lblCartMessage.ForeColor =
                    System.Drawing.Color.Red;

                lblCartMessage.Text =
                    "Unable to start payment. Please try again.";
            }
        }

        // Verify payment after Cashfree redirects back
        private async Task VerifyCashfreeReturnAsync()
        {
            if (Session["USER_ID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            int userId = Convert.ToInt32(Session["USER_ID"]);

            string cashfreeOrderId =
                Request.QueryString["order_id"];

            if (string.IsNullOrWhiteSpace(cashfreeOrderId))
            {
                lblCartMessage.ForeColor =
                    System.Drawing.Color.Red;

                lblCartMessage.Text =
                    "Payment reference was not received.";

                return;
            }

            try
            {
                int orderId;
                string paymentStatus;

                // Confirm that this Cashfree order belongs to this user
                using (OracleConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query = @"
                        SELECT ORDER_ID, PAYMENT_STATUS
                        FROM EC_ORDERS
                        WHERE USER_ID = :userId
                        AND CASHFREE_ORDER_ID = :cashfreeOrderId";

                    using (OracleCommand cmd =
                        new OracleCommand(query, con))
                    {
                        cmd.BindByName = true;

                        cmd.Parameters.Add(
                            "userId", OracleDbType.Int32).Value = userId;

                        cmd.Parameters.Add(
                            "cashfreeOrderId", OracleDbType.Varchar2, 50)
                            .Value = cashfreeOrderId;

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                lblCartMessage.ForeColor =
                                    System.Drawing.Color.Red;

                                lblCartMessage.Text =
                                    "Invalid payment reference.";

                                return;
                            }

                            orderId =
                                Convert.ToInt32(reader["ORDER_ID"]);

                            paymentStatus =
                                reader["PAYMENT_STATUS"].ToString().ToUpper();
                        }
                    }
                }

                // Do not verify again if already paid
                if (paymentStatus == "PAID")
                {
                    lblCartMessage.ForeColor =
                        System.Drawing.Color.Green;

                    lblCartMessage.Text =
                        "Payment was already completed successfully.";

                    LoadLatestOrder();
                    return;
                }

                // Verify directly with Cashfree
                bool paymentSuccessful =
                    await CashfreeService.IsPaymentSuccessfulAsync(
                        cashfreeOrderId);

                if (paymentSuccessful)
                {
                    // Update payment and order status together.
                    // Stock was already deducted during order placement.
                    using (OracleConnection con = DBConnection.GetConnection())
                    {
                        con.Open();

                        string updateQuery = @"
                            UPDATE EC_ORDERS
                            SET PAYMENT_STATUS = 'PAID',
                                ORDER_STATUS = 'PROCESSING'
                            WHERE ORDER_ID = :orderId
                            AND USER_ID = :userId
                            AND CASHFREE_ORDER_ID = :cashfreeOrderId
                            AND PAYMENT_STATUS = 'PENDING'";

                        using (OracleCommand cmd =
                            new OracleCommand(updateQuery, con))
                        {
                            cmd.BindByName = true;

                            cmd.Parameters.Add(
                                "orderId", OracleDbType.Int32).Value = orderId;

                            cmd.Parameters.Add(
                                "userId", OracleDbType.Int32).Value = userId;

                            cmd.Parameters.Add(
                                "cashfreeOrderId", OracleDbType.Varchar2, 50)
                                .Value = cashfreeOrderId;

                            int updated = cmd.ExecuteNonQuery();

                            if (updated != 1)
                            {
                                throw new Exception(
                                    "Unable to update the order after payment verification.");
                            }
                        }
                    }

                    lblCartMessage.ForeColor =
                        System.Drawing.Color.Green;

                    lblCartMessage.Text =
                        "Payment successful! Your order is confirmed.";
                }
                else
                {
                    lblCartMessage.ForeColor =
                        System.Drawing.Color.OrangeRed;

                    lblCartMessage.Text =
                        "Payment is not confirmed yet. Please check again later.";
                }

                LoadLatestOrder();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());

                lblCartMessage.ForeColor =
                    System.Drawing.Color.Red;

                lblCartMessage.Text =
                    "Unable to verify payment right now. Please try again later.";
            }
        }

        // Stock availability text
        protected string GetStockAvailabilityText(
            object stockObj, object qtyObj)
        {
            int stock;
            int qty;

            int.TryParse(Convert.ToString(stockObj), out stock);
            int.TryParse(Convert.ToString(qtyObj), out qty);

            if (stock <= 0)
            {
                return "Out of Stock";
            }

            if (qty > stock)
            {
                return "Only " + stock +
                    " left in stock (reduce qty)";
            }

            if (stock <= 5)
            {
                return "Only " + stock + " left in stock";
            }

            return "In Stock (" + stock + " available)";
        }

        // Stock availability CSS
        protected string GetStockAvailabilityCss(
            object stockObj, object qtyObj)
        {
            int stock;
            int qty;

            int.TryParse(Convert.ToString(stockObj), out stock);
            int.TryParse(Convert.ToString(qtyObj), out qty);

            if (stock <= 0 || qty > stock)
            {
                return "ec-stock-badge ec-stock-out mb-0";
            }

            if (stock <= 5)
            {
                return "ec-stock-badge ec-stock-low mb-0";
            }

            return "ec-stock-badge mb-0";
        }

        // Order tracking progress
        protected string GetTrackDotClass(int step)
        {
            string status =
                (LatestOrderStatus ?? "PENDING").ToUpperInvariant();

            if (status == "CANCELLED")
            {
                return step == 1
                    ? "ec-track-dot active"
                    : "ec-track-dot pending";
            }

            int activeStep = 1;

            if (status == "PROCESSING")
                activeStep = 2;
            else if (status == "SHIPPED")
                activeStep = 3;
            else if (status == "DELIVERED")
                activeStep = 4;

            if (step < activeStep ||
                (activeStep == 4 && step == 4))
            {
                return "ec-track-dot done";
            }

            if (step == activeStep)
            {
                return "ec-track-dot active";
            }

            return "ec-track-dot pending";
        }
    }
}
