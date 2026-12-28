
<%@ Page Title="Add Product" Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="AddProduct.aspx.cs"
    Inherits="ECart.AddProduct" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container py-5">

        <div class="d-flex justify-content-between align-items-center mb-4">
            <div>
                <h2 class="fw-bold">Add New Product</h2>
                <p class="text-muted">Add a product to an existing category.</p>
            </div>

            <a href="AdminDashboard.aspx" class="btn btn-outline-secondary">
                Back to Dashboard
            </a>
        </div>

        <asp:Label ID="lblMessage" runat="server"
            CssClass="d-block mb-3 fw-semibold">
        </asp:Label>

        <div class="card border-0 shadow-sm">
            <div class="card-body p-4">

                <div class="row">

                    <div class="col-md-6 mb-3">
                        <label class="form-label">Product Name *</label>
                        <asp:TextBox ID="txtProductName" runat="server"
                            CssClass="form-control"
                            MaxLength="150"
                            placeholder="Enter product name">
                        </asp:TextBox>
                    </div>

                    <div class="col-md-6 mb-3">
                        <label class="form-label">Category *</label>
                        <asp:DropDownList ID="ddlCategory" runat="server"
                            CssClass="form-select">
                        </asp:DropDownList>
                    </div>

                    <div class="col-12 mb-3">
                        <label class="form-label">Description</label>
                        <asp:TextBox ID="txtDescription" runat="server"
                            CssClass="form-control"
                            TextMode="MultiLine"
                            Rows="4"
                            MaxLength="1000"
                            placeholder="Enter product description">
                        </asp:TextBox>
                    </div>

                    <div class="col-md-6 mb-3">
                        <label class="form-label">Price (₹) *</label>
                        <asp:TextBox ID="txtPrice" runat="server"
                            CssClass="form-control"
                            TextMode="Number"
                            placeholder="Enter price">
                        </asp:TextBox>
                    </div>

                    <div class="col-md-6 mb-3">
                        <label class="form-label">Stock Quantity *</label>
                        <asp:TextBox ID="txtStock" runat="server"
                            CssClass="form-control"
                            TextMode="Number"
                            placeholder="Enter stock quantity">
                        </asp:TextBox>
                    </div>

                    <div class="col-12 mb-4">
                        <label class="form-label">Product Image URL</label>
                        <asp:TextBox ID="txtImageUrl" runat="server"
                            CssClass="form-control"
                            MaxLength="500"
                            placeholder="https://example.com/product.jpg">
                        </asp:TextBox>
                    </div>

                </div>

                <div class="d-flex gap-2">
                    <asp:Button ID="btnAddProduct" runat="server"
                        Text="Add Product"
                        CssClass="btn btn-primary px-4"
                        OnClick="btnAddProduct_Click" />

                    <a href="ManageProducts.aspx"
                        class="btn btn-outline-secondary">
                        Manage Products
                    </a>
                </div>

            </div>
        </div>

    </div>

</asp:Content>
