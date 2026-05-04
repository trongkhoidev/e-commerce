<%@ Page Title="Quản Trị" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Admin.aspx.cs" Inherits="TrongKhoi.Admin" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .admin-stat-card {
            background: linear-gradient(45deg, #1d2b64, #f8cdda);
            color: white;
            border-radius: 10px;
            padding: 20px;
            text-align: center;
            box-shadow: 0 4px 10px rgba(0,0,0,0.1);
        }
        .admin-stat-card h3 { font-size: 2rem; font-weight: bold; }
        .grid-view-custom { margin-top: 20px; }
        .grid-view-custom th { background-color: #f8f9fa; text-align: center; }
        .grid-view-custom td { vertical-align: middle; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row mb-4">
        <div class="col-md-6">
            <div class="admin-stat-card" style="background: linear-gradient(45deg, #00b09b, #96c93d);">
                <h5>Tổng Số Lượt Truy Cập</h5>
                <h3><asp:Label ID="lblVisitorCount" runat="server">0</asp:Label></h3>
            </div>
        </div>
        <div class="col-md-6">
            <div class="admin-stat-card" style="background: linear-gradient(45deg, #f12711, #f5af19);">
                <h5>Tổng Số Lượng Sản Phẩm</h5>
                <h3><asp:Label ID="lblProductCount" runat="server">0</asp:Label></h3>
            </div>
        </div>
    </div>

    <div class="card shadow-sm border-0 mb-4">
        <div class="card-header bg-white py-3 d-flex justify-content-between align-items-center">
            <h5 class="mb-0 fw-bold">Thêm Sản Phẩm Mới</h5>
        </div>
        <div class="card-body">
            <asp:Label ID="lblMessage" runat="server" CssClass="d-block mb-3 fw-bold" Visible="false"></asp:Label>
            <div class="row g-3">
                <div class="col-md-3">
                    <label class="form-label">Tên sản phẩm</label>
                    <asp:TextBox ID="txtProductName" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
                <div class="col-md-2">
                    <label class="form-label">Giá (VND)</label>
                    <asp:TextBox ID="txtPrice" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                </div>
                <div class="col-md-3">
                    <label class="form-label">Danh mục</label>
                    <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select">
                        <asp:ListItem Value="1">Điện thoại</asp:ListItem>
                        <asp:ListItem Value="2">Máy tính</asp:ListItem>
                        <asp:ListItem Value="3">Phụ kiện</asp:ListItem>
                        <asp:ListItem Value="4">Gia dụng</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-md-2">
                    <label class="form-label">Tên file ảnh</label>
                    <asp:TextBox ID="txtImageURL" runat="server" CssClass="form-control" placeholder="vidu.jpg"></asp:TextBox>
                </div>
                <div class="col-md-12">
                    <label class="form-label">Mô tả</label>
                    <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2"></asp:TextBox>
                </div>
                <div class="col-12 text-end">
                    <asp:Button ID="btnAddProduct" runat="server" Text="Thêm Sản Phẩm" CssClass="btn btn-primary" OnClick="btnAddProduct_Click" />
                </div>
            </div>
        </div>
    </div>

    <div class="card shadow-sm border-0">
        <div class="card-header bg-white py-3">
            <h5 class="mb-0 fw-bold">Quản Lý Sản Phẩm</h5>
        </div>
        <div class="card-body p-0 table-responsive">
            <asp:GridView ID="gvProducts" runat="server" AutoGenerateColumns="False" CssClass="table table-hover grid-view-custom mb-0" 
                DataKeyNames="ProductID" OnRowEditing="gvProducts_RowEditing" OnRowCancelingEdit="gvProducts_RowCancelingEdit" 
                OnRowUpdating="gvProducts_RowUpdating" OnRowDeleting="gvProducts_RowDeleting">
                <Columns>
                    <asp:BoundField DataField="ProductID" HeaderText="ID" ReadOnly="True" ItemStyle-Width="50px" ItemStyle-CssClass="text-center" />
                    <asp:TemplateField HeaderText="Tên sản phẩm">
                        <ItemTemplate><%# Eval("ProductName") %></ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtEditName" runat="server" CssClass="form-control" Text='<%# Bind("ProductName") %>'></asp:TextBox>
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Giá">
                        <ItemTemplate><%# Convert.ToDecimal(Eval("Price")).ToString("N0") %></ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtEditPrice" runat="server" CssClass="form-control" Text='<%# Bind("Price") %>' TextMode="Number"></asp:TextBox>
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Danh mục">
                        <ItemTemplate><%# Eval("CategoryID") %></ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtEditCategory" runat="server" CssClass="form-control" Text='<%# Bind("CategoryID") %>' TextMode="Number"></asp:TextBox>
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Ảnh">
                        <ItemTemplate><%# Eval("ImageURL") %></ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtEditImage" runat="server" CssClass="form-control" Text='<%# Bind("ImageURL") %>'></asp:TextBox>
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" ItemStyle-Width="150px" ItemStyle-CssClass="text-center" />
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
