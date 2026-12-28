
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="VerifyOTP.aspx.cs"
    Inherits="ECart.VerifyOTP" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />

    <title>E-Cart - Verify OTP</title>

    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin="anonymous" />

    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700;800&family=Plus+Jakarta+Sans:wght@600;700;800&display=swap"
        rel="stylesheet" />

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

        .ec-otp-input {
            text-align: center;
            letter-spacing: 10px;
            font-size: 1.4rem !important;
            font-weight: 700;
        }

        .ec-otp-info {
            margin-bottom: 22px;
            color: #64748b;
            font-size: 0.9rem;
            line-height: 1.6;
        }

        /* OTP Countdown Timer */
        .ec-otp-timer-box {
            margin-bottom: 22px;
            padding: 15px;
            border-radius: 12px;
            background: #eff6ff;
            border: 1px solid #bfdbfe;
            text-align: center;
        }

        .ec-otp-timer-label {
            display: block;
            margin-bottom: 5px;
            font-size: 0.82rem;
            font-weight: 600;
            color: #475569;
        }

        .ec-otp-timer {
            display: block;
            font-size: 1.8rem;
            font-weight: 800;
            letter-spacing: 2px;
            color: #16a34a;
            font-variant-numeric: tabular-nums;
        }

        .ec-otp-timer-warning {
            color: #d97706;
        }

        .ec-otp-timer-danger {
            color: #dc2626;
        }

        .ec-otp-expired {
            color: #dc2626;
            font-size: 0.9rem;
            font-weight: 700;
            margin-top: 5px;
        }

        .ec-otp-progress {
            width: 100%;
            height: 6px;
            background: #dbeafe;
            border-radius: 20px;
            overflow: hidden;
            margin-top: 10px;
        }

        .ec-otp-progress-bar {
            height: 100%;
            width: 100%;
            background: #16a34a;
            border-radius: 20px;
            transition: width 1s linear;
        }

        .ec-otp-progress-bar.warning {
            background: #d97706;
        }

        .ec-otp-progress-bar.danger {
            background: #dc2626;
        }

        .ec-otp-expired-message {
            display: none;
            margin-top: 10px;
            color: #dc2626;
            font-size: 0.85rem;
            font-weight: 600;
        }

        .ec-otp-verify-disabled {
            opacity: 0.55 !important;
            cursor: not-allowed !important;
        }
    </style>

    <script type="text/javascript">

        var otpTimerInterval = null;
        var otpInitialSeconds = 300;
        var otpRemainingSeconds = 300;

        function startOtpCountdown(seconds, buttonId) {

            if (otpTimerInterval !== null) {
                clearInterval(otpTimerInterval);
            }

            otpInitialSeconds = Math.max(0, seconds);
            otpRemainingSeconds = otpInitialSeconds;

            var timerElement =
                document.getElementById("otpTimer");

            var progressBar =
                document.getElementById("otpProgressBar");

            var expiredMessage =
                document.getElementById("otpExpiredMessage");

            var verifyButton =
                document.getElementById(buttonId);

            function updateTimer() {

                var minutes = Math.floor(
                    otpRemainingSeconds / 60
                );

                var seconds = otpRemainingSeconds % 60;

                var formattedTime =
                    String(minutes).padStart(2, '0') +
                    ":" +
                    String(seconds).padStart(2, '0');

                timerElement.textContent = formattedTime;

                timerElement.classList.remove(
                    "ec-otp-timer-warning",
                    "ec-otp-timer-danger"
                );

                progressBar.classList.remove(
                    "warning",
                    "danger"
                );

                var percentage =
                    otpInitialSeconds > 0
                    ? (otpRemainingSeconds / otpInitialSeconds) * 100
                    : 0;

                progressBar.style.width =
                    Math.max(0, percentage) + "%";

                if (otpRemainingSeconds <= 0) {

                    timerElement.textContent = "00:00";

                    timerElement.classList.add(
                        "ec-otp-timer-danger"
                    );

                    progressBar.classList.add("danger");

                    expiredMessage.style.display = "block";

                    expiredMessage.textContent =
                        "Your OTP has expired. Please request a new OTP.";

                    if (verifyButton) {
                        verifyButton.disabled = true;

                        verifyButton.classList.add(
                            "ec-otp-verify-disabled"
                        );
                    }

                    clearInterval(otpTimerInterval);

                    return;
                }

                if (otpRemainingSeconds <= 30) {

                    timerElement.classList.add(
                        "ec-otp-timer-danger"
                    );

                    progressBar.classList.add("danger");

                }
                else if (otpRemainingSeconds <= 60) {

                    timerElement.classList.add(
                        "ec-otp-timer-warning"
                    );

                    progressBar.classList.add("warning");

                }

            }

            if (otpRemainingSeconds <= 0) {
                updateTimer();
                return;
            }

            if (verifyButton) {
                verifyButton.disabled = false;

                verifyButton.classList.remove(
                    "ec-otp-verify-disabled"
                );
            }

            expiredMessage.style.display = "none";

            updateTimer();

            otpTimerInterval = setInterval(function () {

                if (otpRemainingSeconds > 0) {
                    otpRemainingSeconds--;
                }

                updateTimer();

            }, 1000);

        }

    </script>

</head>

<body class="ec-auth-body">

    <form id="form1" runat="server"
        autocomplete="off"
        class="ec-page-form">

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
                            Secure Verification
                        </span>

                        <h2 style="font-size:1.65rem; font-weight:800; margin-bottom:10px;">
                            Verify Your Email
                        </h2>

                        <p style="color:rgba(255,255,255,0.78); font-size:0.92rem; margin-bottom:0;">

                            Enter the six-digit one-time password sent to your registered email address to continue recovering your account.

                        </p>

                    </div>

                    <ul class="ec-auth-perks">

                        <li>
                            <span class="ec-auth-perk-dot">✓</span>
                            Six-digit OTP verification
                        </li>

                        <li>
                            <span class="ec-auth-perk-dot">✓</span>
                            OTP valid for five minutes
                        </li>

                        <li>
                            <span class="ec-auth-perk-dot">✓</span>
                            Limited verification attempts
                        </li>

                    </ul>

                </aside>

                <div class="ec-auth-form-pane">

                    <h1 class="ec-auth-title">
                        Verify OTP
                    </h1>

                    <p class="ec-auth-subtitle">
                        Enter the OTP sent to your registered email address.
                    </p>

                    <p class="ec-otp-info">
                        Please check your inbox and spam folder for the verification code.
                    </p>

                    <!-- OTP Countdown -->
                    <div class="ec-otp-timer-box">

                        <span class="ec-otp-timer-label">
                            OTP expires in
                        </span>

                        <span id="otpTimer" class="ec-otp-timer">
                            05:00
                        </span>

                        <div class="ec-otp-progress">

                            <div id="otpProgressBar"
                                class="ec-otp-progress-bar">
                            </div>

                        </div>

                        <div id="otpExpiredMessage"
                            class="ec-otp-expired-message">

                            Your OTP has expired. Please request a new OTP.

                        </div>

                    </div>

                    <div class="ec-auth-field">

                        <asp:Label ID="lblOTP" runat="server"
                            AssociatedControlID="txtOTP">

                            Enter 6-Digit OTP

                        </asp:Label>

                        <asp:TextBox ID="txtOTP" runat="server"
                            CssClass="input-box ec-auth-input ec-otp-input"
                            TextMode="SingleLine"
                            MaxLength="6"
                            placeholder="000000"
                            inputmode="numeric"
                            autocomplete="one-time-code">
                        </asp:TextBox>

                    </div>

                    <asp:Button ID="btnVerifyOTP" runat="server"
                        Text="Verify OTP"
                        CssClass="login-btn"
                        OnClick="btnVerifyOTP_Click" />

                    <asp:Label ID="lblMessage" runat="server"
                        CssClass="ec-auth-toast">
                    </asp:Label>

                    <a href="ForgotPassword.aspx"
                        class="ec-auth-back-link">

                        ← Back to Forgot Password

                    </a>

                </div>

            </div>

        </main>

    </form>

</body>
</html>
