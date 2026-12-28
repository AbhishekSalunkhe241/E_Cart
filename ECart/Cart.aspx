<%@ Page Title="Shopping Cart" Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    Async="true"
    CodeBehind="Cart.aspx.cs"
    Inherits="ECart.Cart" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <nav class="ec-breadcrumb-bar" aria-label="Breadcrumb">
        <a href="Default.aspx">Home</a>
        <span aria-hidden="true">&rsaquo;</span>
        <span class="ec-breadcrumb-current">Shopping Cart</span>
    </nav>

    <div class="ec-page-header">
        <div>
            <h1 class="ec-page-title">My Shopping Cart</h1>
            <p class="ec-page-subtitle">
                Review your selected items, check stock availability, adjust quantities, or place your order.
            </p>
        </div>
        <div class="d-flex align-items-center gap-2 flex-wrap">
            <a href="MyAccount.aspx" class="ec-btn ec-btn-outline ec-btn-pill">
                My Account
            </a>
            <a href="Default.aspx" class="ec-btn ec-btn-primary ec-btn-pill">
                Continue Shopping
            </a>
        </div>
    </div>

    <asp:Label ID="lblCartMessage"
        runat="server"
        CssClass="ec-alert ec-alert-neutral"
        ForeColor="Red" />

    <div class="ec-cart-layout">

        <!-- Left Section: Cart Items -->
        <div class="ec-cart-panel">
            <div class="ec-cart-panel-header">
                <div class="d-flex align-items-center gap-2">
                    <h2 class="mb-0" style="font-size:1.15rem;">Cart Items</h2>
                    <span class="ec-count-pill">
                        <asp:Label ID="lblCartItemCount" runat="server" Text="0" /> items
                    </span>
                </div>
                <span class="text-muted" style="font-size:0.84rem;">
                    Live stock checked
                </span>
            </div>

            <!-- Empty Cart Panel -->
            <asp:Panel ID="pnlEmptyCart" runat="server" Visible="false" CssClass="ec-empty-state">
                <div class="ec-empty-icon" aria-hidden="true">
                    <svg width="28" height="28" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8">
                        <circle cx="9" cy="21" r="1"></circle>
                        <circle cx="20" cy="21" r="1"></circle>
                        <path d="M1 1h4l2.68 13.39a2 2 0 0 0 2 1.61h9.72a2 2 0 0 0 2-1.61L23 6H6"></path>
                    </svg>
                </div>
                <h3 style="font-size:1.1rem; margin-bottom:6px;">Your shopping cart is empty</h3>
                <p class="text-muted mb-3" style="font-size:0.9rem;">
                    Explore our featured electronics, fashion, home &amp; kitchen, and books to add items.
                </p>
                <a href="Default.aspx" class="ec-btn ec-btn-accent ec-btn-pill">
                    Browse Products
                </a>
            </asp:Panel>

            <asp:Repeater ID="rptCart" runat="server"
                OnItemCommand="rptCart_ItemCommand">

                <HeaderTemplate>
                    <div class="ec-cart-items-list">
                </HeaderTemplate>

                <ItemTemplate>
                    <article class="ec-cart-item-row">
                        <a href='<%# "ProductDetails.aspx?id=" + Eval("PRODUCT_ID") %>' class="ec-cart-thumb ec-cart-thumb-lg">
                            <asp:Image ID="imgProduct" runat="server"
                                ImageUrl='<%# Eval("IMAGE_URL") %>'
                                AlternateText='<%# HttpUtility.HtmlEncode(Convert.ToString(Eval("PRODUCT_NAME"))) %>'
                                CssClass="ec-cart-image"
                                Visible='<%# !string.IsNullOrEmpty(Convert.ToString(Eval("IMAGE_URL"))) %>'
                                onerror="this.style.display='none'; var ph=this.parentNode.querySelector('.ec-img-placeholder'); if(ph) ph.style.display='inline-flex';" />

                            <span class="ec-img-placeholder" aria-hidden="true"
                                style='<%# string.IsNullOrEmpty(Convert.ToString(Eval("IMAGE_URL"))) ? "display:inline-flex; color:#94A3B8;" : "display:none; color:#94A3B8;" %>'>
                                <svg width="28" height="28" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.6">
                                    <rect x="3" y="3" width="18" height="18" rx="2"></rect>
                                    <circle cx="8.5" cy="8.5" r="1.5"></circle>
                                    <polyline points="21 15 16 10 5 21"></polyline>
                                </svg>
                            </span>
                        </a>

                        <div class="ec-cart-item-info">
                            <h3 class="ec-cart-product-name mb-1">
                                <a href='<%# "ProductDetails.aspx?id=" + Eval("PRODUCT_ID") %>' class="ec-product-title-link">
                                    <%# HttpUtility.HtmlEncode(Convert.ToString(Eval("PRODUCT_NAME"))) %>
                                </a>
                            </h3>

                            <div class="ec-cart-item-meta">
                                <span class="ec-cart-unit-price">
                                    Unit Price: <strong>&#8377;<%# Eval("PRICE", "{0:N2}") %></strong>
                                </span>
                                <span class='<%# GetStockAvailabilityCss(Eval("STOCK_QUANTITY"), Eval("QUANTITY")) %>'>
                                    <%# GetStockAvailabilityText(Eval("STOCK_QUANTITY"), Eval("QUANTITY")) %>
                                </span>
                            </div>
                        </div>

                        <div class="ec-cart-item-controls">
                            <div class="ec-qty-stepper" aria-label="Quantity controls">
                                <asp:Button ID="btnDecrease" runat="server"
                                    Text="-"
                                    CssClass="ec-qty-btn"
                                    CommandName="Decrease"
                                    CommandArgument='<%# Eval("CART_ID") %>' />

                                <span class="ec-qty-val">
                                    <%# Eval("QUANTITY") %>
                                </span>

                                <asp:Button ID="btnIncrease" runat="server"
                                    Text="+"
                                    CssClass="ec-qty-btn"
                                    CommandName="Increase"
                                    CommandArgument='<%# Eval("CART_ID") %>' />
                            </div>

                            <div class="ec-cart-item-subtotal">
                                <span class="ec-cart-subtotal-label">Subtotal</span>
                                <span class="ec-subtotal-val">
                                    &#8377;<%# Eval("SUBTOTAL", "{0:N2}") %>
                                </span>
                            </div>

                           <asp:Button ID="btnRemove" runat="server"
    Text="Remove"
    CssClass="ec-btn ec-btn-danger-soft"
    CommandName="Remove"
    CommandArgument='<%# Eval("CART_ID") %>'
    OnClientClick="return confirm('Are you sure you want to remove this product from your cart?');" />
                        </div>
                    </article>
                </ItemTemplate>

                <FooterTemplate>
                    </div>
                </FooterTemplate>

            </asp:Repeater>
        </div>

        <!-- Right Section: Dark Navy Order Summary Card -->
        <aside class="ec-cart-summary-card">
            <div class="d-flex align-items-center justify-content-between mb-3">
                <h3 class="mb-0">Order Summary</h3>
                <span class="ec-summary-badge">E-Cart Secure</span>
            </div>

            <div class="ec-delivery-progress-box">
                <div class="ec-delivery-progress-text">
                    <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="#6EE7B7" stroke-width="2.2" aria-hidden="true">
                        <rect x="1" y="3" width="15" height="13" rx="2"></rect>
                        <polygon points="16 8 20 8 23 11 23 16 16 16 16 8"></polygon>
                        <circle cx="5.5" cy="18.5" r="2.5"></circle>
                        <circle cx="18.5" cy="18.5" r="2.5"></circle>
                    </svg>
                    <asp:Label ID="lblDeliveryNote" runat="server" Text="Free delivery on orders over ₹499" />
                </div>
                <div class="ec-progress-track">
                    <div class="ec-progress-fill" id="ecDeliveryProgressFill" runat="server"></div>
                </div>
            </div>

            <div class="ec-summary-row">
                <span>Subtotal</span>
                <span class="fw-semibold text-white">
                    &#8377;<asp:Label ID="lblSubtotal" runat="server" Text="0.00" />
                </span>
            </div>

            <div class="ec-summary-row">
                <span>Delivery Charges</span>
                <span style="color:#6EE7B7; font-weight:700;">
                    <asp:Label ID="lblDeliveryCharge" runat="server" Text="FREE" />
                </span>
            </div>

            <div class="ec-summary-row">
                <span>Payment Security</span>
                <span style="color:#6EE7B7; font-weight:600;">
                    100% Protected
                </span>
            </div>

            <div class="ec-summary-total-row">
                <span class="ec-summary-total-label">Total Amount</span>
                <span class="ec-summary-total-amount">
                    &#8377;<asp:Label ID="lblTotal" runat="server" Text="0.00" />
                </span>
            </div>

            <asp:Button ID="btnCheckout"
                runat="server"
                Text="Place Order"
                CssClass="ec-checkout-cta"
                OnClick="btnCheckout_Click"
                Enabled="false" />

            <p class="ec-summary-helper mb-0">
                Proceeds to delivery address &amp; order confirmation
            </p>

            <a href="Default.aspx" class="ec-continue-link">
                &larr; Continue Shopping
            </a>
        </aside>

    </div>

    <!-- Latest Confirmed Order & Delivery Tracking -->
    <asp:Panel ID="pnlLatestOrder" runat="server"
        Visible="false"
        CssClass="ec-order-header-card mt-4">

        <div class="ec-order-top-row">
            <div class="ec-order-id-wrap">
                <span class="ec-order-box-icon" aria-hidden="true">
                    <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.1" stroke-linecap="round" stroke-linejoin="round">
                        <path d="M21 16V8a2 2 0 0 0-1-1.73l-7-4a2 2 0 0 0-2 0l-7 4A2 2 0 0 0 3 8v8a2 2 0 0 0 1 1.73l7 4a2 2 0 0 0 2 0l7-4A2 2 0 0 0 21 16z"></path>
                        <polyline points="3.27 6.96 12 12.01 20.73 6.96"></polyline>
                        <line x1="12" y1="22.08" x2="12" y2="12"></line>
                    </svg>
                </span>
                <div>
                    <div class="d-flex align-items-center gap-2 flex-wrap">
                        <h2 class="ec-page-title mb-0" style="font-size:1.35rem;">
                            Latest Order #<asp:Label ID="lblOrderId" runat="server" />
                        </h2>
                        <span class="ec-status-pill">
                            Order: <asp:Label ID="lblOrderStatus" runat="server" />
                        </span>
                        <span class="ec-status-pill ec-status-pill-navy">
                            Payment: <asp:Label ID="lblPaymentStatus" runat="server" />
                        </span>
                    </div>
                    <p class="ec-page-subtitle mt-1">
                        Placed on <asp:Label ID="lblOrderDate" runat="server" />
                    </p>
                </div>
            </div>

            <div class="d-flex align-items-center gap-3 flex-wrap">
                <div class="text-end">
                    <div class="text-muted" style="font-size:0.76rem; text-transform:uppercase; font-weight:700;">Order Total</div>
                    <div style="font-size:1.35rem; font-weight:800; color:var(--ec-accent);">
                        &#8377;<asp:Label ID="lblOrderTotal" runat="server" />
                    </div>
                </div>

                <!-- Complete Payment Button -->
                <asp:Button ID="btnCompletePayment"
                    runat="server"
                    Text="Complete Payment"
                    CssClass="ec-btn ec-btn-accent ec-btn-pill"
                    Visible="false"
                    OnClick="btnCompletePayment_Click" />
            </div>
        </div>

        <!-- Delivery Tracking Progress -->
        <div class="ec-tracking-panel mb-4">
            <div class="d-flex align-items-center justify-content-between flex-wrap gap-2 mb-3">
                <h3 class="mb-0" style="font-size:1rem;">Delivery Tracking</h3>
                <span class="ec-tracking-message">
                    <asp:Label ID="lblTrackingStatus" runat="server"
                        Text="Order placed - Awaiting processing" />
                </span>
            </div>

            <div class="ec-tracking-steps">
                <div class="ec-track-step">
                    <span class='<%= GetTrackDotClass(1) %>'>1</span>
                    <div>
                        <div class="ec-track-title">Order Placed</div>
                        <div class="ec-track-sub">Confirmed in system</div>
                    </div>
                </div>
                <div class="ec-track-step">
                    <span class='<%= GetTrackDotClass(2) %>'>2</span>
                    <div>
                        <div class="ec-track-title">Processing</div>
                        <div class="ec-track-sub">Preparing items</div>
                    </div>
                </div>
                <div class="ec-track-step">
                    <span class='<%= GetTrackDotClass(3) %>'>3</span>
                    <div>
                        <div class="ec-track-title">Shipped</div>
                        <div class="ec-track-sub">In transit to you</div>
                    </div>
                </div>
                <div class="ec-track-step">
                    <span class='<%= GetTrackDotClass(4) %>'>4</span>
                    <div>
                        <div class="ec-track-title">Delivered</div>
                        <div class="ec-track-sub">Completed</div>
                    </div>
                </div>
            </div>
        </div>

        <div class="ec-order-details-grid">
            <div>
                <h3 style="font-size:1.05rem; margin-bottom:10px;">Delivery Address</h3>
                <div class="ec-address-box mb-0">
                    <asp:Label ID="lblOrderAddress" runat="server" />
                </div>
            </div>

            <div>
                <h3 style="font-size:1.05rem; margin-bottom:10px;">Ordered Products</h3>
                <div class="ec-order-items-box">
                    <asp:Repeater ID="rptLatestOrder" runat="server">
                        <HeaderTemplate>
                            <table class="ec-summary-table">
                                <thead>
                                    <tr>
                                        <th>Product</th>
                                        <th>Price</th>
                                        <th class="text-center">Qty</th>
                                        <th class="text-end">Subtotal</th>
                                    </tr>
                                </thead>
                                <tbody>
                        </HeaderTemplate>

                        <ItemTemplate>
                            <tr>
                                <td style="font-weight:600; color:var(--ec-primary-dark);">
                                    <%# HttpUtility.HtmlEncode(Convert.ToString(Eval("PRODUCT_NAME"))) %>
                                </td>
                                <td>&#8377;<%# Eval("PRICE", "{0:N2}") %></td>
                                <td class="text-center"><%# Eval("QUANTITY") %></td>
                                <td class="text-end fw-bold" style="color:var(--ec-primary-dark);">
                                    &#8377;<%# Eval("SUBTOTAL", "{0:N2}") %>
                                </td>
                            </tr>
                        </ItemTemplate>

                        <FooterTemplate>
                                </tbody>
                            </table>
                        </FooterTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </div>

    </asp:Panel>

    <script src="https://sdk.cashfree.com/js/v3/cashfree.js"></script>
</asp:Content>
