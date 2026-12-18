<%@ Page Title="Đăng nhập – Nhà Sách SGK" Language="C#" MasterPageFile="~/Layout/Site.master" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="LoginPage" %>

<asp:Content ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="<%= Format.Asset("~/Layout/Account.css") %>" />
</asp:Content>

<asp:Content ContentPlaceHolderID="main" runat="server">
    <div class="auth">
        <aside class="auth__aside">
            <img class="auth__owl owl" src="<%= ResolveUrl("~/Layout/img/cu-bong.svg") %>" alt="" />
            <h2>Chào bạn quay lại!</h2>
            <p class="muted">Cú Bông đã giữ sẵn giỏ hàng cho bạn.</p>
            <ul>
                <li>Giỏ hàng được lưu, đổi máy vẫn còn</li>
                <li>Theo dõi đơn từ lúc đặt tới lúc giao</li>
                <li>Đánh giá đơn đã nhận</li>
            </ul>
        </aside>

        <asp:Panel ID="pnlForm" runat="server" CssClass="card auth__card" DefaultButton="btnLogin">
            <h1>Đăng nhập</h1>
            <p class="muted">Chưa có tài khoản? <a href="<%= RegisterUrl %>">Đăng ký miễn phí</a></p>

            <asp:Literal ID="litAlert" runat="server" />

            <div class="field">
                <label class="field__label" for="<%= txtUser.ClientID %>">Tên đăng nhập</label>
                <asp:TextBox ID="txtUser" runat="server" CssClass="input" MaxLength="50" autocomplete="username" autocapitalize="none" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtUser" CssClass="validator" Display="Dynamic" SetFocusOnError="true" ErrorMessage="Vui lòng nhập tên đăng nhập." />
            </div>
            <div class="field">
                <label class="field__label" for="<%= txtPass.ClientID %>">Mật khẩu</label>
                <asp:TextBox ID="txtPass" runat="server" CssClass="input" TextMode="Password" MaxLength="50" autocomplete="current-password" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPass" CssClass="validator" Display="Dynamic" SetFocusOnError="true" ErrorMessage="Vui lòng nhập mật khẩu." />
            </div>

            <div class="form-actions">
                <asp:Button ID="btnLogin" runat="server" Text="Đăng nhập" CssClass="btn btn--primary btn--lg btn--block" OnClick="btnLogin_Click" />
            </div>
            <p class="auth__alt"><a href="<%= ResolveUrl("~/ForgotPassword.aspx") %>">Quên mật khẩu?</a></p>
        </asp:Panel>
    </div>
</asp:Content>
