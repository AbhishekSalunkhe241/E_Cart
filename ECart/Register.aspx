
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Register.aspx.cs"
    Inherits="ECart.Register" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Customer Registration - E-Cart</title>

    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin="anonymous" />
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700;800&family=Plus+Jakarta+Sans:wght@600;700;800&display=swap" rel="stylesheet" />
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <link href="Content/ECart.css" rel="stylesheet" />
    <link href="favicon.ico" rel="shortcut icon" type="image/x-icon" />

    <style>

        /* Registration Toast Notification */

        .ec-toast {
            position: fixed;
            top: 22px;
            right: 22px;
            z-index: 999999;
            display: flex;
            align-items: center;
            gap: 13px;
            width: min(380px, calc(100% - 32px));
            padding: 16px 19px;
            background: #ffffff;
            border: 1px solid #e2e8f0;
            border-radius: 13px;
            box-shadow: 0 12px 35px rgba(15, 23, 42, 0.18);
            opacity: 0;
            visibility: hidden;
            transform: translateY(-12px);
            transition: opacity .25s ease, transform .25s ease,
                        visibility .25s ease;
            pointer-events: none;
        }

        .ec-toast.ec-toast-show {
            opacity: 1;
            visibility: visible;
            transform: translateY(0);
        }

        .ec-toast-icon {
            flex-shrink: 0;
            width: 39px;
            height: 39px;
            border-radius: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 21px;
            font-weight: 700;
            background: #dcfce7;
            color: #16a34a;
        }

        .ec-toast.ec-toast-error .ec-toast-icon {
            background: #fee2e2;
            color: #dc2626;
        }

        .ec-toast-content {
            min-width: 0;
        }

        .ec-toast-content strong {
            display: block;
            color: #172554;
            font-size: 15px;
            font-weight: 700;
            margin-bottom: 3px;
        }

        .ec-toast-message {
            display: block;
            color: #64748b;
            font-size: 13px;
            line-height: 1.45;
        }

        @media (max-width: 480px) {
            .ec-toast {
                top: 12px;
                right: 12px;
                width: calc(100% - 24px);
            }
        }

    </style>

    <script>
        var ecRegisterToastTimer = null;

        function showEcRegisterToast(title, type) {

            var toast = document.getElementById('ecToast');
            var toastTitle = document.getElementById('ecToastTitle');
            var toastIcon = document.getElementById('ecToastIcon');

            if (!toast) return;

            if (ecRegisterToastTimer) {
                clearTimeout(ecRegisterToastTimer);
            }

            toastTitle.textContent = title;

            toast.classList.remove('ec-toast-error');

            if (type === 'error') {
                toast.classList.add('ec-toast-error');
                toastIcon.textContent = '\u2716';
            }
            else {
                toastIcon.textContent = '\u2713';
            }

            toast.classList.add('ec-toast-show');

            ecRegisterToastTimer = setTimeout(function () {
                toast.classList.remove('ec-toast-show');
                ecRegisterToastTimer = null;
            }, 2000);
        }
    </script>

</head>

<body class="ec-auth-body">

    <form id="form1" runat="server"
        autocomplete="off"
        class="ec-page-form">

        <!-- Top Navigation -->

        <header class="ec-auth-topbar">
            <div class="container ec-auth-topbar-inner">

                <a href="Default.aspx"
                   class="d-inline-flex align-items-center gap-2 text-decoration-none">

                    <span class="ec-brand-icon" aria-hidden="true">
                        <svg width="20" height="20"
                            viewBox="0 0 24 24"
                            fill="none"
                            stroke="currentColor"
                            stroke-width="2.2"
                            stroke-linecap="round"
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

                <div class="d-flex align-items-center gap-2">

                    <a href="Default.aspx"
                       class="ec-btn ec-btn-outline ec-btn-pill"
                       style="padding:7px 16px; font-size:0.86rem;">
                        Back to Store
                    </a>

                    <a href="Login.aspx"
                       class="ec-btn ec-btn-primary ec-btn-pill"
                       style="padding:7px 16px; font-size:0.86rem;">
                        Sign In
                    </a>

                </div>
            </div>
        </header>

        <!-- Registration Section -->

        <main class="ec-auth-wrapper">

            <div class="register-box">

                <!-- Left Information Panel -->

                <aside class="ec-auth-aside">

                    <div>

                        <span class="ec-auth-aside-badge">

                            <svg width="13" height="13"
                                viewBox="0 0 24 24"
                                fill="none"
                                stroke="currentColor"
                                stroke-width="2.4"
                                aria-hidden="true">

                                <path d="M16 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2"></path>
                                <circle cx="8.5" cy="7" r="4"></circle>
                                <line x1="20" y1="8" x2="20" y2="14"></line>
                                <line x1="23" y1="11" x2="17" y2="11"></line>
                            </svg>

                            Join E-Cart Today

                        </span>

                        <h2 style="font-size:1.65rem; font-weight:800; margin-bottom:10px;">
                            Create Your Account
                        </h2>

                        <p style="color:rgba(255,255,255,0.78); font-size:0.92rem; margin-bottom:0;">
                            Set up your E-Cart profile in seconds to start adding products to your cart and placing orders.
                        </p>

                    </div>

                    <ul class="ec-auth-perks">

                        <li>
                            <span class="ec-auth-perk-dot" aria-hidden="true">
                                <svg width="12" height="12" viewBox="0 0 24 24"
                                    fill="none" stroke="currentColor" stroke-width="2.6">
                                    <polyline points="20 6 9 17 4 12"></polyline>
                                </svg>
                            </span>
                            Quick &amp; secure registration
                        </li>

                        <li>
                            <span class="ec-auth-perk-dot" aria-hidden="true">
                                <svg width="12" height="12" viewBox="0 0 24 24"
                                    fill="none" stroke="currentColor" stroke-width="2.6">
                                    <polyline points="20 6 9 17 4 12"></polyline>
                                </svg>
                            </span>
                            Save addresses for one-click checkout
                        </li>

                        <li>
                            <span class="ec-auth-perk-dot" aria-hidden="true">
                                <svg width="12" height="12" viewBox="0 0 24 24"
                                    fill="none" stroke="currentColor" stroke-width="2.6">
                                    <polyline points="20 6 9 17 4 12"></polyline>
                                </svg>
                            </span>
                            Minimum 8-character password security
                        </li>

                    </ul>

                </aside>

                <!-- Right Registration Form -->

                <div class="ec-auth-form-pane">

                    <h1 class="ec-auth-title">
                        Create Account
                    </h1>

                    <p class="ec-auth-subtitle">
                        Fill in your details below to register as a customer.
                    </p>

                    <!-- Full Name -->

                    <div class="ec-auth-field">

                        <label for="<%= txtFullName.ClientID %>">
                            Full Name
                        </label>

                        <asp:TextBox ID="txtFullName" runat="server"
                            CssClass="ec-auth-input"
                            placeholder="Enter your full name"
                            autocomplete="off" />

                    </div>

                    <!-- Email -->

                    <div class="ec-auth-field">

                        <label for="<%= txtEmail.ClientID %>">
                            Email Address
                        </label>

                        <asp:TextBox ID="txtEmail" runat="server"
                            CssClass="ec-auth-input"
                            TextMode="Email"
                            placeholder="you@example.com"
                            autocomplete="off" />

                    </div>

                    <!-- Password -->

                    <div class="ec-auth-field">

                        <label for="<%= txtPassword.ClientID %>">
                            Password
                        </label>

                        <asp:TextBox ID="txtPassword" runat="server"
                            CssClass="ec-auth-input"
                            TextMode="Password"
                            placeholder="Minimum 8 characters"
                            autocomplete="new-password" />

                    </div>

                    <!-- Phone Number -->

                    <div class="ec-auth-field">

                        <label for="<%= txtPhone.ClientID %>">
                            Phone Number
                        </label>

                        <asp:TextBox ID="txtPhone" runat="server"
                            TextMode="Phone"
                            CssClass="ec-auth-input"
                            MaxLength="10"
                            placeholder="Enter 10-digit phone number"
                            oninput="this.value=this.value.replace(/[^0-9]/g,'').slice(0,10);">
                        </asp:TextBox>

                    </div>

                    <!-- Register Button -->

                    <asp:Button ID="btnRegister" runat="server"
                        Text="Register"
                        CssClass="register-btn"
                        OnClick="btnRegister_Click" />

                    <!-- Toast Notification -->

                    <div id="ecToast" class="ec-toast"
                        role="status" aria-live="polite">

                        <div id="ecToastIcon" class="ec-toast-icon">
                            &#10003;
                        </div>

                        <div class="ec-toast-content">

                            <strong id="ecToastTitle">Success!</strong>

                            <asp:Label ID="lblMessage" runat="server"
                                CssClass="ec-toast-message" />

                        </div>

                    </div>

                    <!-- Login Link -->

                    <div class="ec-auth-footer-link">

                        Already have an account?

                        <a href="Login.aspx">
                            Login here
                        </a>

                    </div>

                </div>

            </div>

        </main>

    </form>

</body>
</html>
