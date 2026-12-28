<%@ Page Title="Products" Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Products.aspx.cs"
    Inherits="ECart.Products" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <style>
        .products-container {
            max-width: 1200px;
            margin: 35px auto;
            padding: 0 20px;
        }

        .products-heading {
            margin-bottom: 25px;
        }

        .products-heading h1 {
            color: #1E3A5F;
            font-size: 32px;
            font-weight: 700;
        }

        .products-heading p {
            color: #718096;
            margin-top: 8px;
        }

        .products-count {
            display: block;
            color: #718096;
            margin-bottom: 20px;
        }

        .product-search {
            display: flex;
            gap: 10px;
            margin: 20px 0;
            flex-wrap: wrap;
        }

        .product-search-input {
            flex: 1;
            min-width: 200px;
            padding: 12px;
            border: 1px solid #ddd;
            border-radius: 7px;
        }

        .product-search-btn {
            padding: 10px 20px;
            background: #1E3A5F;
            color: white;
            border: none;
            border-radius: 7px;
            cursor: pointer;
            font-weight: 600;
        }

        .product-search-btn:hover {
            background: #142B49;
        }

        .category-filters {
            display: flex;
            flex-wrap: wrap;
            gap: 12px;
            margin: 20px 0 28px;
        }

        .category-filter-btn {
            padding: 10px 20px;
            border: 1px solid #1E3A5F;
            border-radius: 25px;
            background: white;
            color: #1E3A5F;
            font-weight: 600;
            cursor: pointer;
            transition: 0.2s;
        }

        .category-filter-btn:hover {
            background: #1E3A5F;
            color: white;
        }

        .products-grid {
            display: grid;
            grid-template-columns: repeat(4, 1fr);
            gap: 24px;
        }

        .product-card {
            background: white;
            border-radius: 12px;
            overflow: hidden;
            border: 1px solid #e5eaf0;
            transition: transform 0.2s, box-shadow 0.2s;
        }

        .product-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 8px 22px rgba(0,0,0,0.09);
        }

        .product-image {
            width: 100%;
            height: 210px;
            object-fit: cover;
            background: #f5f7fa;
        }

        .product-info {
            padding: 18px;
        }

        .product-category {
            color: #16834A;
            font-size: 12px;
            font-weight: 700;
            text-transform: uppercase;
        }

        .product-name {
            font-size: 18px;
            font-weight: 700;
            margin: 9px 0;
        }

        .product-name a {
            color: #263445;
            text-decoration: none;
        }

        .product-name a:hover {
            color: #16834A;
            text-decoration: underline;
        }

        .product-description {
            color: #718096;
            font-size: 13px;
            min-height: 38px;
        }

        .product-price {
            color: #1E3A5F;
            font-size: 21px;
            font-weight: 700;
            margin: 15px 0 8px;
        }

        .product-stock {
            font-size: 12px;
            color: #16834A;
            margin-bottom: 13px;
        }

        .product-stock.out-of-stock {
            color: #dc3545;
        }

        .product-add-button {
            width: 100%;
            padding: 11px;
            background: #1E3A5F;
            color: white;
            border: none;
            border-radius: 7px;
            cursor: pointer;
            font-weight: 600;
        }

        .product-add-button:hover {
            background: #142B49;
        }

        .product-add-button:disabled {
            background: #999;
            cursor: not-allowed;
        }

        /* Wishlist Button */
        .product-info .ec-btn.ec-btn-outline {
            width: 100%;
            min-height: 42px;
            margin-top: 9px;
            display: flex;
            align-items: center;
            justify-content: center;
            gap: 6px;
            font-size: 14px;
            font-weight: 600;
            text-decoration: none;
            box-sizing: border-box;
        }

        .product-info .ec-btn.ec-btn-outline:hover {
            text-decoration: none;
        }

        .product-wishlist-button:hover {
            background: #dc3545;
            color: white;
        }

        /* Products Toast Notification */
        .products-toast {
            position: fixed;
            top: 20px;
            right: 20px;
            z-index: 99999;
            width: calc(100% - 40px);
            max-width: 360px;
            display: none;
            align-items: center;
            gap: 12px;
            padding: 16px;
            background: #ffffff;
            color: #263445;
            border-left: 5px solid #16834A;
            border-radius: 9px;
            box-shadow: 0 6px 25px rgba(0,0,0,0.18);
            opacity: 0;
            transform: translateY(-12px);
            transition: opacity 0.2s ease, transform 0.2s ease;
        }

        .products-toast.show {
            opacity: 1;
            transform: translateY(0);
        }

        .products-toast.error {
            border-left-color: #dc3545;
        }

        .products-toast-icon {
            width: 30px;
            height: 30px;
            flex-shrink: 0;
            display: flex;
            align-items: center;
            justify-content: center;
            background: #e7f6ed;
            color: #16834A;
            border-radius: 50%;
            font-size: 17px;
            font-weight: 700;
        }

        .products-toast.error .products-toast-icon {
            background: #fdeaea;
            color: #dc3545;
        }

        .products-toast-content {
            flex: 1;
            min-width: 0;
        }

        .products-toast-title {
            display: block;
            margin-bottom: 3px;
            font-size: 14px;
            font-weight: 700;
        }

        .products-toast-message {
            display: block;
            color: #596579;
            font-size: 13px;
            line-height: 1.4;
        }

        .products-toast-close {
            border: none;
            background: transparent;
            color: #718096;
            font-size: 22px;
            cursor: pointer;
            padding: 0 3px;
            line-height: 1;
        }

        @media (max-width: 992px) {
            .products-grid {
                grid-template-columns: repeat(3, 1fr);
            }
        }

        @media (max-width: 700px) {
            .products-grid {
                grid-template-columns: repeat(2, 1fr);
            }
        }

        @media (max-width: 450px) {
            .products-grid {
                grid-template-columns: 1fr;
            }

            .products-toast {
                top: 12px;
                right: 12px;
                width: calc(100% - 24px);
            }
        }
    </style>

    <div class="products-container">

        <div class="products-heading">
            <h1>Explore Our Products</h1>
            <p>Discover quality products at great prices.</p>
        </div>

        <asp:UpdatePanel ID="upProducts"
            runat="server"
            UpdateMode="Conditional"
            ChildrenAsTriggers="true">

            <ContentTemplate>

                <!-- Toast Notification -->
                <div id="productsToast"
                    class="products-toast"
                    role="status"
                    aria-live="polite">

                    <span id="productsToastIcon"
                        class="products-toast-icon">&#10003;</span>

                    <div class="products-toast-content">

                        <strong id="productsToastTitle"
                            class="products-toast-title">
                            Success
                        </strong>

                        <asp:Label ID="lblMessage"
                            runat="server"
                            CssClass="products-toast-message"
                            EnableViewState="false" />

                    </div>

                    <button type="button"
                        class="products-toast-close"
                        onclick="hideProductsToast()"
                        aria-label="Close">
                        &times;
                    </button>

                </div>

                <asp:Label ID="lblProductCount"
                    runat="server"
                    CssClass="products-count" />

                <!-- Product Search -->
                <div class="product-search">

                    <asp:TextBox ID="txtSearch"
                        runat="server"
                        placeholder="Search products..."
                        CssClass="product-search-input">
                    </asp:TextBox>

                    <asp:Button ID="btnSearch"
                        runat="server"
                        Text="Search"
                        CssClass="product-search-btn"
                        CausesValidation="false"
                        OnClick="btnSearch_Click" />

                    <asp:Button ID="btnClearSearch"
                        runat="server"
                        Text="Clear"
                        CssClass="product-search-btn"
                        CausesValidation="false"
                        OnClick="btnClearSearch_Click" />

                </div>

                <!-- Category Filters -->
                <div class="category-filters">

                    <asp:Button ID="btnAll"
                        runat="server"
                        Text="All Products"
                        CssClass="category-filter-btn"
                        CausesValidation="false"
                        OnClick="btnAll_Click" />

                    <asp:Repeater ID="rptCategories"
                        runat="server"
                        OnItemCommand="rptCategories_ItemCommand">

                        <ItemTemplate>

                            <asp:Button ID="btnCategory"
                                runat="server"
                                Text='<%# Eval("CATEGORY_NAME") %>'
                                CssClass="category-filter-btn"
                                CausesValidation="false"
                                CommandName="FilterCategory"
                                CommandArgument='<%# Eval("CATEGORY_ID") %>' />

                        </ItemTemplate>

                    </asp:Repeater>

                </div>

                <!-- Product Cards -->
                <div class="products-grid">

                    <asp:Repeater ID="rptProducts"
                        runat="server"
                        OnItemCommand="rptProducts_ItemCommand">

                        <ItemTemplate>

                            <div class="product-card">

                                <asp:Image ID="imgProduct"
                                    runat="server"
                                    CssClass="product-image"
                                    ImageUrl='<%# Eval("IMAGE_URL") %>'
                                    AlternateText='<%# Eval("PRODUCT_NAME") %>' />

                                <div class="product-info">

                                    <div class="product-category">
                                        <%# Eval("CATEGORY_NAME") %>
                                    </div>

                                    <div class="product-name">
                                        <a href='<%# "ProductDetails.aspx?id=" + Eval("PRODUCT_ID") %>'>
                                            <%# Eval("PRODUCT_NAME") %>
                                        </a>
                                    </div>

                                    <div class="product-description">
                                        <%# Eval("DESCRIPTION") %>
                                    </div>

                                    <div class="product-price">
                                        &#8377;<%# Eval("PRICE", "{0:N2}") %>
                                    </div>

                                    <div class='<%# Convert.ToInt32(Eval("STOCK_QUANTITY")) > 0 ? "product-stock" : "product-stock out-of-stock" %>'>
                                        <%# Convert.ToInt32(Eval("STOCK_QUANTITY")) > 0
                                            ? "In Stock: " + Eval("STOCK_QUANTITY")
                                            : "Out of Stock" %>
                                    </div>

                                    <!-- Add to Cart -->
                                    <asp:Button ID="btnAddToCart"
                                        runat="server"
                                        Text="Add to Cart"
                                        CssClass="product-add-button"
                                        CommandName="AddToCart"
                                        CommandArgument='<%# Eval("PRODUCT_ID") %>'
                                        Enabled='<%# Convert.ToInt32(Eval("STOCK_QUANTITY")) > 0 %>'
                                        CausesValidation="false" />

                                    <!-- Add to Wishlist -->
                                    <asp:LinkButton ID="btnAddToWishlist"
                                        runat="server"
                                        Text="&#9825; Add to Wishlist"
                                        CssClass="ec-btn ec-btn-outline ec-btn-pill mt-2"
                                        CommandName="AddToWishlist"
                                        CommandArgument='<%# Eval("PRODUCT_ID") %>'
                                        CausesValidation="false" />

                                </div>

                            </div>

                        </ItemTemplate>

                    </asp:Repeater>

                </div>

            </ContentTemplate>

        </asp:UpdatePanel>

    </div>

    <script type="text/javascript">

        var productsToastTimer = null;
        var productsToastHideTimer = null;

        function showProductsToast(title, isSuccess) {

            var toast = document.getElementById('productsToast');
            var toastTitle = document.getElementById('productsToastTitle');
            var toastIcon = document.getElementById('productsToastIcon');

            if (!toast) {
                return;
            }

            if (productsToastTimer) {
                clearTimeout(productsToastTimer);
            }

            if (productsToastHideTimer) {
                clearTimeout(productsToastHideTimer);
            }

            toastTitle.textContent = title;

            if (isSuccess) {
                toast.classList.remove('error');
                toastIcon.innerHTML = '&#10003;';
            }
            else {
                toast.classList.add('error');
                toastIcon.innerHTML = '&#10005;';
            }

            toast.style.display = 'flex';

            requestAnimationFrame(function () {
                toast.classList.add('show');
            });

            productsToastTimer = setTimeout(function () {
                hideProductsToast();
            }, 2000);
        }

        function hideProductsToast() {

            var toast = document.getElementById('productsToast');

            if (!toast) {
                return;
            }

            if (productsToastTimer) {
                clearTimeout(productsToastTimer);
                productsToastTimer = null;
            }

            toast.classList.remove('show');

            productsToastHideTimer = setTimeout(function () {
                toast.style.display = 'none';
            }, 200);
        }

    </script>

</asp:Content>
