<%@ Page Title="Đăng nhập" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="TrongKhoi.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .login-container {
            max-width: 400px;
            margin: 50px auto;
            padding: 30px;
            background-color: #fff;
            border-radius: 8px;
            box-shadow: 0 4px 15px rgba(0,0,0,0.1);
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="login-container">
        <h3 class="text-center mb-4 text-shopee">Đăng nhập</h3>
        
        <asp:Label ID="lblMessage" runat="server" CssClass="text-danger d-block mb-3" Visible="false"></asp:Label>

        <div class="mb-3">
            <label class="form-label">Tên đăng nhập</label>
            <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="Nhập username..."></asp:TextBox>
        </div>
        
        <div class="mb-3">
            <label class="form-label">Mật khẩu</label>
            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Nhập mật khẩu..."></asp:TextBox>
        </div>
        
        <div class="d-grid mt-4">
            <asp:Button ID="btnLogin" runat="server" Text="Đăng Nhập" CssClass="btn btn-shopee btn-lg" OnClick="btnLogin_Click" />
        </div>
    </div>
</asp:Content>
