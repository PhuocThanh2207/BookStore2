<%@ Page Title="Đăng ký – Nhà Sách SGK" Language="C#" MasterPageFile="~/Layout/Site.master" AutoEventWireup="true" CodeFile="Register.aspx.cs" Inherits="RegisterPage" %>

<asp:Content ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="<%= Format.Asset("~/Layout/Account.css") %>" />
</asp:Content>

<asp:Content ContentPlaceHolderID="main" runat="server">
    <div class="auth">
        <aside class="auth__aside">
            <img class="auth__owl owl" src="<%= ResolveUrl("~/Layout/img/cu-bong.svg") %>" alt="" />
            <h2>Tạo tài khoản trong 1 phút</h2>
            <p class="muted">Để đặt sách, theo dõi đơn và nhận email khi đơn đổi trạng thái.</p>
            <ul>
                <li>Đủ bộ sách giáo khoa lớp 1 – 12</li>
                <li>Giao tận nhà trong 2 – 3 ngày</li>
                <li>Trả tiền khi nhận hàng hoặc chuyển khoản mã QR</li>
            </ul>
        </aside>

        <asp:Panel ID="pnlForm" runat="server" CssClass="card auth__card" DefaultButton="btnRegister">
            <h1>Đăng ký</h1>
            <p class="muted">Đã có tài khoản? <a href="<%= LoginUrl %>">Đăng nhập</a></p>

            <asp:Literal ID="litAlert" runat="server" />

            <div class="form-grid">
                <div class="field">
                    <label class="field__label" for="<%= txtUser.ClientID %>">Tên đăng nhập <span class="req">*</span></label>
                    <asp:TextBox ID="txtUser" runat="server" CssClass="input" MaxLength="50" autocomplete="username" autocapitalize="none" />
                    <span class="field__hint">3–50 ký tự: chữ không dấu, số, dấu chấm, gạch dưới</span>
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtUser" CssClass="validator" Display="Dynamic" SetFocusOnError="true" ErrorMessage="Vui lòng nhập tên đăng nhập." />
                    <asp:RegularExpressionValidator runat="server" ControlToValidate="txtUser" CssClass="validator" Display="Dynamic" SetFocusOnError="true"
                        ValidationExpression="^\s*[A-Za-z0-9_.]{3,50}\s*$" ErrorMessage="Tên đăng nhập chưa đúng dạng." />
                </div>
                <div class="field">
                    <label class="field__label" for="<%= txtName.ClientID %>">Họ tên <span class="req">*</span></label>
                    <asp:TextBox ID="txtName" runat="server" ValidateRequestMode="Disabled" CssClass="input" MaxLength="100" autocomplete="name" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" CssClass="validator" Display="Dynamic" SetFocusOnError="true" ErrorMessage="Vui lòng nhập họ tên." />
                </div>
                <div class="field">
                    <label class="field__label" for="<%= txtEmail.ClientID %>">Email <span class="req">*</span></label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="input" TextMode="Email" MaxLength="100" autocomplete="email" />
                    <span class="field__hint">Dùng để nhận mã khi quên mật khẩu</span>
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" CssClass="validator" Display="Dynamic" SetFocusOnError="true" ErrorMessage="Vui lòng nhập email." />
                    <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEmail" CssClass="validator" Display="Dynamic" SetFocusOnError="true"
                        ValidationExpression="^\s*[^@\s]+@[^@\s]+\.[^@\s]+\s*$" ErrorMessage="Email không hợp lệ." />
                </div>
                <div class="field">
                    <label class="field__label" for="<%= txtPhone.ClientID %>">Số điện thoại</label>
                    <asp:TextBox ID="txtPhone" runat="server" CssClass="input" TextMode="Phone" MaxLength="11" autocomplete="tel" />
                    <asp:RegularExpressionValidator runat="server" ControlToValidate="txtPhone" CssClass="validator" Display="Dynamic" SetFocusOnError="true"
                        ValidationExpression="^\s*0\d{9,10}\s*$" ErrorMessage="Số điện thoại gồm 10–11 số, bắt đầu bằng 0." />
                </div>
                <div class="field field--wide">
                    <label class="field__label" for="<%= txtAddress.ClientID %>">Địa chỉ giao hàng</label>
                    <asp:TextBox ID="txtAddress" runat="server" ValidateRequestMode="Disabled" CssClass="input" MaxLength="200" autocomplete="street-address" />
                </div>
                <div class="field">
                    <label class="field__label" for="<%= txtPass.ClientID %>">Mật khẩu <span class="req">*</span></label>
                    <asp:TextBox ID="txtPass" runat="server" CssClass="input" TextMode="Password" MaxLength="50" autocomplete="new-password" />
                    <span class="field__hint">Ít nhất 6 ký tự</span>
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPass" CssClass="validator" Display="Dynamic" SetFocusOnError="true" ErrorMessage="Vui lòng nhập mật khẩu." />
                    <asp:RegularExpressionValidator runat="server" ControlToValidate="txtPass" CssClass="validator" Display="Dynamic" SetFocusOnError="true"
                        ValidationExpression="^[\s\S]{6,50}$" ErrorMessage="Mật khẩu 6–50 ký tự." />
                </div>
                <div class="field">
                    <label class="field__label" for="<%= txtPass2.ClientID %>">Nhập lại mật khẩu <span class="req">*</span></label>
                    <asp:TextBox ID="txtPass2" runat="server" CssClass="input" TextMode="Password" MaxLength="50" autocomplete="new-password" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPass2" CssClass="validator" Display="Dynamic" SetFocusOnError="true" ErrorMessage="Vui lòng nhập lại mật khẩu." />
                    <asp:CompareValidator runat="server" ControlToValidate="txtPass2" ControlToCompare="txtPass" CssClass="validator" Display="Dynamic" SetFocusOnError="true" ErrorMessage="Hai mật khẩu chưa giống nhau." />
                </div>
            </div>

            <div class="form-actions">
                <asp:Button ID="btnRegister" runat="server" Text="Tạo tài khoản" CssClass="btn btn--cta btn--lg btn--block" OnClick="btnRegister_Click" />
            </div>
        </asp:Panel>
    </div>
</asp:Content>
