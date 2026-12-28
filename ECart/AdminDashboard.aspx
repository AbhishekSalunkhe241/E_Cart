
<%@ Page Title="Admin Dashboard" Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="AdminDashboard.aspx.cs"
    Inherits="ECart.AdminDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container py-5">

        <h2>Admin Dashboard</h2>
        <p>Welcome to the E-Cart administration panel.</p>

        <div class="row mt-4">

            <div class="col-md-6 mb-3">
                <div class="card p-4 shadow-sm">
                    <h4>Add Product</h4>
                    <p>Add new products to your store.</p>
                    <a href="AddProduct.aspx" class="btn btn-primary">
                        Add Product
                    </a>
                </div>
            </div>

            <div class="col-md-6 mb-3">
                <div class="card p-4 shadow-sm">
                    <h4>Manage Products</h4>
                    <p>View, edit and manage existing products.</p>
                    <a href="ManageProducts.aspx" class="btn btn-primary">
                        Manage Products
                    </a>
                </div>
            </div>

        </div>
    </div>

    <div class="col-md-6 mb-3">
    <div class="card p-4 shadow-sm">
        <h4>Manage Categories</h4>
        <p>Create, edit and manage product categories.</p>
        <a href="ManageCategories.aspx" class="btn btn-primary">
            Manage Categories
        </a>
    </div>
</div>

</asp:Content>
