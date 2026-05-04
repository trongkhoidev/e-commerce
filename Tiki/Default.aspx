<%@ Page Title="Home" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Tiki.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .product-card { 
            transition: transform 0.3s ease, box-shadow 0.3s ease; 
            height: 100%; 
            border: 1px solid #eee;
            border-radius: 12px;
            overflow: hidden;
            background: #fff;
        }
        .product-card:hover { 
            transform: translateY(-8px); 
            box-shadow: 0 12px 24px rgba(0,0,0,0.12); 
            border-color: #1a94ff; 
        }
        .product-img { 
            height: 240px; 
            object-fit: cover; 
            background: #f8f9fa;
        }
        .price-text { 
            color: #ff424e; 
            font-weight: 800; 
            font-size: 1.2rem; 
        }
        .product-title {
            font-size: 0.95rem;
            font-weight: 600;
            color: #333;
            line-height: 1.4;
            display: -webkit-box;
            -webkit-line-clamp: 2;
            -webkit-box-orient: vertical;
            overflow: hidden;
            height: 2.8rem;
            margin-bottom: 8px;
        }
        .btn-tiki-outline {
            border: 1px solid #1a94ff;
            color: #1a94ff;
            font-weight: 600;
            transition: all 0.2s;
        }
        .btn-tiki-outline:hover {
            background: #1a94ff;
            color: #fff;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="mb-4 rounded-3 overflow-hidden shadow-sm">
        <div class="p-5 text-center" style="background: linear-gradient(135deg, #1a94ff 0%, #0066cc 100%); color: white;">
            <h1 class="fw-bold display-5 mb-2">Tiki Books</h1>
            <p class="lead opacity-75">Khám phá kho tàng tri thức với hàng ngàn đầu sách chọn lọc</p>
        </div>
    </div>

    <div class="d-flex justify-content-between align-items-center mb-4 border-bottom pb-3">
        <h3 class="fw-bold m-0" id="lblTitle" runat="server">Sách Mới & Bán Chạy</h3>
    </div>

    <div class="row row-cols-1 row-cols-sm-2 row-cols-md-3 row-cols-lg-4 g-4">
        <asp:Repeater ID="rptProducts" runat="server">
            <ItemTemplate>
                <div class="col">
                    <div class="card product-card border-0 shadow-sm">
                        <a href='ProductDetails.aspx?id=<%# Eval("ProductID") %>' class="text-decoration-none">
                            <img src='<%# Eval("ImageURL", "img/{0}") %>' class="card-img-top product-img" alt='<%# Eval("ProductName") %>' />
                            <div class="card-body p-3">
                                <h6 class="product-title text-dark"><%# Eval("ProductName") %></h6>
                                <div class="mb-2">
                                    <span class="badge bg-light text-primary border border-primary-subtle">Sách chính hãng</span>
                                </div>
                                <div class="product-price-row mt-3">
                                    <span class="price-text"><%# Convert.ToDecimal(Eval("Price")).ToString("N0") %> đ</span>
                                </div>
                            </div>
                        </a>
                        <div class="card-footer bg-white border-top-0 p-3 pt-0">
                            <a href='ProductDetails.aspx?id=<%# Eval("ProductID") %>' class="btn btn-tiki-outline btn-sm w-100 rounded-pill">Xem chi tiết</a>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>

    <asp:Label ID="lblMessage" runat="server" CssClass="text-center text-muted d-block my-5 fs-5" Visible="false"></asp:Label>

    <!-- Phân trang -->
    <nav aria-label="Page navigation" class="mt-5 mb-5">
        <ul class="pagination justify-content-center">
            <asp:Literal ID="litPager" runat="server"></asp:Literal>
        </ul>
    </nav>
</asp:Content>
