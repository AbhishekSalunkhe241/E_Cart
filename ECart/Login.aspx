<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Login.aspx.cs"
    Inherits="ECart.Login" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">

    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />

    <title>E-Cart Login</title>

    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin="anonymous" />

    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700;800&family=Plus+Jakarta+Sans:wght@600;700;800&display=swap" rel="stylesheet" />

    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <link href="Content/ECart.css" rel="stylesheet" />
    <link href="favicon.ico" rel="shortcut icon" type="image/x-icon" />

    <style>

        /* Login Toast Notification */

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

        /* Forgot Password Link */

        .ec-forgot-password {
            display: block;
            text-align: right;
            margin-top: -8px;
            margin-bottom: 20px;
            font-size: 0.88rem;
            font-weight: 600;
            color: #2563eb;
            text-decoration: none;
        }

        .ec-forgot-password:hover {
            color: #1d4ed8;
            text-decoration: underline;
        }

        /* Mobile Toast */

        @media (max-width: 480px) {
            .ec-toast {
                top: 12px;
                right: 12px;
                width: calc(100% - 24px);
            }
        }

    </style>

    <script>

        var ecLoginToastTimer = null;

        function showEcLoginToast(title, type) {

            var toast = document.getElementById('ecToast');
            var toastTitle = document.getElementById('ecToastTitle');
            var toastIcon = document.getElementById('ecToastIcon');

            if (!toast) return;

            if (ecLoginToastTimer) {
                clearTimeout(ecLoginToastTimer);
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

            ecLoginToastTimer = setTimeout(function () {

                toast.classList.remove('ec-toast-show');
                ecLoginToastTimer = null;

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

                    <a href="Register.aspx"
                       class="ec-btn ec-btn-primary ec-btn-pill"
                       style="padding:7px 16px; font-size:0.86rem;">

                        Create Account

                    </a>

                </div>

            </div>

        </header>

        <!-- Login Section -->

        <main class="ec-auth-wrapper">

            <div class="login-container">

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

                                <rect x="3" y="11" width="18" height="11" rx="2" ry="2"></rect>
                                <path d="M7 11V7a5 5 0 0 1 10 0v4"></path>

                            </svg>

                            Secure Member Access

                        </span>

                        <h2 style="font-size:1.65rem; font-weight:800; margin-bottom:10px;">

                            Welcome Back to E-Cart

                        </h2>

                        <p style="color:rgba(255,255,255,0.78); font-size:0.92rem; margin-bottom:0;">

                            Sign in to manage your shopping cart, save delivery addresses, and check out faster.

                        </p>

                    </div>

                    <ul class="ec-auth-perks">

                        <li>

                            <span class="ec-auth-perk-dot" aria-hidden="true">

                                <svg width="12" height="12"
                                    viewBox="0 0 24 24"
                                    fill="none"
                                    stroke="currentColor"
                                    stroke-width="2.6">

                                    <polyline points="20 6 9 17 4 12"></polyline>

                                </svg>

                            </span>

                            Synced shopping cart across sessions

                        </li>

                        <li>

                            <span class="ec-auth-perk-dot" aria-hidden="true">

                                <svg width="12" height="12"
                                    viewBox="0 0 24 24"
                                    fill="none"
                                    stroke="currentColor"
                                    stroke-width="2.6">

                                    <polyline points="20 6 9 17 4 12"></polyline>

                                </svg>

                            </span>

                            Saved delivery details for quick checkout

                        </li>

                        <li>

                            <span class="ec-auth-perk-dot" aria-hidden="true">

                                <svg width="12" height="12"
                                    viewBox="0 0 24 24"
                                    fill="none"
                                    stroke="currentColor"
                                    stroke-width="2.6">

                                    <polyline points="20 6 9 17 4 12"></polyline>

                                </svg>

                            </span>

                            Protected account authentication

                        </li>

                    </ul>

                </aside>

                <!-- Right Login Form -->

                <div class="ec-auth-form-pane">

                    <h1 class="ec-auth-title">

                        Sign In

                    </h1>

                    <p class="ec-auth-subtitle">

                        Enter your registered email and password to continue.

                    </p>

                    <!-- Email -->

                    <div class="ec-auth-field">

                        <asp:Label ID="lblEmail" runat="server"
                            AssociatedControlID="txtEmail">

                            Email Address

                        </asp:Label>

                        <asp:TextBox ID="txtEmail" runat="server"
                            CssClass="input-box ec-auth-input"
                            TextMode="Email"
                            placeholder="Enter your registered email address"
                            autocomplete="off"
                            ReadOnly="true"
                            onfocus="this.removeAttribute('readonly')">
                        </asp:TextBox>

                    </div>

                    <!-- Password -->

                    <div class="ec-auth-field">

                        <asp:Label ID="lblPassword" runat="server"
                            AssociatedControlID="txtPassword">

                            Password

                        </asp:Label>

                        <asp:TextBox ID="txtPassword" runat="server"
                            CssClass="input-box ec-auth-input"
                            TextMode="Password"
                            placeholder="Enter your password"
                            autocomplete="new-password"
                            ReadOnly="true"
                            onfocus="this.removeAttribute('readonly')">
                        </asp:TextBox>

                    </div>

                    <!-- Forgot Password -->

                    <a href="ForgotPassword.aspx"
                       class="ec-forgot-password">

                        Forgot Password?

                    </a>

                    <!-- Login Button -->

                    <asp:Button ID="btnLogin" runat="server"
                        Text="Login"
                        CssClass="login-btn"
                        OnClick="btnLogin_Click" />

                    <!-- Toast Notification -->

                    <div id="ecToast" class="ec-toast"
                        role="status" aria-live="polite">

                        <div id="ecToastIcon" class="ec-toast-icon">

                            &#10003;

                        </div>

                        <div class="ec-toast-content">

                            <strong id="ecToastTitle">Success!</strong>

                            <asp:Label ID="lblMessage" runat="server"
                                CssClass="ec-toast-message">
                            </asp:Label>

                        </div>

                    </div>

                    <!-- Register Link -->

                    <div class="ec-auth-footer-link">

                        New to E-Cart?

                        <a href="Register.aspx">

                            Create an account

                        </a>

                    </div>

                </div>

            </div>

        </main>

    </form>

</body>
</html>