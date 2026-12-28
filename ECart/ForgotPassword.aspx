<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="ForgotPassword.aspx.cs"
    Inherits="ECart.ForgotPassword" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>E-Cart - Forgot Password</title>

    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin="anonymous" />
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700;800&family=Plus+Jakarta+Sans:wght@600;700;800&display=swap" rel="stylesheet" />
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <link href="Content/ECart.css" rel="stylesheet" />
    <link href="favicon.ico" rel="shortcut icon" type="image/x-icon" />

    <style>
        .ec-auth-toast {
            display: none;
            margin-top: 16px;
            padding: 12px 16px;
            border-radius: 10px;
            font-size: 0.9rem;
            font-weight: 600;
            text-align: center;
        }

        .ec-auth-toast-success {
            display: block;
            color: #166534;
            background: #dcfce7;
            border: 1px solid #86efac;
        }

        .ec-auth-toast-error {
            display: block;
            color: #991b1b;
            background: #fee2e2;
            border: 1px solid #fca5a5;
        }

        .ec-auth-back-link {
            display: block;
            margin-top: 20px;
            text-align: center;
            font-size: 0.9rem;
            font-weight: 600;
            color: #2563eb;
            text-decoration: none;
        }

        .ec-auth-back-link:hover {
            color: #1d4ed8;
            text-decoration: underline;
        }
    </style>
</head>

<body class="ec-auth-body">

    <form id="form1" runat="server"
        autocomplete="off" class="ec-page-form">

        <header class="ec-auth-topbar">
            <div class="container ec-auth-topbar-inner">

                <a href="Default.aspx"
                    class="d-inline-flex align-items-center gap-2 text-decoration-none">

                    <span class="ec-brand-icon" aria-hidden="true">
                        <svg width="20" height="20" viewBox="0 0 24 24"
                            fill="none" stroke="currentColor"
                            stroke-width="2.2" stroke-linecap="round"
                            stroke-linejoin="round">
                            <path d="M6 2L3 6v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2V6l-3-4z"></path>
                            <line x1="3" y1="6" x2="21" y2="6"></line>
                            <path d="M16 10a4 4 0 0 1-8 0"></path>
                        </svg>
                    </span>

                    <span class="ec-brand-text">
                        <span class="ec-brand-name">E-Cart</span>
                        <span class="ec-brand-tagline">Online Store</span>
                    </span>

                </a>

                <a href="Default.aspx"
                    class="ec-btn ec-btn-outline ec-btn-pill"
                    style="padding:7px 16px; font-size:0.86rem;">
                    Back to Store
                </a>

            </div>
        </header>

        <main class="ec-auth-wrapper">

            <div class="login-container">

                <aside class="ec-auth-aside">

                    <div>

                        <span class="ec-auth-aside-badge">
                            Secure Account Recovery
                        </span>

                        <h2 style="font-size:1.65rem; font-weight:800; margin-bottom:10px;">
                            Forgot Your Password?
                        </h2>

                        <p style="color:rgba(255,255,255,0.78); font-size:0.92rem; margin-bottom:0;">
                            Don't worry. Verify your registered email
                            address using a one-time password and
                            securely recover your E-Cart account.
                        </p>

                    </div>

                    <ul class="ec-auth-perks">

                        <li>
                            <span class="ec-auth-perk-dot">✓</span>
                            Secure email verification
                        </li>

                        <li>
                            <span class="ec-auth-perk-dot">✓</span>
                            Six-digit one-time password
                        </li>

                        <li>
                            <span class="ec-auth-perk-dot">✓</span>
                            Protected password reset
                        </li>

                    </ul>

                </aside>

                <div class="ec-auth-form-pane">

                    <h1 class="ec-auth-title">
                        Forgot Password
                    </h1>

                    <p class="ec-auth-subtitle">
                        Enter your registered email address to
                        receive a password reset OTP.
                    </p>

                    <div class="ec-auth-field">

                        <label for="<%= txtEmail.ClientID %>">
                            Registered Email Address
                        </label>

                        <asp:TextBox ID="txtEmail" runat="server"
                            CssClass="input-box ec-auth-input"
                            TextMode="Email"
                            placeholder="you@example.com"
                            MaxLength="254">
                        </asp:TextBox>

                    </div>

                    <asp:Button ID="btnSendOTP" runat="server"
                        Text="Send OTP"
                        CssClass="login-btn"
                        OnClick="btnSendOTP_Click" />

                    <asp:Label ID="lblMessage" runat="server"
                        CssClass="ec-auth-toast">
                    </asp:Label>

                    <a href="Login.aspx" class="ec-auth-back-link">
                        ← Back to Login
                    </a>

                </div>

            </div>

        </main>

    </form>

</body>
</html>
