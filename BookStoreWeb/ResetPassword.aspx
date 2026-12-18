<%@ Page Title="Đặt lại mật khẩu – Nhà Sách SGK" Language="C#" MasterPageFile="~/Layout/Site.master" AutoEventWireup="true" CodeFile="ResetPassword.aspx.cs" Inherits="ResetPasswordPage" %>
<%-- Quen mat khau, buoc 2 (R7): nhap ma OTP (10 phut, 1 lan, sai 5 lan bi huy) + mat khau moi. --%>

<asp:Content ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="<%= Format.Asset("~/Layout/Account.css") %>" />
</asp:Content>

<asp:Content ContentPlaceHolderID="main" runat="server">
    <div class="auth auth--narrow">
        <asp:Panel ID="pnlForm" runat="server" CssClass="card auth__card" DefaultButton="btnReset">
            <img class="auth__owl-sm owl" src="<%= ResolveUrl("~/Layout/img/cu-bong.svg") %>" alt="" />
            <h1>Đặt mật khẩu mới</h1>
            <p class="muted">Mở email và nhập mã 6 số Cú Bông vừa gửi. Mã có hiệu lực 10 phút.</p>

            <asp:Literal ID="litDev" runat="server" />
            <asp:Literal ID="litMsg" runat="server" />

            <div class="field">
                <label class="field__label" for="<%= txtEmail.ClientID %>">Email</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="input" TextMode="Email" MaxLength="100" autocomplete="email" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" CssClass="validator" Display="Dynamic" SetFocusOnError="true" ErrorMessage="Vui lòng nhập email." />
            </div>
            <div class="field">
                <label class="field__label" for="<%= txtOtp.ClientID %>">Mã xác nhận (6 số)</label>
                <asp:TextBox ID="txtOtp" runat="server" CssClass="input otp-input" MaxLength="6" autocomplete="one-time-code" inputmode="numeric" placeholder="••••••" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtOtp" CssClass="validator" Display="Dynamic" SetFocusOnError="true" ErrorMessage="Vui lòng nhập mã xác nhận." />
                <asp:RegularExpressionValidator runat="server" ControlToValidate="txtOtp" CssClass="validator" Display="Dynamic" SetFocusOnError="true"
                    ValidationExpression="^\s*\d{6}\s*$" ErrorMessage="Mã gồm đúng 6 chữ số." />
            </div>
            <div class="form-grid">
                <div class="field">
                    <label class="field__label" for="<%= txtPass.ClientID %>">Mật khẩu mới</label>
                    <asp:TextBox ID="txtPass" runat="server" CssClass="input" TextMode="Password" MaxLength="50" autocomplete="new-password" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPass" CssClass="validator" Display="Dynamic" SetFocusOnError="true" ErrorMessage="Vui lòng nhập mật khẩu mới." />
                    <asp:RegularExpressionValidator runat="server" ControlToValidate="txtPass" CssClass="validator" Display="Dynamic" SetFocusOnError="true"
                        ValidationExpression="^[\s\S]{6,50}$" ErrorMessage="Mật khẩu 6–50 ký tự." />
                </div>
                <div class="field">
                    <label class="field__label" for="<%= txtPass2.ClientID %>">Nhập lại</label>
                    <asp:TextBox ID="txtPass2" runat="server" CssClass="input" TextMode="Password" MaxLength="50" autocomplete="new-password" />
                    <asp:CompareValidator runat="server" ControlToValidate="txtPass2" ControlToCompare="txtPass" CssClass="validator" Display="Dynamic" SetFocusOnError="true" ErrorMessage="Hai mật khẩu chưa giống nhau." />
                </div>
            </div>
            <div class="form-actions">
                <asp:Button ID="btnReset" runat="server" Text="Đổi mật khẩu" CssClass="btn btn--primary btn--lg btn--block" OnClick="btnReset_Click" />
            </div>
            <p class="auth__alt">Chưa nhận được mã? <a href="<%= ResolveUrl("~/ForgotPassword.aspx") %>">Gửi lại mã</a></p>
        </asp:Panel>
    </div>
</asp:Content>
