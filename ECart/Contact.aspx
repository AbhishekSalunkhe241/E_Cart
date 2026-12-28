
<%@ Page Title="Checkout" Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Checkout.aspx.cs"
    Inherits="ECart.Checkout" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <nav class="ec-breadcrumb-bar" aria-label="Breadcrumb">
        <a href="Default.aspx">Home</a>
        <span aria-hidden="true">&rsaquo;</span>
        <a href="Cart.aspx">Shopping Cart</a>
        <span aria-hidden="true">&rsaquo;</span>
        <span class="ec-breadcrumb-current">Checkout</span>
    </nav>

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

        <!-- LEFT: SAVED ADDRESSES -->
        <div class="ec-card">

            <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-3">
                <div>
                    <h1 class="ec-page-title" style="font-size:1.55rem;">
                        Delivery Address
                    </h1>
                    <p class="ec-page-subtitle">
                        Select where you would like your order delivered.
                    </p>
                </div>
            </div>

            <asp:Label ID="lblMessage"
                runat="server"
                CssClass="ec-alert ec-alert-neutral mb-3"
                EnableViewState="false" />

            <asp:Repeater ID="rptAddresses"
                runat="server"
                OnItemCommand="rptAddresses_ItemCommand">

                <ItemTemplate>

                    <div class="ec-address-box mb-3"
                        style='<%# Convert.ToBoolean(Eval("IS_SELECTED")) ? "border:2px solid var(--ec-accent);" : "" %>'>

                        <div class="d-flex justify-content-between align-items-start flex-wrap gap-2">

                            <div style="flex:1;">

                                <div class="d-flex align-items-center flex-wrap gap-2 mb-2">

                                    <strong style="font-size:1rem;">
                                        <%#: Eval("FULL_NAME") %>
                                    </strong>

                                    <%# Convert.ToString(Eval("IS_DEFAULT")) == "Y"
                                        ? "<span class='ec-status-pill'>Default</span>"
                                        : "" %>

                                    <%# Convert.ToBoolean(Eval("IS_SELECTED"))
                                        ? "<span class='ec-status-pill'>Selected</span>"
                                        : "" %>

                                </div>

                                <div style="font-size:0.9rem; line-height:1.8;">

                                    <div>
                                        <strong>Phone:</strong>
                                        <%#: Eval("PHONE") %>
                                    </div>

                                    <div>
                                        <%#: Eval("ADDRESS_LINE") %>
                                    </div>

                                    <div>
                                        <%#: Eval("CITY") %>,
                                        <%#: Eval("STATE") %> -
                                        <%#: Eval("PINCODE") %>
                                    </div>

                                </div>

                            </div>

                            <div class="d-flex flex-wrap gap-2">

                                <asp:LinkButton
                                    ID="btnEditAddress"
                                    runat="server"
                                    CssClass="ec-btn ec-btn-outline ec-btn-pill"
                                    CommandName="EditAddress"
                                    CommandArgument='<%# Eval("ADDRESS_ID") %>'
                                    CausesValidation="false">
                                    Edit
                                </asp:LinkButton>

                            </div>

                        </div>

                        <div class="mt-3">

                            <asp:LinkButton
                                ID="btnSelectAddress"
                                runat="server"
                                CssClass='<%# Convert.ToBoolean(Eval("IS_SELECTED"))
                                    ? "ec-btn ec-btn-accent ec-btn-pill"
                                    : "ec-btn ec-btn-outline ec-btn-pill" %>'
                                CommandName="SelectAddress"
                                CommandArgument='<%# Eval("ADDRESS_ID") %>'
                                CausesValidation="false">

                                <%# Convert.ToBoolean(Eval("IS_SELECTED"))
                                    ? "Selected Address"
                                    : "Deliver to this Address" %>

                            </asp:LinkButton>

                        </div>

                    </div>

                </ItemTemplate>

            </asp:Repeater>

            <asp:Panel ID="pnlNoAddress"
                runat="server"
                Visible="false"
                CssClass="ec-alert ec-alert-neutral mb-3">

                No saved delivery addresses found.
                Please add a new address to continue.

            </asp:Panel>

            <div class="mb-4">

                <asp:Button ID="btnAddNewAddress"
                    runat="server"
                    Text="+ Add New Address"
                    CssClass="ec-btn ec-btn-outline ec-btn-pill"
                    OnClick="btnAddNewAddress_Click"
                    CausesValidation="false" />

            </div>

            <!-- ADD / EDIT ADDRESS FORM -->

            <asp:Panel ID="pnlAddressForm"
                runat="server"
                Visible="false">

                <hr />

                <h3 style="font-size:1.2rem; margin-bottom:8px;">
                    <asp:Label ID="lblFormTitle"
                        runat="server"
                        Text="Add New Address" />
                </h3>

                <p class="ec-page-subtitle mb-3">
                    Enter your delivery details below.
                </p>

                <asp:HiddenField ID="hfAddressId"
                    runat="server" />

                <div class="ec-form-grid">

                    <div class="ec-form-group ec-form-full">

                        <label class="ec-form-label"
                            for="<%= txtFullName.ClientID %>">
                            Full Name
                        </label>

                        <asp:TextBox ID="txtFullName"
                            runat="server"
                            CssClass="ec-form-control"
                            placeholder="Recipient full name"
                            MaxLength="100" />

                    </div>

                    <div class="ec-form-group ec-form-full">

                        <label class="ec-form-label"
                            for="<%= txtPhone.ClientID %>">
                            Phone Number
                        </label>

                        <asp:TextBox ID="txtPhone"
                            runat="server"
                            CssClass="ec-form-control"
                            TextMode="Phone"
                            placeholder="10 to 15 digit mobile number"
                            MaxLength="15" />

                    </div>

                    <div class="ec-form-group ec-form-full">

                        <label class="ec-form-label"
                            for="<%= txtAddress.ClientID %>">
                            Street Address
                        </label>

                        <asp:TextBox ID="txtAddress"
                            runat="server"
                            CssClass="ec-form-control"
                            TextMode="MultiLine"
                            Rows="3"
                            placeholder="House/Flat no., building name, street, landmark"
                            MaxLength="500" />

                    </div>

                    <div class="ec-form-group">

                        <label class="ec-form-label"
                            for="<%= txtCity.ClientID %>">
                            City
                        </label>

                        <asp:TextBox ID="txtCity"
                            runat="server"
                            CssClass="ec-form-control"
                            placeholder="City / Town"
                            MaxLength="100" />

                    </div>

                    <div class="ec-form-group">

                        <label class="ec-form-label"
                            for="<%= txtState.ClientID %>">
                            State
                        </label>

                        <asp:TextBox ID="txtState"
                            runat="server"
                            CssClass="ec-form-control"
                            placeholder="State"
                            MaxLength="100" />

                    </div>

                    <div class="ec-form-group ec-form-full">

                        <label class="ec-form-label"
                            for="<%= txtPincode.ClientID %>">
                            PIN Code
                        </label>

                        <asp:TextBox ID="txtPincode"
                            runat="server"
                            CssClass="ec-form-control"
                            placeholder="6-digit postal PIN code"
                            MaxLength="6" />

                    </div>

                </div>

                <asp:CheckBox ID="chkDefaultAddress"
                    runat="server"
                    Text=" Set as my default delivery address"
                    CssClass="mb-3" />

                <div class="ec-form-actions">

                    <asp:Button ID="btnCancelAddress"
                        runat="server"
                        Text="Cancel"
                        CssClass="ec-btn ec-btn-outline"
                        OnClick="btnCancelAddress_Click"
                        CausesValidation="false" />

                    <asp:Button ID="btnSaveAddress"
                        runat="server"
                        Text="Save Address"
                        CssClass="ec-btn ec-btn-accent ec-btn-pill"
                        OnClick="btnSaveAddress_Click" />

                </div>

            </asp:Panel>

            <hr class="my-4" />

            <div class="ec-form-actions">

                <a href="Cart.aspx"
                    class="ec-btn ec-btn-outline">
                    &larr; Back to Cart
                </a>

                <asp:Button ID="btnContinue"
                    runat="server"
                    Text="Continue to Order Summary"
                    CssClass="ec-btn ec-btn-accent ec-btn-pill"
                    OnClick="btnContinue_Click" />

            </div>

        </div>

        <!-- RIGHT SIDEBAR -->

        <aside class="ec-sidebar-stack">

            <div class="ec-info-card">

                <h4>Delivery Assurance</h4>

                <ul class="ec-info-list">

                    <li>
                        <span class="ec-info-icon" aria-hidden="true">
                            &#10003;
                        </span>
                        <span>
                            <strong>Saved Securely:</strong>
                            Your addresses are saved for future orders.
                        </span>
                    </li>

                    <li>
                        <span class="ec-info-icon" aria-hidden="true">
                            &#10003;
                        </span>
                        <span>
                            <strong>Fast Dispatch:</strong>
                            Orders are packed carefully and dispatched promptly.
                        </span>
                    </li>

                    <li>
                        <span class="ec-info-icon" aria-hidden="true">
                            &#10003;
                        </span>
                        <span>
                            <strong>Privacy Protected:</strong>
                            Contact details are used for order delivery.
                        </span>
                    </li>

                </ul>

            </div>

            <div class="ec-info-card"
                style="background:linear-gradient(155deg,var(--ec-primary) 0%,var(--ec-primary-dark) 100%);color:#FFFFFF;border-color:transparent;">

                <h4 style="color:#FFFFFF;">Need Help?</h4>

                <p style="font-size:0.88rem;color:rgba(255,255,255,0.82);margin-bottom:14px;">
                    Questions about your delivery address or order items?
                    Our support team is ready to assist.
                </p>

                <a href="Contact.aspx"
                    class="ec-btn ec-btn-accent ec-btn-pill ec-btn-block">
                    Contact Support
                </a>

            </div>

        </aside>

    </div>

    <!-- TRUST BAR -->

    <div class="ec-trust-strip">

        <div class="ec-trust-strip-item">
            <span class="ec-trust-strip-icon" aria-hidden="true">
                &#10003;
            </span>
            <div>
                <p class="ec-value-title">Secure Shopping</p>
                <p class="ec-value-desc">Protected account &amp; session flow</p>
            </div>
        </div>

        <div class="ec-trust-strip-item">
            <span class="ec-trust-strip-icon" aria-hidden="true">
                &#8635;
            </span>
            <div>
                <p class="ec-value-title">Easy Returns</p>
                <p class="ec-value-desc">Hassle-free customer support</p>
            </div>
        </div>

        <div class="ec-trust-strip-item">
            <span class="ec-trust-strip-icon" aria-hidden="true">
                &#9733;
            </span>
            <div>
                <p class="ec-value-title">Trusted E-Cart Service</p>
                <p class="ec-value-desc">Quality products &amp; clear pricing</p>
            </div>
        </div>

    </div>

</asp:Content>
