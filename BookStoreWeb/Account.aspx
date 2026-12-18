<%@ Page Title="Tài khoản của tôi – Nhà Sách SGK" Language="C#" MasterPageFile="~/Layout/Site.master" AutoEventWireup="true" CodeFile="Account.aspx.cs" Inherits="AccountPage" %>

<asp:Content ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="<%= Format.Asset("~/Layout/Account.css") %>" />
</asp:Content>

<asp:Content ContentPlaceHolderID="main" runat="server">
    <div class="account">
        <aside class="card account__side">
            <div class="account__who">
                <span class="account__avatar" aria-hidden="true"><%: Initial %></span>
                <div><strong><%: Info.FullName %></strong><br /><span class="muted">@<%: Info.Username %></span></div>
            </div>
            <a href="#ho-so" class="is-on">Hồ sơ</a>
            <a href="#mat-khau">Đổi mật khẩu</a>
            <% if (Info.IsAdmin) { %>
                <a href="<%= ResolveUrl("~/admin/Default.aspx") %>">Trang quản trị</a>
            <% } else { %>
                <a href="<%= ResolveUrl("~/Orders.aspx") %>">Đơn hàng của tôi</a>
            <% } %>
            <p class="muted" style="font-size:var(--fs-xs);margin:var(--sp-3) var(--sp-3) 0">Thành viên từ <%= Info.CreatedAt.ToString("dd/MM/yyyy") %></p>
        </aside>

        <div class="account__main">
            <asp:Literal ID="litWelcome" runat="server" />

            <asp:Panel ID="pnlProfile" runat="server" CssClass="card" DefaultButton="btnSave">
                <h2 id="ho-so">Hồ sơ</h2>
                <asp:Literal ID="litProfileMsg" runat="server" />
                <div class="form-grid">
                    <div class="field">
                        <label class="field__label">Tên đăng nhập</label>
                        <input class="input" value="<%: Info.Username %>" disabled="disabled" />
                    </div>
                    <div class="field">
                        <label class="field__label" for="<%= txtName.ClientID %>">Họ tên <span class="req">*</span></label>
                        <asp:TextBox ID="txtName" runat="server" ValidateRequestMode="Disabled" CssClass="input" MaxLength="100" autocomplete="name" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" ValidationGroup="profile" CssClass="validator" Display="Dynamic" SetFocusOnError="true" ErrorMessage="Vui lòng nhập họ tên." />
                    </div>
                    <div class="field">
                        <label class="field__label" for="<%= txtEmail.ClientID %>">Email <span class="req">*</span></label>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="input" TextMode="Email" MaxLength="100" autocomplete="email" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" ValidationGroup="profile" CssClass="validator" Display="Dynamic" SetFocusOnError="true" ErrorMessage="Vui lòng nhập email." />
                        <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEmail" ValidationGroup="profile" CssClass="validator" Display="Dynamic" SetFocusOnError="true"
                            ValidationExpression="^\s*[^@\s]+@[^@\s]+\.[^@\s]+\s*$" ErrorMessage="Email không hợp lệ." />
                    </div>
                    <div class="field">
                        <label class="field__label" for="<%= txtPhone.ClientID %>">Số điện thoại</label>
                        <asp:TextBox ID="txtPhone" runat="server" CssClass="input" TextMode="Phone" MaxLength="11" autocomplete="tel" />
                        <asp:RegularExpressionValidator runat="server" ControlToValidate="txtPhone" ValidationGroup="profile" CssClass="validator" Display="Dynamic" SetFocusOnError="true"
                            ValidationExpression="^\s*0\d{9,10}\s*$" ErrorMessage="Số điện thoại gồm 10–11 số, bắt đầu bằng 0." />
                    </div>
                    <div class="field field--wide">
                        <label class="field__label" for="<%= txtAddress.ClientID %>">Địa chỉ giao hàng</label>
                        <asp:TextBox ID="txtAddress" runat="server" ValidateRequestMode="Disabled" CssClass="input" MaxLength="200" autocomplete="street-address" />
                        <span class="field__hint">Dùng làm địa chỉ mặc định khi đặt hàng</span>
                    </div>
                </div>
                <div class="form-actions">
                    <asp:Button ID="btnSave" runat="server" Text="Lưu hồ sơ" CssClass="btn btn--primary" ValidationGroup="profile" OnClick="btnSave_Click" />
                </div>
            </asp:Panel>

            <asp:Panel ID="pnlPassword" runat="server" CssClass="card" DefaultButton="btnChangePass">
                <h2 id="mat-khau">Đổi mật khẩu</h2>
                <asp:Literal ID="litPassMsg" runat="server" />
                <div class="form-grid">
                    <div class="field field--wide">
                        <label class="field__label" for="<%= txtOld.ClientID %>">Mật khẩu hiện tại</label>
                        <asp:TextBox ID="txtOld" runat="server" CssClass="input" TextMode="Password" MaxLength="50" autocomplete="current-password" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtOld" ValidationGroup="pass" CssClass="validator" Display="Dynamic" SetFocusOnError="true" ErrorMessage="Vui lòng nhập mật khẩu hiện tại." />
                    </div>
                    <div class="field">
                        <label class="field__label" for="<%= txtNew.ClientID %>">Mật khẩu mới</label>
                        <asp:TextBox ID="txtNew" runat="server" CssClass="input" TextMode="Password" MaxLength="50" autocomplete="new-password" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNew" ValidationGroup="pass" CssClass="validator" Display="Dynamic" SetFocusOnError="true" ErrorMessage="Vui lòng nhập mật khẩu mới." />
                        <asp:RegularExpressionValidator runat="server" ControlToValidate="txtNew" ValidationGroup="pass" CssClass="validator" Display="Dynamic" SetFocusOnError="true"
                            ValidationExpression="^[\s\S]{6,50}$" ErrorMessage="Mật khẩu 6–50 ký tự." />
                    </div>
                    <div class="field">
                        <label class="field__label" for="<%= txtNew2.ClientID %>">Nhập lại mật khẩu mới</label>
                        <asp:TextBox ID="txtNew2" runat="server" CssClass="input" TextMode="Password" MaxLength="50" autocomplete="new-password" />
                        <asp:CompareValidator runat="server" ControlToValidate="txtNew2" ControlToCompare="txtNew" ValidationGroup="pass" CssClass="validator" Display="Dynamic" SetFocusOnError="true" ErrorMessage="Hai mật khẩu chưa giống nhau." />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNew2" ValidationGroup="pass" CssClass="validator" Display="Dynamic" SetFocusOnError="true" ErrorMessage="Vui lòng nhập lại mật khẩu mới." />
                    </div>
                </div>
                <div class="form-actions">
                    <asp:Button ID="btnChangePass" runat="server" Text="Đổi mật khẩu" CssClass="btn btn--secondary" ValidationGroup="pass" OnClick="btnChangePass_Click" />
                </div>
            </asp:Panel>
        </div>
    </div>
</asp:Content>
