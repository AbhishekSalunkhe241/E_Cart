<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="AdminRegister.aspx.cs"
    Inherits="ECart.AdminRegister" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Admin Registration - E-Cart</title>

    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin="anonymous" />
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700;800&family=Plus+Jakarta+Sans:wght@600;700;800&display=swap" rel="stylesheet" />
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <link href="Content/ECart.css" rel="stylesheet" />
    <link href="favicon.ico" rel="shortcut icon" type="image/x-icon" />
</head>

<body class="ec-auth-body">

    <form id="form1" runat="server" autocomplete="off" class="ec-page-form">

        <header class="ec-auth-topbar">
            <div class="container ec-auth-topbar-inner">
                <a href="Default.aspx" class="d-inline-flex align-items-center gap-2 text-decoration-none">
                    <span class="ec-brand-icon" aria-hidden="true">
                        <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">
                            <path d="M6 2L3 6v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2V6l-3-4z"></path>
                            <line x1="3" y1="6" x2="21" y2="6"></line>
                            <path d="M16 10a4 4 0 0 1-8 0"></path>
                        </svg>
                    </span>
                    <span class="ec-brand-text">
                        <span class="ec-brand-name">E-Cart</span>
                        <span class="ec-brand-tagline">Admin Setup</span>
                    </span>
                </a>

                <div class="d-flex align-items-center gap-2">
                    <a href="Default.aspx" class="ec-btn ec-btn-outline ec-btn-pill" style="padding:7px 16px; font-size:0.86rem;">
                        Back to Store
                    </a>
                    <a href="Login.aspx" class="ec-btn ec-btn-primary ec-btn-pill" style="padding:7px 16px; font-size:0.86rem;">
                        Sign In
                    </a>
                </div>
            </div>
        </header>

        <main class="ec-auth-wrapper">

            <div class="register-box">

                <aside class="ec-auth-aside">
                    <div>
                        <span class="ec-auth-aside-badge">
                            <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.4" aria-hidden="true">
                                <path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z"></path>
                            </svg>
                            Protected Admin Setup
                        </span>
                        <h2 style="font-size:1.65rem; font-weight:800; margin-bottom:10px;">E-Cart Admin Portal</h2>
                        <p style="color:rgba(255,255,255,0.78); font-size:0.92rem; margin-bottom:0;">
                            Create the initial administrator account to manage catalog products, stock inventory, and store availability.
                        </p>
                    </div>

                    <ul class="ec-auth-perks">
                        <li>
                            <span class="ec-auth-perk-dot" aria-hidden="true">
                                <svg width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.6"><polyline points="20 6 9 17 4 12"></polyline></svg>
                            </span>
                            PBKDF2 salted password protection
                        </li>
                        <li>
                            <span class="ec-auth-perk-dot" aria-hidden="true">
                                <svg width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.6"><polyline points="20 6 9 17 4 12"></polyline></svg>
                            </span>
                            Public setup locks after first admin
                        </li>
                        <li>
                            <span class="ec-auth-perk-dot" aria-hidden="true">
                                <svg width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.6"><polyline points="20 6 9 17 4 12"></polyline></svg>
                            </span>
                            Sign in via Login.aspx as Admin
                        </li>
                    </ul>
                </aside>

                <div class="ec-auth-form-pane">

                    <!-- Registration Form (Only shown when EC_ADMINS has 0 rows or an admin is signed in) -->
                    <asp:Panel ID="pnlRegisterForm" runat="server">
                        <h1 class="ec-auth-title">Admin Registration</h1>
                        <p class="ec-auth-subtitle">
                            <asp:Label ID="lblSubtitle" runat="server"
                                Text="Register the initial administrator account for E-Cart." />
                        </p>

                        <div class="ec-auth-field">
                            <label for="<%= txtFullName.ClientID %>">Full Name</label>
                            <asp:TextBox ID="txtFullName" runat="server"
                                CssClass="ec-auth-input"
                                MaxLength="100"
                                placeholder="Enter administrator full name"
                                autocomplete="off" />
                        </div>

                        <div class="ec-auth-field">
                            <label for="<%= txtEmail.ClientID %>">Email Address</label>
                            <asp:TextBox ID="txtEmail" runat="server"
                                CssClass="ec-auth-input"
                                TextMode="Email"
                                MaxLength="150"
                                placeholder="admin@example.com"
                                autocomplete="off" />
                        </div>

                        <div class="ec-auth-field">
                            <label for="<%= txtPassword.ClientID %>">Password</label>
                            <asp:TextBox ID="txtPassword" runat="server"
                                CssClass="ec-auth-input"
                                TextMode="Password"
                                placeholder="Minimum 8 characters"
                                autocomplete="new-password" />
                        </div>

                        <div class="ec-auth-field">
                            <label for="<%= txtConfirmPassword.ClientID %>">Confirm Password</label>
                            <asp:TextBox ID="txtConfirmPassword" runat="server"
                                CssClass="ec-auth-input"
                                TextMode="Password"
                                placeholder="Re-enter your password"
                                autocomplete="new-password" />
                        </div>

                        <asp:Button ID="btnRegister" runat="server"
                            Text="Register Admin"
                            CssClass="register-btn"
                            OnClick="btnRegister_Click" />

                        <asp:Label ID="lblMessage" runat="server"
                            CssClass="ec-alert text-center" />

                        <div class="ec-auth-footer-link">
                            Already registered?
                            <a href="Login.aspx">Sign in here</a>
                        </div>
                    </asp:Panel>

                    <!-- Locked Notice (Shown when an admin already exists and visitor is not an authenticated admin) -->
                    <asp:Panel ID="pnlRegistrationLocked" runat="server" Visible="false">
                        <div class="ec-empty-state text-start">
                            <div class="ec-empty-icon mb-3" aria-hidden="true">
                                <svg width="26" height="26" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                                    <rect x="3" y="11" width="18" height="11" rx="2" ry="2"></rect>
                                    <path d="M7 11V7a5 5 0 0 1 10 0v4"></path>
                                </svg>
                            </div>
                            <h1 class="ec-auth-title" style="font-size:1.35rem;">Admin Registration Closed</h1>
                            <p class="text-muted mb-4" style="font-size:0.92rem;">
                                An administrator account already exists for E-Cart. Public admin registration is disabled for security. Please sign in using the Admin account type on the Login page.
                            </p>
                            <div class="d-flex gap-2 flex-wrap">
                                <a href="Login.aspx" class="ec-btn ec-btn-primary ec-btn-pill">
                                    Go to Login
                                </a>
                                <a href="Default.aspx" class="ec-btn ec-btn-outline ec-btn-pill">
                                    Back to Store
                                </a>
                            </div>
                        </div>
                    </asp:Panel>

                </div>

            </div>

            <div id="redirectLoader" class="redirect-loader">
                <div class="loader"></div>
                <h3 style="color:var(--ec-primary-dark); font-weight:800; margin-bottom:8px;">
                    Admin Registered Successfully!
                </h3>
                <p style="color:var(--ec-text-muted); margin:0;">
                    Redirecting to Login in
                    <span id="countdown" style="color:var(--ec-accent); font-weight:800;">3</span> seconds...
                </p>
            </div>

        </main>

    </form>

</body>
</html>
