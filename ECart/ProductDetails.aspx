
<%@ Page Title="Product Details" Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="ProductDetails.aspx.cs"
    Inherits="ECart.ProductDetails" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <style>
        .details-container {
            max-width: 1100px;
            margin: 45px auto;
            padding: 20px;
        }

        .details-card {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 45px;
            background: white;
            padding: 30px;
            border-radius: 15px;
            box-shadow: 0 4px 20px rgba(0,0,0,0.07);
        }

        .details-image {
            width: 100%;
            height: 420px;
            object-fit: contain;
            background: #f5f7fa;
            border-radius: 12px;
        }

        .details-category {
            color: #16834A;
            font-size: 13px;
            font-weight: 700;
            text-transform: uppercase;
        }

        .details-name {
            color: #1E3A5F;
            font-size: 30px;
            font-weight: 700;
            margin: 15px 0;
        }

        .details-description {
            color: #718096;
            font-size: 15px;
            line-height: 1.8;
            margin: 20px 0;
        }

        .details-price {
            color: #1E3A5F;
            font-size: 29px;
            font-weight: 700;
            margin: 20px 0;
        }

        .details-stock {
            color: #16834A;
            font-weight: 600;
            display: block;
            margin-bottom: 20px;
        }

        .details-stock.out-of-stock {
            color: #dc3545;
        }

        .quantity-label {
            display: block;
            color: #1E3A5F;
            font-weight: 600;
            margin-bottom: 10px;
        }

        .quantity-input {
            width: 100px;
            padding: 10px;
            border: 1px solid #ddd;
            border-radius: 7px;
            font-size: 16px;
            margin-bottom: 20px;
        }

        .details-add-button {
            width: 100%;
            padding: 14px;
            background: #1E3A5F;
            color: white;
            border: none;
            border-radius: 8px;
            font-size: 16px;
            font-weight: 600;
            cursor: pointer;
        }

        .details-add-button:hover {
            background: #142B49;
        }

        .details-add-button:disabled {
            background: #999;
            cursor: not-allowed;
        }

        .details-back {
            display: inline-block;
            margin-bottom: 20px;
            color: #1E3A5F;
            text-decoration: none;
            font-weight: 600;
        }

        @media(max-width: 768px) {
            .details-card {
                grid-template-columns: 1fr;
            }

            .details-image {
                height: 300px;
            }
        }
    </style>

    <div class="details-container">

        <a href="Products.aspx" class="details-back">
            &#8592; Back to Products
        </a>

        <asp:Label ID="lblMessage"
            runat="server"
            EnableViewState="false" />

        <asp:Panel ID="pnlProduct"
            runat="server"
            Visible="false">

            <div class="details-card">

                <div>
                    <asp:Image ID="imgProduct"
                        runat="server"
                        CssClass="details-image" />
                </div>

                <div>

                    <asp:Label ID="lblCategory"
                        runat="server"
                        CssClass="details-category" />

                    <h1 class="details-name">
                        <asp:Label ID="lblProductName"
                            runat="server" />
                    </h1>

                    <div class="details-description">
                        <asp:Label ID="lblDescription"
                            runat="server" />
                    </div>

                    <div class="details-price">
                        &#8377;<asp:Label ID="lblPrice"
                            runat="server" />
                    </div>

                    <asp:Label ID="lblStock"
                        runat="server"
                        CssClass="details-stock" />

                    <asp:Panel ID="pnlQuantity"
                        runat="server">

                        <label class="quantity-label">
                            Select Quantity
                        </label>

                        <asp:TextBox ID="txtQuantity"
                            runat="server"
                            Text="1"
                            TextMode="Number"
                            CssClass="quantity-input"
                            min="1" />

                    </asp:Panel>

                    <asp:Button ID="btnAddToCart"
                        runat="server"
                        Text="Add to Cart"
                        CssClass="details-add-button"
                        OnClick="btnAddToCart_Click" />

                </div>

            </div>

        </asp:Panel>

    </div>

</asp:Content>
