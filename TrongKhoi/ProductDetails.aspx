<%@ Page Title="Chi tiết sản phẩm" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ProductDetails.aspx.cs" Inherits="TrongKhoi.ProductDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .product-img-detail {
            max-height: 400px;
            object-fit: cover;
            width: 100%;
        }
        .price-text-detail {
            color: #ee4d2d;
            font-size: 2rem;
            font-weight: bold;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    
    <div class="row bg-white p-4 shadow-sm rounded mb-4" id="divProductDetail" runat="server" visible="false">
        <!-- Hình ảnh -->
        <div class="col-md-5 mb-4 mb-md-0">
            <asp:Image ID="imgProduct" runat="server" CssClass="img-fluid product-img-detail rounded border" />
        </div>
        
        <!-- Thông tin chi tiết -->
        <div class="col-md-7">
            <h2 class="fw-bold mb-3">
                <asp:Label ID="lblProductName" runat="server"></asp:Label>
            </h2>
            
            <div class="bg-light p-3 mb-4 rounded">
                <asp:Label ID="lblPrice" runat="server" CssClass="price-text-detail"></asp:Label>
            </div>
            
            <div class="mb-4">
                <h5 class="fw-bold border-bottom pb-2">Mô tả sản phẩm</h5>
                <p class="text-muted" style="line-height: 1.8;">
                    <asp:Label ID="lblDescription" runat="server"></asp:Label>
                </p>
            </div>
            
            <!-- Nút mua hàng -->
            <div class="d-flex gap-3 mt-auto">
                <asp:Button ID="btnAddToCart" runat="server" Text="Thêm vào giỏ hàng" CssClass="btn btn-outline-danger btn-lg flex-grow-1" OnClick="btnAddToCart_Click" />
                <asp:Button ID="btnBuyNow" runat="server" Text="Mua ngay" CssClass="btn btn-shopee btn-lg flex-grow-1" OnClick="btnBuyNow_Click" />
            </div>
        </div>
    </div>
    
    <!-- Thông báo lỗi nếu không tìm thấy -->
    <div id="divError" runat="server" visible="false" class="alert alert-warning text-center mt-5">
        <h4 class="alert-heading">Rất tiếc!</h4>
        <p>Không tìm thấy sản phẩm này hoặc sản phẩm đã bị xóa.</p>
        <hr>
        <a href="Default.aspx" class="btn btn-primary">Quay về trang chủ</a>
    </div>

</asp:Content>
