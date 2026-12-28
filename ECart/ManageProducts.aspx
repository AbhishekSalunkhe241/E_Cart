
<%@ Page Title="Manage Products" Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="ManageProducts.aspx.cs"
    Inherits="ECart.ManageProducts" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .manage-products-table {
            width: 100%;
            min-width: 1150px;
            table-layout: fixed;
            margin-bottom: 0;
        }

        .manage-products-table th,
        .manage-products-table td {
            vertical-align: middle !important;
            overflow-wrap: break-word;
        }

        .manage-products-table th:nth-child(1),
        .manage-products-table td:nth-child(1) {
            width: 55px;
        }

        .manage-products-table th:nth-child(2),
        .manage-products-table td:nth-child(2) {
            width: 130px;
        }

        .manage-products-table th:nth-child(3),
        .manage-products-table td:nth-child(3) {
            width: 120px;
        }

        .manage-products-table th:nth-child(4),
        .manage-products-table td:nth-child(4) {
            width: 180px;
        }

        .manage-products-table th:nth-child(5),
        .manage-products-table td:nth-child(5) {
            width: 100px;
        }

        .manage-products-table th:nth-child(6),
        .manage-products-table td:nth-child(6) {
            width: 75px;
        }

        .manage-products-table th:nth-child(7),
        .manage-products-table td:nth-child(7) {
            width: 180px;
            overflow-wrap: anywhere;
            word-break: break-all;
        }

        .manage-products-table th:nth-child(8),
        .manage-products-table td:nth-child(8) {
            width: 85px;
        }

        .manage-products-table th:nth-child(9),
        .manage-products-table td:nth-child(9) {
            width: 110px;
        }

        .manage-products-table th:nth-child(10),
        .manage-products-table td:nth-child(10) {
            width: 120px;
        }

        .manage-products-table th:nth-child(11),
        .manage-products-table td:nth-child(11) {
            width: 90px;
        }

        .manage-products-table input[type="text"] {
            width: 100%;
            min-width: 0;
            box-sizing: border-box;
        }

        .manage-products-table a {
            white-space: nowrap;
        }

        .products-table-wrapper {
            width: 100%;
            overflow-x: auto;
        }

        /* Toast Notification */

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

    <div class="container py-5">

        <!-- Page Heading -->

        <div class="d-flex justify-content-between align-items-center mb-4 flex-wrap gap-3">

            <div>
                <h2 class="fw-bold">Manage Products</h2>
                <p class="text-muted mb-0">
                    View, edit and manage your store products.
                </p>
            </div>

            <div class="d-flex gap-2 flex-wrap">

                <a href="AdminDashboard.aspx"
                   class="btn btn-outline-secondary">
                    ← Back to Dashboard
                </a>

                <a href="AddProduct.aspx" class="btn btn-primary">
                    + Add Product
                </a>

            </div>

        </div>

        <!-- Update Panel: Search, Toast and Products Grid -->

        <asp:UpdatePanel ID="upManageProducts"
            runat="server"
            UpdateMode="Conditional"
            ChildrenAsTriggers="true">

            <ContentTemplate>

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

                <!-- Products Table Card -->

                <div class="card shadow-sm border-0">

                    <div class="card-body">

                        <!-- Product Search -->

                        <div class="row g-2 mb-4">

                            <div class="col-md-6 col-lg-5">

                                <asp:TextBox ID="txtSearch" runat="server"
                                    CssClass="form-control"
                                    placeholder="Search by product name or category..."
                                    autocomplete="off">
                                </asp:TextBox>

                            </div>

                            <div class="col-auto">

                                <asp:Button ID="btnSearch" runat="server"
                                    Text="Search"
                                    CssClass="btn btn-primary"
                                    OnClick="btnSearch_Click"
                                    CausesValidation="false" />

                            </div>

                            <div class="col-auto">

                                <asp:Button ID="btnClearSearch" runat="server"
                                    Text="Clear Search"
                                    CssClass="btn btn-outline-secondary"
                                    OnClick="btnClearSearch_Click"
                                    CausesValidation="false" />

                            </div>

                        </div>

                        <!-- Products Grid -->

                        <div class="products-table-wrapper">

                            <asp:GridView ID="gvProducts" runat="server"
                                AutoGenerateColumns="False"
                                DataKeyNames="PRODUCT_ID"
                                CssClass="table table-bordered table-hover align-middle manage-products-table"
                                OnRowEditing="gvProducts_RowEditing"
                                OnRowCancelingEdit="gvProducts_RowCancelingEdit"
                                OnRowUpdating="gvProducts_RowUpdating"
                                OnRowCommand="gvProducts_RowCommand"
                                EmptyDataText="No products found."
                                GridLines="None">

                                <Columns>

                                    <asp:BoundField DataField="PRODUCT_ID"
                                        HeaderText="ID"
                                        ReadOnly="True" />

                                    <asp:BoundField DataField="PRODUCT_NAME"
                                        HeaderText="Product Name"
                                        ControlStyle-CssClass="form-control form-control-sm" />

                                    <asp:BoundField DataField="CATEGORY_NAME"
                                        HeaderText="Category"
                                        ReadOnly="True" />

                                    <asp:BoundField DataField="DESCRIPTION"
                                        HeaderText="Description"
                                        ControlStyle-CssClass="form-control form-control-sm" />

                                    <asp:BoundField DataField="PRICE"
                                        HeaderText="Price (₹)"
                                        DataFormatString="{0:N2}"
                                        ControlStyle-CssClass="form-control form-control-sm" />

                                    <asp:BoundField DataField="STOCK_QUANTITY"
                                        HeaderText="Stock"
                                        ControlStyle-CssClass="form-control form-control-sm" />

                                    <asp:BoundField DataField="IMAGE_URL"
                                        HeaderText="Image URL"
                                        ControlStyle-CssClass="form-control form-control-sm" />

                                    <asp:TemplateField HeaderText="Status">
                                        <ItemTemplate>
                                            <%# Convert.ToString(Eval("IS_ACTIVE")) == "Y"
                                                ? "Active" : "Inactive" %>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:CommandField ShowEditButton="True"
                                        EditText="Edit"
                                        UpdateText="Save"
                                        CancelText="Cancel"
                                        ControlStyle-CssClass="btn btn-sm btn-outline-primary" />

                                    <asp:TemplateField HeaderText="Action">
                                        <ItemTemplate>

                                            <asp:LinkButton ID="btnToggleStatus"
                                                runat="server"
                                                CommandName="ToggleStatus"
                                                CommandArgument='<%# Eval("PRODUCT_ID") %>'
                                                CssClass="btn btn-sm btn-outline-warning"
                                                Text='<%# Convert.ToString(Eval("IS_ACTIVE")) == "Y"
                                                    ? "Deactivate" : "Activate" %>'
                                                OnClientClick="return confirm('Change product status?');">
                                            </asp:LinkButton>

                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Delete">
                                        <ItemTemplate>

                                            <asp:LinkButton ID="btnDeleteProduct"
                                                runat="server"
                                                CommandName="DeleteProduct"
                                                CommandArgument='<%# Eval("PRODUCT_ID") %>'
                                                CssClass="btn btn-sm btn-outline-danger"
                                                Text="Delete"
                                                OnClientClick="return confirm('Are you sure you want to delete this product permanently?');">
                                            </asp:LinkButton>

                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>

                                <HeaderStyle CssClass="table-dark" />
                                <EmptyDataRowStyle CssClass="text-center text-muted p-4" />

                            </asp:GridView>

                        </div>

                    </div>
                </div>

            </ContentTemplate>

        </asp:UpdatePanel>

    </div>

    <!-- Toast JavaScript -->

    <script>
        var manageProductToastTimer = null;

        function showManageProductToast(title, type) {

            var toast = document.getElementById('ecToast');
            var toastTitle = document.getElementById('ecToastTitle');
            var toastIcon = document.getElementById('ecToastIcon');

            if (!toast) return;

            if (manageProductToastTimer) {
                clearTimeout(manageProductToastTimer);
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

            manageProductToastTimer = setTimeout(function () {
                toast.classList.remove('ec-toast-show');
                manageProductToastTimer = null;
            }, 2000);
        }
    </script>

</asp:Content>
