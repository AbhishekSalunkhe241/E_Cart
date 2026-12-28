
<%@ Page Title="Manage Categories" Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="ManageCategories.aspx.cs"
    Inherits="ECart.ManageCategories" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <style>

        /* Category Toast Notification */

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
                <h2 class="fw-bold">Manage Categories</h2>
                <p class="text-muted">
                    Create and manage your store categories.
                </p>
            </div>

            <a href="AdminDashboard.aspx"
               class="btn btn-outline-secondary">
                Back to Dashboard
            </a>

        </div>

        <!-- Update Panel -->

        <asp:UpdatePanel ID="upManageCategories"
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

                <!-- Add Category -->

                <div class="card shadow-sm border-0 mb-4">

                    <div class="card-body p-4">

                        <h4 class="fw-bold mb-3">
                            Add New Category
                        </h4>

                        <div class="row">

                            <div class="col-md-5 mb-3">

                                <label class="form-label">
                                    Category Name
                                </label>

                                <asp:TextBox ID="txtCategoryName" runat="server"
                                    CssClass="form-control"
                                    MaxLength="100"
                                    placeholder="Enter category name">
                                </asp:TextBox>

                            </div>

                            <div class="col-md-5 mb-3">

                                <label class="form-label">
                                    Description
                                </label>

                                <asp:TextBox ID="txtDescription" runat="server"
                                    CssClass="form-control"
                                    MaxLength="500"
                                    TextMode="MultiLine"
                                    Rows="2"
                                    placeholder="Enter category description">
                                </asp:TextBox>

                            </div>

                            <div class="col-md-2 mb-3 d-flex align-items-end">

                                <asp:Button ID="btnAddCategory" runat="server"
                                    Text="Add Category"
                                    CssClass="btn btn-primary w-100"
                                    OnClick="btnAddCategory_Click"
                                    CausesValidation="false" />

                            </div>

                        </div>

                    </div>

                </div>

                <!-- Category List -->

                <div class="card shadow-sm border-0">

                    <div class="card-body p-4">

                        <h4 class="fw-bold mb-3">
                            Existing Categories
                        </h4>

                        <div class="table-responsive">

                            <asp:GridView ID="gvCategories" runat="server"
                                AutoGenerateColumns="False"
                                DataKeyNames="CATEGORY_ID"
                                CssClass="table table-bordered table-hover align-middle"
                                GridLines="None"
                                EmptyDataText="No categories found."
                                OnRowEditing="gvCategories_RowEditing"
                                OnRowCancelingEdit="gvCategories_RowCancelingEdit"
                                OnRowUpdating="gvCategories_RowUpdating"
                                OnRowDeleting="gvCategories_RowDeleting">

                                <Columns>

                                    <asp:BoundField DataField="CATEGORY_ID"
                                        HeaderText="Category ID"
                                        ReadOnly="True" />

                                    <asp:BoundField DataField="CATEGORY_NAME"
                                        HeaderText="Category Name" />

                                    <asp:BoundField DataField="DESCRIPTION"
                                        HeaderText="Description" />

                                    <asp:CommandField
                                        ShowEditButton="True"
                                        ShowDeleteButton="True"
                                        EditText="Edit"
                                        UpdateText="Save"
                                        CancelText="Cancel"
                                        DeleteText="Delete" />

                                </Columns>

                                <HeaderStyle CssClass="table-dark" />
                                <EmptyDataRowStyle CssClass="text-center text-muted" />

                            </asp:GridView>

                        </div>

                    </div>

                </div>

            </ContentTemplate>

        </asp:UpdatePanel>

    </div>

    <!-- Toast JavaScript -->

    <script>
        var manageCategoryToastTimer = null;

        function showManageCategoryToast(title, type) {

            var toast = document.getElementById('ecToast');
            var toastTitle = document.getElementById('ecToastTitle');
            var toastIcon = document.getElementById('ecToastIcon');

            if (!toast) return;

            if (manageCategoryToastTimer) {
                clearTimeout(manageCategoryToastTimer);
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

            manageCategoryToastTimer = setTimeout(function () {
                toast.classList.remove('ec-toast-show');
                manageCategoryToastTimer = null;
            }, 2000);
        }
    </script>

</asp:Content>
