
<%@ Page Title="My Account" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="MyAccount.aspx.cs"
    Inherits="ECart.MyAccount" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Breadcrumb -->
    <nav class="ec-breadcrumb-bar" aria-label="Breadcrumb">
        <a href="Default.aspx">Home</a>
        <span aria-hidden="true">&rsaquo;</span>
        <span class="ec-breadcrumb-current">My Account</span>
    </nav>

    <!-- Page Header -->
    <div class="ec-page-header">
        <div>
            <h1 class="ec-page-title">My Account</h1>
            <p class="ec-page-subtitle">
                Manage your personal profile details and saved delivery addresses.
            </p>
        </div>

        <div class="d-flex align-items-center gap-2 flex-wrap">
            <a href="Cart.aspx" class="ec-btn ec-btn-outline ec-btn-pill">
                View Cart &amp; Orders
            </a>
            <a href="Default.aspx" class="ec-btn ec-btn-primary ec-btn-pill">
                Continue Shopping
            </a>
        </div>
    </div>

 ```aspx
<!-- My Orders Section -->
<section class="ec-card mb-4">
    <div class="d-flex align-items-center justify-content-between flex-wrap gap-3">
        <div>
            <h2 class="ec-section-title mb-1">
                My Orders
            </h2>
            <p class="ec-section-subtitle mb-0">
                View your order history, payment status and delivery updates.
            </p>
        </div>

        <a href="MyOrders.aspx"
            class="ec-btn ec-btn-primary ec-btn-pill">
            View My Orders
        </a>
    </div>
</section>

<!-- My Wishlist Section -->
<section class="ec-card mb-4">
    <div class="d-flex align-items-center justify-content-between flex-wrap gap-3">
        <div>
            <h2 class="ec-section-title mb-1">
                My Wishlist
            </h2>
            <p class="ec-section-subtitle mb-0">
                View products you have saved for later.
            </p>
        </div>

        <a href="Wishlist.aspx"
            class="ec-btn ec-btn-primary ec-btn-pill">
            View My Wishlist
        </a>
    </div>
</section>
```

    <div class="ec-account-layout">

        <!-- Left Column: Profile Summary & Editing -->
        <section class="ec-card ec-account-profile-card" aria-labelledby="profileHeading">

            <div class="ec-account-profile-banner">
                <div class="ec-account-avatar" aria-hidden="true">
                    <asp:Label ID="lblAvatarInitial" runat="server" Text="U" />
                </div>
                <div>
                    <span class="ec-account-role-pill">Customer Account</span>
                    <h2 id="profileHeading" class="ec-account-heading">
                        <asp:Label ID="lblHeaderName" runat="server" Text="My Profile" />
                    </h2>
                    <p class="ec-account-subtext mb-0">
                        Keep your contact details up to date for smooth checkout &amp; delivery updates.
                    </p>
                </div>
            </div>

            <asp:Label ID="lblProfileMessage" runat="server" CssClass="ec-alert" />

            <!-- Profile Read-Only View -->
            <asp:Panel ID="pnlProfileView" runat="server">
                <div class="ec-profile-details-list">
                    <div class="ec-profile-detail-item">
                        <span class="ec-profile-detail-label">Full Name</span>
                        <span class="ec-profile-detail-value">
                            <asp:Label ID="lblProfileFullName" runat="server" />
                        </span>
                    </div>

                    <div class="ec-profile-detail-item">
                        <span class="ec-profile-detail-label">Email Address</span>
                        <span class="ec-profile-detail-value">
                            <asp:Label ID="lblProfileEmail" runat="server" />
                        </span>
                    </div>

                    <div class="ec-profile-detail-item">
                        <span class="ec-profile-detail-label">Phone Number</span>
                        <span class="ec-profile-detail-value">
                            <asp:Label ID="lblProfilePhone" runat="server" />
                        </span>
                    </div>
                </div>

                <div class="mt-4">
                    <asp:Button ID="btnEditProfile" runat="server"
                        Text="Edit Profile"
                        CssClass="ec-btn ec-btn-primary ec-btn-pill ec-btn-block"
                        OnClick="btnEditProfile_Click" />
                </div>
            </asp:Panel>

            <!-- Profile Edit Form -->
            <asp:Panel ID="pnlProfileEdit" runat="server" Visible="false">
                <div class="ec-form-group mb-3">
                    <label class="ec-form-label" for="<%= txtProfileFullName.ClientID %>">Full Name</label>
                    <asp:TextBox ID="txtProfileFullName" runat="server"
                        CssClass="ec-form-control"
                        MaxLength="100"
                        placeholder="Enter your full name" />
                </div>

                <div class="ec-form-group mb-3">
                    <label class="ec-form-label" for="<%= txtProfileEmail.ClientID %>">Email Address</label>
                    <asp:TextBox ID="txtProfileEmail" runat="server"
                        CssClass="ec-form-control"
                        TextMode="Email"
                        MaxLength="150"
                        placeholder="you@example.com" />
                </div>

                <div class="ec-form-group mb-4">
                    <label class="ec-form-label" for="<%= txtProfilePhone.ClientID %>">Phone Number</label>
                    <asp:TextBox ID="txtProfilePhone" runat="server"
                        CssClass="ec-form-control"
                        TextMode="Phone"
                        MaxLength="10"
                        placeholder="10-digit mobile number" />
                    <span class="ec-form-hint">Enter a valid 10-digit mobile number.</span>
                </div>

                <div class="d-flex gap-2 flex-wrap">
                    <asp:Button ID="btnSaveProfile" runat="server"
                        Text="Save Changes"
                        CssClass="ec-btn ec-btn-accent ec-btn-pill flex-grow-1"
                        OnClick="btnSaveProfile_Click" />

                    <asp:Button ID="btnCancelProfile" runat="server"
                        Text="Cancel"
                        CssClass="ec-btn ec-btn-outline ec-btn-pill"
                        CausesValidation="false"
                        OnClick="btnCancelProfile_Click" />
                </div>
            </asp:Panel>

        </section>

        <!-- Right Column: Saved Delivery Addresses -->
        <section class="ec-card" aria-labelledby="addressesHeading">

            <div class="ec-section-header mb-3">
                <div>
                    <div class="d-flex align-items-center gap-2 flex-wrap">
                        <h2 id="addressesHeading" class="ec-section-title" style="font-size:1.35rem;">
                            Saved Addresses
                        </h2>
                        <span class="ec-count-pill">
                            <asp:Label ID="lblAddressCount" runat="server" Text="0" /> saved
                        </span>
                    </div>
                    <p class="ec-section-subtitle">
                        Add multiple delivery addresses and choose your default shipping location.
                    </p>
                </div>

                <asp:Button ID="btnShowAddAddress" runat="server"
                    Text="+ Add New Address"
                    CssClass="ec-btn ec-btn-accent ec-btn-pill"
                    OnClick="btnShowAddAddress_Click" />
            </div>

            <asp:Label ID="lblAddressMessage" runat="server" CssClass="ec-alert" />

            <!-- Add / Edit Address Form -->
            <asp:Panel ID="pnlAddressForm" runat="server" Visible="false" CssClass="ec-address-form-panel mb-4">
                <div class="d-flex align-items-center justify-content-between mb-3">
                    <h3 class="mb-0" style="font-size:1.08rem;">
                        <asp:Label ID="lblAddressFormTitle" runat="server" Text="Add New Delivery Address" />
                    </h3>
                </div>

                <asp:HiddenField ID="hfEditingAddressId" runat="server" />

                <div class="ec-form-grid">
                    <div class="ec-form-group">
                        <label class="ec-form-label" for="<%= txtAddrFullName.ClientID %>">Recipient Full Name</label>
                        <asp:TextBox ID="txtAddrFullName" runat="server"
                            CssClass="ec-form-control"
                            MaxLength="100"
                            placeholder="Recipient name" />
                    </div>

                    <div class="ec-form-group">
                        <label class="ec-form-label" for="<%= txtAddrPhone.ClientID %>">Phone Number</label>
                        <asp:TextBox ID="txtAddrPhone" runat="server"
                            CssClass="ec-form-control"
                            TextMode="Phone"
                            MaxLength="15"
                            placeholder="10 to 15 digit number" />
                    </div>

                    <div class="ec-form-group ec-form-full">
                        <label class="ec-form-label" for="<%= txtAddrLine.ClientID %>">Street Address</label>
                        <asp:TextBox ID="txtAddrLine" runat="server"
                            CssClass="ec-form-control"
                            TextMode="MultiLine"
                            Rows="2"
                            MaxLength="500"
                            placeholder="House/Flat no., building, street, landmark" />
                    </div>

                    <div class="ec-form-group">
                        <label class="ec-form-label" for="<%= txtAddrCity.ClientID %>">City</label>
                        <asp:TextBox ID="txtAddrCity" runat="server"
                            CssClass="ec-form-control"
                            MaxLength="100"
                            placeholder="City / Town" />
                    </div>

                    <div class="ec-form-group">
                        <label class="ec-form-label" for="<%= txtAddrState.ClientID %>">State</label>
                        <asp:TextBox ID="txtAddrState" runat="server"
                            CssClass="ec-form-control"
                            MaxLength="100"
                            placeholder="State" />
                    </div>

                    <div class="ec-form-group">
                        <label class="ec-form-label" for="<%= txtAddrPincode.ClientID %>">PIN Code</label>
                        <asp:TextBox ID="txtAddrPincode" runat="server"
                            CssClass="ec-form-control"
                            MaxLength="10"
                            placeholder="6-digit PIN code" />
                    </div>

                    <div class="ec-form-group justify-content-end">
                        <label class="ec-checkbox-wrap">
                            <asp:CheckBox ID="chkSetDefault" runat="server" />
                            <span>Set as default delivery address</span>
                        </label>
                    </div>
                </div>

                <div class="ec-form-actions mt-3 pt-3">
                    <asp:Button ID="btnCancelAddress" runat="server"
                        Text="Cancel"
                        CssClass="ec-btn ec-btn-outline ec-btn-pill"
                        CausesValidation="false"
                        OnClick="btnCancelAddress_Click" />

                    <asp:Button ID="btnSaveAddress" runat="server"
                        Text="Save Address"
                        CssClass="ec-btn ec-btn-primary ec-btn-pill"
                        OnClick="btnSaveAddress_Click" />
                </div>
            </asp:Panel>

            <!-- Empty Addresses State -->
            <asp:Panel ID="pnlNoAddresses" runat="server" Visible="false" CssClass="ec-empty-state">
                <div class="ec-empty-icon" aria-hidden="true">
                    <svg width="28" height="28" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8">
                        <path d="M21 10c0 7-9 13-9 13s-9-6-9-13a9 9 0 0 1 18 0z"></path>
                        <circle cx="12" cy="10" r="3"></circle>
                    </svg>
                </div>
                <h3 style="font-size:1.05rem; margin-bottom:6px;">No Saved Delivery Addresses</h3>
                <p class="text-muted mb-3" style="font-size:0.9rem;">
                    Add your home, office, or family delivery addresses for faster ordering.
                </p>
                <asp:Button ID="btnEmptyAddAddress" runat="server"
                    Text="Add Your First Address"
                    CssClass="ec-btn ec-btn-primary ec-btn-pill"
                    OnClick="btnShowAddAddress_Click" />
            </asp:Panel>

            <!-- Addresses List -->
            <asp:Repeater ID="rptAddresses" runat="server" OnItemCommand="rptAddresses_ItemCommand">
                <HeaderTemplate>
                    <div class="ec-address-grid">
                </HeaderTemplate>

                <ItemTemplate>
                    <article class='<%# Convert.ToString(Eval("IS_DEFAULT")).ToUpperInvariant() == "Y" ? "ec-address-card ec-address-default" : "ec-address-card" %>'>

                        <div class="ec-address-card-top">
                            <div>
                                <h3 class="ec-address-name">
                                    <%# HttpUtility.HtmlEncode(Convert.ToString(Eval("FULL_NAME"))) %>
                                </h3>
                                <div class="ec-address-phone">
                                    <%# HttpUtility.HtmlEncode(Convert.ToString(Eval("PHONE"))) %>
                                </div>
                            </div>

                            <asp:PlaceHolder runat="server"
                                Visible='<%# Convert.ToString(Eval("IS_DEFAULT")).ToUpperInvariant() == "Y" %>'>
                                <span class="ec-default-badge">
                                    <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.6" aria-hidden="true">
                                        <polyline points="20 6 9 17 4 12"></polyline>
                                    </svg>
                                    Default Delivery Address
                                </span>
                            </asp:PlaceHolder>
                        </div>

                        <p class="ec-address-lines">
                            <%# HttpUtility.HtmlEncode(Convert.ToString(Eval("ADDRESS_LINE"))) %><br />
                            <%# HttpUtility.HtmlEncode(Convert.ToString(Eval("CITY"))) %>,
                            <%# HttpUtility.HtmlEncode(Convert.ToString(Eval("STATE"))) %> -
                            <strong><%# HttpUtility.HtmlEncode(Convert.ToString(Eval("PINCODE"))) %></strong>
                        </p>

                        <div class="ec-address-actions">
                            <asp:Button ID="btnSetDefault" runat="server"
                                Text="Select as Default"
                                CssClass="ec-btn ec-btn-outline ec-btn-sm"
                                CommandName="SetDefault"
                                CommandArgument='<%# Eval("ADDRESS_ID") %>'
                                Visible='<%# Convert.ToString(Eval("IS_DEFAULT")).ToUpperInvariant() != "Y" %>' />

                            <span class="ec-selected-text"
                                runat="server"
                                visible='<%# Convert.ToString(Eval("IS_DEFAULT")).ToUpperInvariant() == "Y" %>'>
                                Active Default
                            </span>

                            <div class="d-flex gap-2 ms-auto">
                                <asp:Button ID="btnEditAddress" runat="server"
                                    Text="Edit"
                                    CssClass="ec-btn ec-btn-outline ec-btn-sm"
                                    CommandName="EditAddress"
                                    CommandArgument='<%# Eval("ADDRESS_ID") %>' />

                                <asp:Button ID="btnDeleteAddress" runat="server"
                                    Text="Delete"
                                    CssClass="ec-btn ec-btn-danger-soft ec-btn-sm"
                                    CommandName="DeleteAddress"
                                    CommandArgument='<%# Eval("ADDRESS_ID") %>'
                                    OnClientClick="return confirm('Are you sure you want to delete this saved address?');" />
                            </div>
                        </div>

                    </article>
                </ItemTemplate>

                <FooterTemplate>
                    </div>
                </FooterTemplate>
            </asp:Repeater>

        </section>

    </div>

</asp:Content>
