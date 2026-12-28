 
<%@ Page Title="My Orders" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MyOrders.aspx.cs" Inherits="ECart.MyOrders" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <nav class="ec-breadcrumb-bar" aria-label="Breadcrumb">
        <a href="Default.aspx">Home</a>
        <span aria-hidden="true">&rsaquo;</span>
        <span class="ec-breadcrumb-current">My Orders</span>
    </nav>
    <asp:Label ID="lblOrdersMessage" runat="server"
    CssClass="ec-alert ec-alert-neutral"
    ForeColor="Red" />
    <div class="ec-page-header">
        <div>
            <h1 class="ec-page-title">My Orders</h1>
            <p class="ec-page-subtitle">
                View your previous purchases, payment details and order status.
            </p>
        </div>
        <div class="d-flex align-items-center gap-2 flex-wrap">
            <a href="Cart.aspx" class="ec-btn ec-btn-outline ec-btn-pill">
                My Cart
            </a>
            <a href="Default.aspx" class="ec-btn ec-btn-primary ec-btn-pill">
                Continue Shopping
            </a>
        </div>
    </div>

    <asp:Panel ID="pnlNoOrders" runat="server"
        Visible="false" CssClass="ec-empty-state">

        <h3>No orders found</h3>
        <p class="text-muted">
            You haven't placed any orders yet.
        </p>
        <a href="Default.aspx" class="ec-btn ec-btn-accent ec-btn-pill">
            Browse Products
        </a>
    </asp:Panel>

    <asp:Repeater ID="rptOrders" runat="server"
        OnItemCommand="rptOrders_ItemCommand">

        <ItemTemplate>
            <div class="ec-order-header-card mt-4">

                <div class="ec-order-top-row">
                    <div>
                        <h2 class="ec-page-title mb-2" style="font-size:1.25rem;">
                            Order #<%# Eval("ORDER_ID") %>
                        </h2>

                        <p class="ec-page-subtitle">
                            Placed on <%# Eval("ORDER_DATE", "{0:dd MMM yyyy, hh:mm tt}") %>
                        </p>

                        <div class="d-flex gap-2 flex-wrap mt-2">
                            <span class="ec-status-pill">
                                Order: <%# Eval("ORDER_STATUS") %>
                            </span>
                            <span class="ec-status-pill ec-status-pill-navy">
                                Payment: <%# Eval("PAYMENT_STATUS") %>
                            </span>
                        </div>
                    </div>

                    <div class="text-end">
                        <div class="text-muted"
                            style="font-size:0.76rem;text-transform:uppercase;font-weight:700;">
                            Order Total
                        </div>
                        <div style="font-size:1.35rem;font-weight:800;color:var(--ec-accent);">
                            &#8377;<%# Eval("TOTAL_AMOUNT", "{0:N2}") %>
                        </div>

                        <asp:Button ID="btnViewDetails" runat="server"
                            Text="View Products"
                            CssClass="ec-btn ec-btn-primary ec-btn-pill mt-2"
                            CommandName="ViewDetails"
                            CommandArgument='<%# Eval("ORDER_ID") %>' />
                    </div>
                </div>

                <asp:Panel ID="pnlOrderDetails" runat="server"
                    Visible="false" CssClass="mt-3">

                    <h3 style="font-size:1.05rem;">Ordered Products</h3>

                    <asp:Repeater ID="rptOrderProducts" runat="server">
                        <HeaderTemplate>
                            <div class="ec-order-items-box">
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
                                <td style="font-weight:600;">
                                    <%# HttpUtility.HtmlEncode(Convert.ToString(Eval("PRODUCT_NAME"))) %>
                                </td>
                                <td>&#8377;<%# Eval("PRICE", "{0:N2}") %></td>
                                <td class="text-center"><%# Eval("QUANTITY") %></td>
                                <td class="text-end fw-bold">
                                    &#8377;<%# Eval("SUBTOTAL", "{0:N2}") %>
                                </td>
                            </tr>
                        </ItemTemplate>

                        <FooterTemplate>
                                    </tbody>
                                </table>
                            </div>
                        </FooterTemplate>
                    </asp:Repeater>

                </asp:Panel>

            </div>
        </ItemTemplate>

    </asp:Repeater>

</asp:Content>
