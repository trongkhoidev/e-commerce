<%@ Page Title="Giỏ hàng" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Cart.aspx.cs" Inherits="TrongKhoi.Cart" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .cart-img { width: 80px; height: 80px; object-fit: cover; border-radius: 5px; }
        .table-middle td { vertical-align: middle; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card shadow-sm border-0">
        <div class="card-body p-4">
            <h3 class="mb-4">Giỏ hàng của bạn</h3>
            
            <asp:Label ID="lblEmpty" runat="server" CssClass="alert alert-info d-block" Visible="false">Giỏ hàng của bạn đang trống.</asp:Label>
            
            <asp:GridView ID="gvCart" runat="server" AutoGenerateColumns="False" CssClass="table table-hover table-middle" GridLines="None" OnRowCommand="gvCart_RowCommand">
                <Columns>
                    <asp:TemplateField HeaderText="Sản phẩm">
                        <ItemTemplate>
                            <div class="d-flex align-items-center">
                                <img src='<%# Eval("ImageURL", "img/{0}") %>' class="cart-img me-3" alt='<%# Eval("ProductName") %>' onerror="this.src='https://via.placeholder.com/80?text=No+Image';" />
                                <div>
                                    <h6 class="mb-0 fw-bold"><%# Eval("ProductName") %></h6>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField HeaderText="Đơn giá">
                        <ItemTemplate>
                            <span class="text-danger fw-bold"><%# Convert.ToDecimal(Eval("Price")).ToString("N0") %> đ</span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField HeaderText="Số lượng">
                        <ItemTemplate>
                            <%# Eval("Quantity") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField HeaderText="Thành tiền">
                        <ItemTemplate>
                            <span class="text-danger fw-bold"><%# Convert.ToDecimal(Eval("TotalPrice")).ToString("N0") %> đ</span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField HeaderText="Xóa">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnRemove" runat="server" CommandName="Remove" CommandArgument='<%# Eval("ProductID") %>' CssClass="text-danger">
                                <i class="bi bi-trash fs-5"></i>
                            </asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>
                    <p class="text-center text-muted my-3">Không có sản phẩm nào trong giỏ hàng.</p>
                </EmptyDataTemplate>
            </asp:GridView>

            <div id="divCartSummary" runat="server" class="mt-4 pt-3 border-top d-flex justify-content-between align-items-center">
                <h4 class="mb-0">Tổng tiền: <asp:Label ID="lblTotal" runat="server" CssClass="text-danger fw-bold"></asp:Label></h4>
                <asp:Button ID="btnCheckout" runat="server" Text="Thanh Toán" CssClass="btn btn-shopee btn-lg px-5" OnClick="btnCheckout_Click" />
            </div>
        </div>
    </div>
</asp:Content>
