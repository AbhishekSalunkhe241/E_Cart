<%@ Page Title="Order Summary" Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="OrderSummary.aspx.cs"
    Inherits="ECart.OrderSummary" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <!-- Breadcrumb -->
    <nav class="ec-breadcrumb-bar" aria-label="Breadcrumb">
        <a href="Default.aspx">Home</a>
        <span aria-hidden="true">&rsaquo;</span>
        <a href="Cart.aspx">Shopping Cart</a>
        <span aria-hidden="true">&rsaquo;</span>
        <a href="Checkout.aspx">Checkout</a>
        <span aria-hidden="true">&rsaquo;</span>
        <span class="ec-breadcrumb-current">Order Summary</span>
    </nav>

    <!-- 4-Step Checkout Progress Stepper -->
    <div class="ec-stepper" aria-label="Checkout progress">
        <div class="ec-step done">
            <span class="ec-step-circle" aria-hidden="true">&#10003;</span>
            <div>
                <div class="ec-step-label">Shopping Cart</div>
                <span class="ec-step-sub">Items verified</span>
            </div>
        </div>
        <div class="ec-step done">
            <span class="ec-step-circle" aria-hidden="true">&#10003;</span>
            <div>
                <div class="ec-step-label">Address Details</div>
                <span class="ec-step-sub">Address ready</span>
            </div>
        </div>
        <div class="ec-step active">
            <span class="ec-step-circle">3</span>
            <div>
                <div class="ec-step-label">Order Summary</div>
                <span class="ec-step-sub">Final review</span>
            </div>
        </div>
        <div class="ec-step">
            <span class="ec-step-circle">4</span>
            <div>
                <div class="ec-step-label">Confirmation</div>
                <span class="ec-step-sub">Order placed</span>
            </div>
        </div>
    </div>

    <!-- Order Overview & Tracking Header Card (Reference 4 Style) -->
    <div class="ec-order-header-card">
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
                        <h1 class="ec-page-title" style="font-size:1.45rem; margin:0;">Order Summary</h1>
                        <span class="ec-status-pill">Ready for Confirmation</span>
                    </div>
                    <p class="ec-page-subtitle">Review your delivery address and items before placing your order.</p>
                </div>
            </div>

            <a href="Checkout.aspx" class="ec-btn ec-btn-outline ec-btn-pill" style="padding:8px 18px; font-size:0.88rem;">
                Edit Address
            </a>
        </div>

        <div class="ec-tracking-panel">
            <div class="ec-tracking-steps">
                <div class="ec-track-step">
                    <span class="ec-track-dot done" aria-hidden="true">&#10003;</span>
                    <div>
                        <div style="font-weight:700; font-size:0.86rem; color:var(--ec-primary-dark);">Cart Verified</div>
                        <div style="font-size:0.75rem; color:var(--ec-text-muted);">Completed</div>
                    </div>
                </div>
                <div class="ec-track-step">
                    <span class="ec-track-dot done" aria-hidden="true">&#10003;</span>
                    <div>
                        <div style="font-weight:700; font-size:0.86rem; color:var(--ec-primary-dark);">Delivery Address</div>
                        <div style="font-size:0.75rem; color:var(--ec-text-muted);">Completed</div>
                    </div>
                </div>
                <div class="ec-track-step">
                    <span class="ec-track-dot active">3</span>
                    <div>
                        <div style="font-weight:700; font-size:0.86rem; color:var(--ec-primary-dark);">Order Review</div>
                        <div style="font-size:0.75rem; color:var(--ec-accent); font-weight:600;">In Progress</div>
                    </div>
                </div>
                <div class="ec-track-step">
                    <span class="ec-track-dot pending">4</span>
                    <div>
                        <div style="font-weight:700; font-size:0.86rem; color:var(--ec-text-muted);">Order Placed</div>
                        <div style="font-size:0.75rem; color:var(--ec-text-muted);">Waiting...</div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="ec-two-col">

        <!-- Left Column: Delivery Address & Products Table -->
        <div class="ec-card">
            <h3 style="font-size:1.15rem; margin-bottom:12px;">Delivery Address</h3>

            <div class="ec-address-box">
                <asp:Label ID="lblAddress"
                    runat="server" />
            </div>

            <h3 style="font-size:1.15rem; margin-bottom:14px;">Products</h3>

            <div class="table-responsive">
                <asp:Repeater ID="rptOrderSummary"
                    runat="server">

                    <HeaderTemplate>
                        <table class="ec-summary-table">
                            <thead>
                                <tr>
                                    <th>Product Name</th>
                                    <th>Price</th>
                                    <th class="text-center">Quantity</th>
                                    <th class="text-end">Subtotal</th>
                                </tr>
                            </thead>
                            <tbody>
                    </HeaderTemplate>

                    <ItemTemplate>
                        <tr>
                            <td style="font-weight:600; color:var(--ec-primary-dark);"><%# Eval("PRODUCT_NAME") %></td>
                            <td>&#8377;<%# Eval("PRICE", "{0:N2}") %></td>
                            <td class="text-center"><%# Eval("QUANTITY") %></td>
                            <td class="text-end" style="font-weight:700; color:var(--ec-primary-dark);">&#8377;<%# Eval("SUBTOTAL", "{0:N2}") %></td>
                        </tr>
                    </ItemTemplate>

                    <FooterTemplate>
                            </tbody>
                        </table>
                    </FooterTemplate>

                </asp:Repeater>
            </div>
        </div>

        <!-- Right Column: Financial Breakdown & Place Order CTA -->
        <aside class="ec-info-card">
            <h4>Order Breakdown</h4>

            <div class="ec-financial-box">
                <div class="ec-financial-row">
                    <span>Shipping</span>
                    <span style="color:var(--ec-accent); font-weight:600;">Calculated</span>
                </div>
                <div class="ec-financial-total">
                    <span>Grand Total</span>
                    <span class="ec-grand-val">
                        &#8377;<asp:Label ID="lblGrandTotal" runat="server" Text="0.00" />
                    </span>
                </div>
            </div>

            <asp:Label ID="lblMessage"
                runat="server"
                CssClass="ec-alert ec-alert-neutral"
                ForeColor="Red" />

            <asp:Button ID="btnPlaceOrder"
                runat="server"
                Text="Place Order"
                CssClass="ec-btn ec-btn-accent ec-btn-pill ec-btn-block mt-2"
                OnClick="btnPlaceOrder_Click" />

            <a href="Checkout.aspx" class="ec-btn ec-btn-outline ec-btn-pill ec-btn-block mt-3">
                &larr; Back to Checkout
            </a>
        </aside>

    </div>

</asp:Content>
