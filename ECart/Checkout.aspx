<%@ Page Title="Checkout" Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Checkout.aspx.cs"
    Inherits="ECart.Checkout" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <!-- Breadcrumb -->
    <nav class="ec-breadcrumb-bar" aria-label="Breadcrumb">
        <a href="Default.aspx">Home</a>
        <span aria-hidden="true">&rsaquo;</span>
        <a href="Cart.aspx">Shopping Cart</a>
        <span aria-hidden="true">&rsaquo;</span>
        <span class="ec-breadcrumb-current">Checkout</span>
    </nav>

    <!-- 4-Step Checkout Progress Stepper (Reference 3) -->
    <div class="ec-stepper" aria-label="Checkout progress">
        <div class="ec-step done">
            <span class="ec-step-circle" aria-hidden="true">&#10003;</span>
            <div>
                <div class="ec-step-label">Shopping Cart</div>
                <span class="ec-step-sub">Items selected</span>
            </div>
        </div>
        <div class="ec-step active">
            <span class="ec-step-circle">2</span>
            <div>
                <div class="ec-step-label">Address Details</div>
                <span class="ec-step-sub">Delivery location</span>
            </div>
        </div>
        <div class="ec-step">
            <span class="ec-step-circle">3</span>
            <div>
                <div class="ec-step-label">Order Summary</div>
                <span class="ec-step-sub">Review &amp; verify</span>
            </div>
        </div>
        <div class="ec-step">
            <span class="ec-step-circle">4</span>
            <div>
                <div class="ec-step-label">Confirmation</div>
                <span class="ec-step-sub">Place your order</span>
            </div>
        </div>
    </div>

    <div class="ec-two-col">

        <!-- Left Column: Delivery Address Form Card -->
       
<div class="ec-card">

    <h1 class="ec-page-title" style="font-size:1.55rem;">Delivery Address</h1>
    <p class="ec-page-subtitle mb-4">
        Select a saved address or add a new delivery address.
    </p>

    <asp:Label ID="lblMessage" runat="server"
        CssClass="ec-alert ec-alert-neutral mt-3"
        ForeColor="Red" />

    <!-- Saved Addresses -->
    <asp:Repeater ID="rptAddresses" runat="server"
        OnItemCommand="rptAddresses_ItemCommand">

        <ItemTemplate>
            <div class="ec-card mb-3">

                <div style="display:flex; justify-content:space-between; align-items:center; gap:10px;">

                    <strong><%#: Eval("FULL_NAME") %></strong>

                    <asp:Label runat="server"
                        Visible='<%# Eval("IS_DEFAULT").ToString() == "Y" %>'
                        Text="DEFAULT ADDRESS"
                        CssClass="ec-badge" />

                </div>

                <p class="mt-2 mb-2">
                    <%#: Eval("PHONE") %><br />
                    <%#: Eval("ADDRESS_LINE") %><br />
                    <%#: Eval("CITY") %>, <%#: Eval("STATE") %> -
                    <%#: Eval("PINCODE") %>
                </p>

                <asp:LinkButton ID="btnSelectAddress" runat="server"
                    Text="Select Address"
                    CommandName="SelectAddress"
                    CommandArgument='<%# Eval("ADDRESS_ID") %>'
                    CssClass="ec-btn ec-btn-outline" />

                <asp:LinkButton ID="btnEditAddress" runat="server"
                    Text="Edit"
                    CommandName="EditAddress"
                    CommandArgument='<%# Eval("ADDRESS_ID") %>'
                    CssClass="ec-btn ec-btn-outline" />

            </div>
        </ItemTemplate>

    </asp:Repeater>

    <asp:Panel ID="pnlNoAddress" runat="server" Visible="false">
        <p>You have not saved any delivery addresses yet.</p>
    </asp:Panel>

    <div class="mb-3">
        <asp:Button ID="btnAddNewAddress" runat="server"
            Text="+ Add New Address"
            CssClass="ec-btn ec-btn-outline"
            OnClick="btnAddNewAddress_Click" />
    </div>

    <!-- Add/Edit Address Form -->
    <asp:Panel ID="pnlAddressForm" runat="server" Visible="false">

        <hr />

        <h3>
            <asp:Label ID="lblFormTitle" runat="server"
                Text="Add New Address" />
        </h3>

        <asp:HiddenField ID="hfAddressId" runat="server" />

        <div class="ec-form-grid">

            <div class="ec-form-group ec-form-full">
                <label class="ec-form-label">Full Name</label>
                <asp:TextBox ID="txtFullName" runat="server"
                    CssClass="ec-form-control" MaxLength="100" />
            </div>

            <div class="ec-form-group ec-form-full">
                <label class="ec-form-label">Phone Number</label>
                <asp:TextBox ID="txtPhone" runat="server"
                    CssClass="ec-form-control" MaxLength="15" />
            </div>

            <div class="ec-form-group ec-form-full">
                <label class="ec-form-label">Street Address</label>
                <asp:TextBox ID="txtAddress" runat="server"
                    CssClass="ec-form-control"
                    TextMode="MultiLine" Rows="3" MaxLength="500" />
            </div>

            <div class="ec-form-group">
                <label class="ec-form-label">City</label>
                <asp:TextBox ID="txtCity" runat="server"
                    CssClass="ec-form-control" MaxLength="100" />
            </div>

            <div class="ec-form-group">
                <label class="ec-form-label">State</label>
                <asp:TextBox ID="txtState" runat="server"
                    CssClass="ec-form-control" MaxLength="100" />
            </div>

            <div class="ec-form-group ec-form-full">
                <label class="ec-form-label">PIN Code</label>
                <asp:TextBox ID="txtPincode" runat="server"
                    CssClass="ec-form-control" MaxLength="10" />
            </div>

            <div class="ec-form-group ec-form-full">
                <asp:CheckBox ID="chkDefaultAddress" runat="server"
                    Text=" Set as default address" />
            </div>

        </div>

        <div class="ec-form-actions">

            <asp:Button ID="btnSaveAddress" runat="server"
                Text="Save Address"
                CssClass="ec-btn ec-btn-accent ec-btn-pill"
                OnClick="btnSaveAddress_Click" />

            <asp:Button ID="btnCancelAddress" runat="server"
                Text="Cancel"
                CssClass="ec-btn ec-btn-outline"
                OnClick="btnCancelAddress_Click"
                CausesValidation="false" />

        </div>

    </asp:Panel>

    <hr />

    <div class="ec-form-actions">

        <a href="Cart.aspx" class="ec-btn ec-btn-outline">
            &larr; Back to Cart
        </a>

        <asp:Button ID="btnContinue" runat="server"
            Text="Continue"
            CssClass="ec-btn ec-btn-accent ec-btn-pill"
            OnClick="btnContinue_Click" />

    </div>

</div>


        <!-- Right Column: Delivery & Support Sidebar -->
        <aside class="ec-sidebar-stack">
            <div class="ec-info-card">
                <h4>Delivery Assurance</h4>
                <ul class="ec-info-list">
                    <li>
                        <span class="ec-info-icon" aria-hidden="true">
                            <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.4"><polyline points="20 6 9 17 4 12"></polyline></svg>
                        </span>
                        <span><strong>Saved Securely:</strong> Your address is stored safely for future orders.</span>
                    </li>
                    <li>
                        <span class="ec-info-icon" aria-hidden="true">
                            <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.4"><rect x="1" y="3" width="15" height="13" rx="2"></rect><polygon points="16 8 20 8 23 11 23 16 16 16 16 8"></polygon></svg>
                        </span>
                        <span><strong>Fast Dispatch:</strong> Orders are packed carefully and dispatched promptly.</span>
                    </li>
                    <li>
                        <span class="ec-info-icon" aria-hidden="true">
                            <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.4"><path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z"></path></svg>
                        </span>
                        <span><strong>Privacy Protected:</strong> Contact details are used strictly for order updates.</span>
                    </li>
                </ul>
            </div>

            <div class="ec-info-card" style="background: linear-gradient(155deg, var(--ec-primary) 0%, var(--ec-primary-dark) 100%); color:#FFFFFF; border-color:transparent;">
                <h4 style="color:#FFFFFF;">Need Help?</h4>
                <p style="font-size:0.88rem; color:rgba(255,255,255,0.82); margin-bottom:14px;">
                    Questions about your delivery address or order items? Our support team is ready to assist.
                </p>
                <a href="Contact.aspx" class="ec-btn ec-btn-accent ec-btn-pill ec-btn-block">
                    Contact Support
                </a>
            </div>
        </aside>

    </div>

    <!-- Bottom Trust Bar (Reference 3) -->
    <div class="ec-trust-strip">
        <div class="ec-trust-strip-item">
            <span class="ec-trust-strip-icon" aria-hidden="true">
                <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.1">
                    <path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z"></path>
                </svg>
            </span>
            <div>
                <p class="ec-value-title">Secure Shopping</p>
                <p class="ec-value-desc">Protected account &amp; session flow</p>
            </div>
        </div>

        <div class="ec-trust-strip-item">
            <span class="ec-trust-strip-icon" aria-hidden="true">
                <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.1">
                    <polyline points="1 4 1 10 7 10"></polyline>
                    <path d="M3.51 15a9 9 0 1 0 2.13-9.36L1 10"></path>
                </svg>
            </span>
            <div>
                <p class="ec-value-title">Free &amp; Easy Returns</p>
                <p class="ec-value-desc">Hassle-free customer support</p>
            </div>
        </div>

        <div class="ec-trust-strip-item">
            <span class="ec-trust-strip-icon" aria-hidden="true">
                <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.1">
                    <polygon points="12 2 15.09 8.26 22 9.27 17 14.14 18.18 21.02 12 17.77 5.82 21.02 7 14.14 2 9.27 8.91 8.26 12 2"></polygon>
                </svg>
            </span>
            <div>
                <p class="ec-value-title">Trusted E-Cart Service</p>
                <p class="ec-value-desc">Quality products &amp; clear pricing</p>
            </div>
        </div>
    </div>

</asp:Content>
