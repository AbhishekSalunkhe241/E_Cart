# E-Cart — E-Commerce Web Application

A full-featured e-commerce web application built with **ASP.NET Web Forms (.NET Framework 4.8)**, **C#**, **Oracle Database (`Oracle.ManagedDataAccess`)**, **Bootstrap 5**, **SMTP OTP email delivery**, and **Cashfree Payment Gateway (Sandbox)**.

> **Important:** Payment processing is configured for the **Cashfree Sandbox** environment only (`https://sandbox.cashfree.com/pg`). No real credentials are committed to this repository; copy `ECart/Web.config.example` to `ECart/Web.config` and supply your own local configuration values before running the application.

---

## 1. Project Overview

E-Cart provides a complete online shopping storefront for customers alongside a role-separated administration portal for catalog management. Users can browse and search products, manage wishlists, carts, and delivery addresses, place orders with Cashfree Sandbox checkout, track order history, and recover accounts via 6-digit email OTP verification. Passwords are stored using salted **PBKDF2** hashing (`Rfc2898DeriveBytes`, 100,000 iterations).

---

## 2. Technologies Used

| Layer | Technology |
| --- | --- |
| Framework | ASP.NET Web Forms, .NET Framework 4.8 |
| Language | C# |
| Database | Oracle Database via `Oracle.ManagedDataAccess` (ADO.NET, v23.26.400) |
| Frontend | HTML5, CSS3 (`ECart.css`, `Site.css`), JavaScript, Bootstrap 5.2.3, jQuery 3.7.0, Modernizr 2.8.3 |
| Payments | Cashfree Payment Gateway API (`2025-01-01`, **Sandbox** environment) |
| Email / OTP | `System.Net.Mail.SmtpClient` (passwordless SMTP relay) |
| JSON Serialization | Newtonsoft.Json 13.0.3 |
| Bundling & Routing | Microsoft.AspNet.Web.Optimization, Microsoft.AspNet.FriendlyUrls |
| Security | PBKDF2 password hashing, parameterized Oracle SQL queries, session-based role separation |

---

## 3. Customer Features

- **Registration & Login** (`Register.aspx`, `Login.aspx`) with salted PBKDF2 password hashing and minimum 8-character password enforcement.
- **OTP-Based Forgot Password** (`ForgotPassword.aspx`, `VerifyOTP.aspx`, `ResetPassword.aspx`) with database-backed 5-minute OTP expiry and live countdown timer.
- **Home & Product Browsing** (`Default.aspx`, `Products.aspx`, `ProductDetails.aspx`) with category filtering and search.
- **Wishlist** (`Wishlist.aspx`) to save and manage favorite items.
- **Shopping Cart** (`Cart.aspx`) with quantity updates, item removal, and stock validation.
- **Customer Account Management** (`MyAccount.aspx`) for profile updates and saved address CRUD (add, edit, delete, default selection).
- **Checkout & Order Summary** (`Checkout.aspx`, `OrderSummary.aspx`) integrated with Cashfree Sandbox payment creation and verification.
- **Order History** (`MyOrders.aspx`) to review placed orders and line-item details.
- **Informational Pages** (`About.aspx`, `Contact.aspx`) and toast-style notification alerts.

---

## 4. Admin Features

- **Role-Based Admin Portal** (`AdminDashboard.aspx`) protected by `Session["ADMIN_ID"]`.
- **Category Management** (`ManageCategories.aspx`) to create, edit, and delete product categories (with dependency checks against existing products).
- **Product Management** (`AddProduct.aspx`, `ManageProducts.aspx`) to add, update, and remove catalog products (checking cart and order history references before deletion).
- **Initial / Authorized Admin Registration** (`AdminRegister.aspx`) allowing initial setup when `EC_ADMINS` is empty and restricting subsequent registrations to authenticated admins. *(Note: present in the project folder; include in `ECart.csproj` via Visual Studio if you wish to compile/publish it as part of the project.)*

---

## 5. OTP and SMTP Integration

Password recovery uses `ForgotPassword.aspx`, `VerifyOTP.aspx`, and `ResetPassword.aspx`:

1. A 6-digit OTP is generated and stored in `EC_PASSWORD_RESETS` with a 5-minute expiration window.
2. Any prior unused OTPs for that user are invalidated.
3. The OTP email is dispatched via `System.Net.Mail.SmtpClient` configured for a **passwordless SMTP relay** (`UseDefaultCredentials = false`, `Credentials = null`).
4. `VerifyOTP.aspx` queries Oracle for the remaining seconds and displays a countdown timer synchronized to the database timestamp.
5. Upon successful verification, the user can set a new PBKDF2-hashed password on `ResetPassword.aspx`.

Configure the SMTP relay in `ECart/Web.config` using `SmtpHost`, `SmtpPort`, `SmtpFrom`, and `SmtpEnableSsl`.

---

## 6. Cashfree Payment Integration

Payment handling is implemented in `ECart/CashfreeService.cs` using **Cashfree PG API version `2025-01-01`**.

> **Sandbox Environment Only:** `CashfreeService.cs` enforces `CashfreeEnvironment == "sandbox"` and targets `https://sandbox.cashfree.com/pg`. Production payments are intentionally disabled in code.

Key methods in `CashfreeService`:
- `CreateOrderAsync(...)` — creates an INR payment order with customer details and return URL.
- `GetPaymentsAsync(cashfreeOrderId)` — fetches payment attempts for an order.
- `IsPaymentSuccessfulAsync(cashfreeOrderId)` — verifies whether any payment attempt has status `SUCCESS`.

Obtain test credentials from the Cashfree Sandbox Merchant Dashboard and add them to your local `ECart/Web.config`.

---

## 7. Oracle Database Integration

All database access is centralized in `ECart/DBConnection.cs`, which reads the `OracleConnection` connection string from `Web.config` and returns an `OracleConnection` instance using `Oracle.ManagedDataAccess.Client`.

Application queries use parameterized Oracle SQL commands (`OracleCommand` with bind variables) and transactions where multi-step integrity is required.

---

## 8. Project Structure

```text
ECart/
├── ECart.sln                          # Visual Studio solution file
├── .gitignore                         # Ignores build output, secrets, wallets, local Web.config
├── README.md                          # Project documentation
└── ECart/
    ├── ECart.csproj                   # ASP.NET Web Forms project (.NET Framework 4.8)
    ├── packages.config                # NuGet package manifest
    ├── Bundle.config                  # CSS bundle configuration
    ├── Global.asax / Global.asax.cs   # Application startup (routes & bundles)
    ├── Web.config.example             # Sanitized Web.config template (copy to Web.config)
    ├── Web.Debug.config               # Debug transform
    ├── Web.Release.config             # Release transform
    ├── DBConnection.cs                # Oracle database connection helper
    ├── CashfreeService.cs             # Cashfree Sandbox REST client
    ├── Site.Master / Site.Mobile.Master
    ├── ViewSwitcher.ascx
    ├── App_Start/
    │   ├── BundleConfig.cs
    │   └── RouteConfig.cs
    ├── Content/                       # Bootstrap 5 CSS, Site.css, ECart.css
    ├── Scripts/                       # Bootstrap JS, jQuery 3.7, Modernizr, WebForms scripts
    ├── Images/                        # Product image assets
    ├── Properties/AssemblyInfo.cs
    ├── Default.aspx, About.aspx, Contact.aspx
    ├── Products.aspx, ProductDetails.aspx
    ├── Register.aspx, Login.aspx, ForgotPassword.aspx, VerifyOTP.aspx, ResetPassword.aspx
    ├── Cart.aspx, Wishlist.aspx, Checkout.aspx, OrderSummary.aspx
    ├── MyAccount.aspx, MyOrders.aspx
    ├── AdminDashboard.aspx, AdminRegister.aspx
    ├── AddProduct.aspx, ManageProducts.aspx, ManageCategories.aspx
    └── *.xsd                          # Oracle ODP.NET configuration schemas
```

---

## 9. Prerequisites

- **Windows** with **Visual Studio 2022** (or 2019+) and the **ASP.NET and web development** workload.
- **.NET Framework 4.8 Developer Pack**.
- **IIS Express** (included with Visual Studio).
- **Oracle Database** accessible over TCP (or Oracle XE / cloud/local instance).
- **Cashfree Sandbox** merchant account (`App ID` and `Secret Key`).
- **SMTP relay server** reachable from your machine (for OTP email testing).
- **NuGet Package Restore** enabled in Visual Studio.

---

## 10. Installation Instructions

1. **Clone the repository:**
   ```bash
   git clone <your-private-repository-url>
   cd ECart
   ```
2. **Create your local `Web.config`:**
   ```powershell
   Copy-Item ECart\Web.config.example ECart\Web.config
   ```
3. **Configure `ECart/Web.config`** with your Oracle connection string, Cashfree Sandbox credentials, and SMTP relay settings (see Section 11).
4. **Open `ECart.sln`** in Visual Studio.
5. **Restore NuGet packages:** right-click the solution in Solution Explorer and select **Restore NuGet Packages**.

---

## 11. Web.config Configuration Instructions

Edit your local `ECart/Web.config` (this file is listed in `.gitignore` and must never be committed):

### `<appSettings>`

| Key | Description | Example / Placeholder |
| --- | --- | --- |
| `CashfreeAppId` | Cashfree Sandbox App ID (`x-client-id`) | `YOUR_CASHFREE_SANDBOX_APP_ID` |
| `CashfreeSecretKey` | Cashfree Sandbox Secret Key (`x-client-secret`) | `YOUR_CASHFREE_SANDBOX_SECRET_KEY` |
| `CashfreeEnvironment` | Must remain `sandbox` | `sandbox` |
| `SmtpHost` | Hostname or IP of your SMTP relay | `smtp.example.com` |
| `SmtpPort` | SMTP relay port | `25` |
| `SmtpFrom` | Sender email address for OTP emails | `noreply@example.com` |
| `SmtpEnableSsl` | `true` or `false` depending on relay | `false` |

### `<connectionStrings>`

```xml
<add name="OracleConnection"
     connectionString="User Id=YOUR_DB_USERNAME;Password=YOUR_DB_PASSWORD;Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=YOUR_ORACLE_HOST)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=YOUR_SERVICE_NAME)));"
     providerName="Oracle.ManagedDataAccess.Client" />
```

---

## 12. Database Setup Instructions

Provision an Oracle schema containing the tables and sequences referenced by the application:

**Tables:**
- `EC_USERS`
- `EC_ADMINS`
- `EC_CATEGORIES`
- `EC_PRODUCTS`
- `EC_CART`
- `EC_WISHLIST`
- `EC_ADDRESSES`
- `EC_ORDERS`
- `EC_ORDER_DETAILS`
- `EC_PASSWORD_RESETS`

**Sequences:**
- `EC_USERS_SEQ`
- `EC_ADMINS_SEQ`
- `EC_CART_SEQ`
- `EC_WISHLIST_SEQ`
- `EC_ADDRESSES_SEQ`
- `EC_ORDERS_SEQ`
- `EC_ORDER_DETAILS_SEQ`
- `EC_PASSWORD_RESETS_SEQ`

*(Database DDL scripts and seed data are not included in this repository to avoid committing environment-specific or customer data.)*

---

## 13. How to Run the Application in Visual Studio

1. Confirm `ECart/Web.config` exists and contains valid local settings for Oracle, Cashfree Sandbox, and SMTP.
2. Open `ECart.sln` in Visual Studio.
3. Right-click the solution and click **Restore NuGet Packages** (if not restored automatically).
4. Set **ECart** as the Startup Project and `Default.aspx` as the Start Page (default IIS Express SSL URL: `https://localhost:44369/`).
5. Build the solution (`Ctrl + Shift + B`) and press `F5` (Debug) or `Ctrl + F5` (Start Without Debugging).

---

## Security Notes

- `ECart/Web.config`, Oracle wallets (`*.sso`, `*.p12`, `tnsnames.ora`, `sqlnet.ora`), certificates/keys, database backups, and Visual Studio user/build files are excluded via `.gitignore`.
- Never commit real database credentials, Cashfree keys, SMTP passwords, or customer exports — even in a private repository.
