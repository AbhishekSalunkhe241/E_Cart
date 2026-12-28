<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="ResetPassword.aspx.cs"
    Inherits="ECart.ResetPassword" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />

    <title>Reset Password | E-Cart</title>

    <link rel="preconnect" href="https://fonts.googleapis.com" />
  <link rel="preconnect"
      href="https://fonts.gstatic.com"
      crossorigin="anonymous" />

    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700;800&display=swap"
        rel="stylesheet" />

    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <link href="Content/ECart.css" rel="stylesheet" />

    <style>
        .ec-reset-password {
            min-height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 30px 15px;
            background: #f4f7fb;
            font-family: 'Inter', sans-serif;
        }

        .ec-reset-card {
            width: 100%;
            max-width: 460px;
            padding: 40px;
            background: #ffffff;
            border-radius: 16px;
            box-shadow: 0 8px 30px rgba(0, 0, 0, 0.08);
        }

        .ec-reset-card h2 {
            font-size: 26px;
            font-weight: 800;
            color: #172554;
            margin-bottom: 10px;
        }

        .ec-reset-description {
            color: #64748b;
            font-size: 14px;
            margin-bottom: 25px;
        }

        .ec-reset-card label {
            font-size: 14px;
            font-weight: 600;
            color: #334155;
            margin-bottom: 7px;
        }

        .ec-reset-input {
            width: 100%;
            height: 46px;
            padding: 10px 13px;
            border: 1px solid #cbd5e1;
            border-radius: 8px;
            margin-bottom: 18px;
            outline: none;
        }

        .ec-reset-input:focus {
            border-color: #2563eb;
            box-shadow: 0 0 0 3px rgba(37, 99, 235, 0.12);
        }

        .ec-reset-button {
            width: 100%;
            height: 46px;
            border: none;
            border-radius: 8px;
            background: #1d4ed8;
            color: white;
            font-weight: 700;
            cursor: pointer;
        }

        .ec-reset-button:hover {
            background: #1e40af;
        }

        .ec-auth-toast {
            display: block;
            padding: 11px 14px;
            border-radius: 8px;
            text-align: center;
            font-size: 13px;
            font-weight: 600;
            margin-bottom: 18px;
        }

        .ec-auth-toast-success {
            color: #166534;
            background: #dcfce7;
            border: 1px solid #86efac;
        }

        .ec-auth-toast-error {
            color: #991b1b;
            background: #fee2e2;
            border: 1px solid #fca5a5;
        }

        @media (max-width: 480px) {
            .ec-reset-card {
                padding: 28px 20px;
            }
        }
    </style>
</head>

<body>

    <form id="form1" runat="server">

        <section class="ec-reset-password">

            <div class="ec-reset-card">

                <h2>Reset Password</h2>

                <p class="ec-reset-description">
                    Create a new password for your E-Cart account.
                </p>

                <asp:Label ID="lblMessage"
                    runat="server"
                    Visible="false"
                    CssClass="ec-auth-toast">
                </asp:Label>

                <div>
                    <asp:Label ID="lblNewPassword"
                        runat="server"
                        AssociatedControlID="txtNewPassword">
                        New Password
                    </asp:Label>

                    <asp:TextBox ID="txtNewPassword"
                        runat="server"
                        TextMode="Password"
                        CssClass="ec-reset-input"
                        MaxLength="100"
                        placeholder="Enter new password">
                    </asp:TextBox>
                </div>

                <div>
                    <asp:Label ID="lblConfirmPassword"
                        runat="server"
                        AssociatedControlID="txtConfirmPassword">
                        Confirm New Password
                    </asp:Label>

                    <asp:TextBox ID="txtConfirmPassword"
                        runat="server"
                        TextMode="Password"
                        CssClass="ec-reset-input"
                        MaxLength="100"
                        placeholder="Confirm new password">
                    </asp:TextBox>
                </div>

                <asp:Button ID="btnResetPassword"
                    runat="server"
                    Text="Reset Password"
                    CssClass="ec-reset-button"
                    OnClick="btnResetPassword_Click" />

            </div>

        </section>

    </form>

</body>
</html>