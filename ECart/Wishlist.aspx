
<%@ Page Title="My Wishlist" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="Wishlist.aspx.cs"
    Inherits="ECart.Wishlist" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container my-5">

        <h2 class="mb-4">❤️ My Wishlist</h2>

        <asp:Label ID="lblMessage" runat="server"
            CssClass="alert d-block" Visible="false">
        </asp:Label>

        <asp:GridView ID="gvWishlist" runat="server"
            AutoGenerateColumns="False"
            CssClass="table table-bordered table-hover align-middle"
            GridLines="None"
            EmptyDataText="Your wishlist is empty."
            OnRowCommand="gvWishlist_RowCommand">

            <Columns>

                <asp:TemplateField HeaderText="Product">
                    <ItemTemplate>
                        <asp:Image ID="imgProduct" runat="server"
                            ImageUrl='<%# Eval("IMAGE_URL") %>'
                            Width="75px" Height="75px"
                            Style="object-fit:contain;" />
                        <br />
                        <strong>
                            <%# Eval("PRODUCT_NAME") %>
                        </strong>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:BoundField DataField="PRICE"
                    HeaderText="Price"
                    DataFormatString="₹{0:N2}" />

                <asp:BoundField DataField="STOCK_QUANTITY"
                    HeaderText="Available Stock" />

                <asp:TemplateField HeaderText="Actions">
                    <ItemTemplate>

                        <asp:Button ID="btnMoveToCart" runat="server"
                            Text="Move to Cart"
                            CssClass="btn btn-success btn-sm mb-2"
                            CommandName="MoveToCart"
                            CommandArgument='<%# Eval("PRODUCT_ID") %>' />

                        <br />

                        <asp:Button ID="btnRemove" runat="server"
                            Text="Remove"
                            CssClass="btn btn-danger btn-sm"
                            CommandName="RemoveItem"
                            CommandArgument='<%# Eval("PRODUCT_ID") %>' />

                    </ItemTemplate>
                </asp:TemplateField>

            </Columns>

        </asp:GridView>

        <a href="Products.aspx" class="btn btn-outline-primary mt-3">
            Continue Shopping
        </a>

    </div>

</asp:Content>
