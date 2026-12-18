<%@ Page Title="Quên mật khẩu – Nhà Sách SGK" Language="C#" MasterPageFile="~/Layout/Site.master" AutoEventWireup="true" CodeFile="ForgotPassword.aspx.cs" Inherits="ForgotPasswordPage" %>
<%-- Quen mat khau, buoc 1 (R7): nhap email da dang ky -> nhan ma OTP 6 so. --%>

<asp:Content ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="<%= Format.Asset("~/Layout/Account.css") %>" />
</asp:Content>

<asp:Content ContentPlaceHolderID="main" runat="server">
    <div class="auth auth--narrow">
        <asp:Panel ID="pnlForm" runat="server" CssClass="card auth__card" DefaultButton="btnSend">
            <img class="auth__owl-sm owl" src="<%= ResolveUrl("~/Layout/img/cu-bong.svg") %>" alt="" />
            <h1>Quên mật khẩu?</h1>
            <p class="muted">Nhập email bạn đã dùng khi đăng ký. Cú Bông sẽ gửi một <b>mã 6 số</b> để bạn đặt mật khẩu mới.</p>

            <asp:Literal ID="litMsg" runat="server" />

            <div class="field">
                <label class="field__label" for="<%= txtEmail.ClientID %>">Email</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="input" TextMode="Email" MaxLength="100" autocomplete="email" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" CssClass="validator" Display="Dynamic" SetFocusOnError="true" ErrorMessage="Vui lòng nhập email." />
                <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEmail" CssClass="validator" Display="Dynamic" SetFocusOnError="true"
                    ValidationExpression="^\s*[^@\s]+@[^@\s]+\.[^@\s]+\s*$" ErrorMessage="Email không hợp lệ." />
            </div>
            <div class="form-actions">
                <asp:Button ID="btnSend" runat="server" Text="Gửi mã xác nhận" CssClass="btn btn--primary btn--lg btn--block" OnClick="btnSend_Click" />
            </div>
            <p class="auth__alt">Đã có mã? <a href="<%= ResolveUrl("~/ResetPassword.aspx") %>">Nhập mã</a> · <a href="<%= ResolveUrl("~/Login.aspx") %>">Quay lại đăng nhập</a></p>
        </asp:Panel>
    </div>
</asp:Content>
