<%@ Page Title="Home" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="TrongKhoi.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .product-card { transition: transform 0.2s, box-shadow 0.2s; height: 100%; }
        .product-card:hover { transform: translateY(-5px); box-shadow: 0 4px 15px rgba(0,0,0,0.1); border-color: #ee4d2d; }
        .product-img { height: 200px; object-fit: cover; }
        .price-text { color: #ee4d2d; font-weight: bold; font-size: 1.1rem; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="mb-4 rounded overflow-hidden shadow-sm">
        <div class="bg-primary text-white p-4 text-center" style="background: linear-gradient(45deg, #ee4d2d, #ff7337);">
            <h2 class="fw-bold">Mini Shopee Super Sale</h2>
            <p>Quality products - Best prices</p>
        </div>
    </div>
    <h4 class="mb-3 border-bottom pb-2" id="lblTitle" runat="server">Tất cả sản phẩm</h4>
    <div class="row row-cols-2 row-cols-md-3 row-cols-lg-4 g-3">
        <asp:Repeater ID="rptProducts" runat="server">
            <ItemTemplate>
                <div class="col">
                    <div class="card product-card">
                        <a href='ProductDetails.aspx?id=<%# Eval("ProductID") %>' class="text-decoration-none text-dark">
                            <img src='<%# Eval("ImageURL", "img/{0}") %>' class="card-img-top product-img" alt='<%# Eval("ProductName") %>' onerror="this.src='https://via.placeholder.com/200x200?text=No+Image';" />
                            <div class="card-body p-3">
                                <h6 class="card-title text-truncate mb-2" title='<%# Eval("ProductName") %>'><%# Eval("ProductName") %></h6>
                                <div class="d-flex justify-content-between align-items-center mt-3">
                                    <span class="price-text"><%# Convert.ToDecimal(Eval("Price")).ToString("N0") %> VND</span>
                                </div>
                            </div>
                        </a>
                        <div class="card-footer bg-white border-top-0 p-3 pt-0">
                            <a href='ProductDetails.aspx?id=<%# Eval("ProductID") %>' class="btn btn-shopee btn-sm w-100">Details</a>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
    <asp:Label ID="lblMessage" runat="server" CssClass="text-center text-muted d-block my-5 fs-5" Visible="false"></asp:Label>

    <!-- Phân trang -->
    <nav aria-label="Page navigation" class="mt-5 mb-4">
        <ul class="pagination justify-content-center">
            <asp:Literal ID="litPager" runat="server"></asp:Literal>
        </ul>
    </nav>
</asp:Content>
