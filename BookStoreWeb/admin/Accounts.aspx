<%@ Page Title="Tài khoản – Quản trị" Language="C#" MasterPageFile="~/Layout/Admin.master" AutoEventWireup="true" CodeFile="Accounts.aspx.cs" Inherits="AdminAccountsPage" %>
<%-- R17: khoa / mo khoa, doi quyen; khong tu khoa / tu ha quyen chinh minh. --%>

<asp:Content ContentPlaceHolderID="pageTitle" runat="server">Tài khoản</asp:Content>

<asp:Content ContentPlaceHolderID="main" runat="server">
    <asp:Literal ID="litMsg" runat="server" />

    <details class="card">
        <summary style="cursor:pointer;font-weight:var(--fw-semi);color:var(--c-primary)">+ Tạo nhanh tài khoản nhân viên quản trị</summary>
        <div class="form-grid" style="margin-top:var(--sp-4)">
            <div class="field">
                <label class="field__label" for="<%= txtNewUser.ClientID %>">Tên đăng nhập *</label>
                <asp:TextBox ID="txtNewUser" runat="server" CssClass="input" MaxLength="50" placeholder="vd: nv_banhang" />
            </div>
            <div class="field">
                <label class="field__label" for="<%= txtNewPass.ClientID %>">Mật khẩu *</label>
                <asp:TextBox ID="txtNewPass" runat="server" CssClass="input" TextMode="Password" MaxLength="50" placeholder="Tối thiểu 6 ký tự" />
            </div>
            <div class="field">
                <label class="field__label" for="<%= txtNewName.ClientID %>">Họ tên *</label>
                <asp:TextBox ID="txtNewName" runat="server" CssClass="input" MaxLength="100" placeholder="Nguyễn Văn A" />
            </div>
            <div class="field">
                <label class="field__label" for="<%= txtNewEmail.ClientID %>">Email *</label>
                <asp:TextBox ID="txtNewEmail" runat="server" CssClass="input" TextMode="Email" MaxLength="100" placeholder="nv@sgk.local" />
            </div>
            <div class="field">
                <label class="field__label" for="<%= txtNewPhone.ClientID %>">Số điện thoại</label>
                <asp:TextBox ID="txtNewPhone" runat="server" CssClass="input" MaxLength="15" placeholder="0901234567" />
            </div>
            <div class="field">
                <label class="field__label" for="<%= ddlTemplate.ClientID %>">Nhóm quyền mẫu</label>
                <asp:DropDownList ID="ddlTemplate" runat="server" CssClass="select">
                    <asp:ListItem Value="sales">Nhân viên bán hàng (Tổng quan, Đơn hàng, Chat, Đánh giá)</asp:ListItem>
                    <asp:ListItem Value="warehouse">Nhân viên kho (Tổng quan, Danh mục, Sách)</asp:ListItem>
                    <asp:ListItem Value="support">Chăm sóc khách hàng (Tổng quan, Chat, Đánh giá)</asp:ListItem>
                    <asp:ListItem Value="full">Quản lý (Toàn quyền 9/9 menu)</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="field field--wide">
                <asp:Button ID="btnCreateStaff" runat="server" CssClass="btn btn--primary" Text="Tạo nhân viên" OnClick="btnCreateStaff_Click" CausesValidation="false" />
            </div>
        </div>
    </details>

    <asp:Panel ID="pnlFilter" runat="server" CssClass="card toolbar" DefaultButton="btnFind">
        <div class="field grow">
            <label class="field__label" for="<%= txtKey.ClientID %>">Tìm tài khoản</label>
            <asp:TextBox ID="txtKey" runat="server" CssClass="input" MaxLength="100" placeholder="Tên đăng nhập, họ tên, email, số điện thoại" />
        </div>
        <asp:Button ID="btnFind" runat="server" CssClass="btn btn--secondary" Text="Tìm" OnClick="btnFind_Click" CausesValidation="false" />
    </asp:Panel>

    <div class="admin-table-wrap">
        <table class="admin-table">
            <thead><tr><th>Tài khoản</th><th>Liên hệ</th><th class="num">Số đơn</th><th>Quyền</th><th>Trạng thái</th><th>Ngày tạo</th><th></th></tr></thead>
            <tbody>
                <asp:Repeater ID="rptRows" runat="server" OnItemCommand="rptRows_ItemCommand">
                    <ItemTemplate>
                        <tr class="<%# (bool)Eval("IsLocked") ? "is-hidden" : "" %>">
                            <td class="title"><b><%#: Eval("FullName") %></b><%# (bool)Eval("IsMe") ? " <span class=\"pill pill--on\">bạn</span>" : "" %><br /><span class="muted">@<%#: Eval("Username") %></span></td>
                            <td><%#: Eval("Email") %><br /><span class="muted"><%#: Eval("Phone") ?? "—" %></span></td>
                            <td class="num"><a href="<%# Html.Query("~/admin/Orders.aspx", "q", Eval("Username")) %>"><%# Eval("OrderCount") %></a></td>
                            <td>
                                <span class="pill <%# (bool)Eval("IsAdmin") ? "pill--admin" : "pill--off" %>"><%# (bool)Eval("IsAdmin") ? "Quản trị" : "Khách hàng" %></span>
                                <asp:PlaceHolder runat="server" Visible='<%# (bool)Eval("IsAdmin") %>'>
                                    <br /><span class="muted" style="font-size:var(--fs-xs)"><%# Eval("MenuCount") %>/<%# Eval("TotalMenus") %> menu</span>
                                </asp:PlaceHolder>
                            </td>
                            <td><span class="pill <%# (bool)Eval("IsLocked") ? "pill--bad" : "pill--on" %>"><%# (bool)Eval("IsLocked") ? "Đang khóa" : "Hoạt động" %></span></td>
                            <td><%# ((DateTime)Eval("CreatedAt")).ToString("dd/MM/yyyy") %></td>
                            <td>
                                <div class="row-actions">
                                    <asp:HyperLink runat="server" Visible='<%# (bool)Eval("IsAdmin") %>' NavigateUrl='<%# "~/admin/Permissions.aspx?user=" + HttpUtility.UrlEncode((string)Eval("Username")) %>'>Phân quyền</asp:HyperLink>
                                    <asp:LinkButton runat="server" CommandName='<%# (bool)Eval("IsAdmin") ? "customer" : "admin" %>' CommandArgument='<%# Eval("Username") %>'
                                        Visible='<%# !(bool)Eval("IsMe") %>' CausesValidation="false"
                                        OnClientClick='<%# "return confirm(\"" + ((bool)Eval("IsAdmin") ? "Bỏ quyền quản trị của " : "Cấp quyền quản trị cho ") + HttpUtility.JavaScriptStringEncode((string)Eval("Username")) + "?\");" %>'><%# (bool)Eval("IsAdmin") ? "Bỏ quyền QT" : "Cấp quyền QT" %></asp:LinkButton>
                                    <asp:LinkButton runat="server" CssClass='<%# (bool)Eval("IsLocked") ? "" : "danger" %>' CommandName='<%# (bool)Eval("IsLocked") ? "unlock" : "lock" %>'
                                        CommandArgument='<%# Eval("Username") %>' Visible='<%# !(bool)Eval("IsMe") %>' CausesValidation="false"
                                        OnClientClick='<%# (bool)Eval("IsLocked") ? "" : "return confirm(\"Khóa tài khoản " + HttpUtility.JavaScriptStringEncode((string)Eval("Username")) + "? Người này sẽ bị đăng xuất ngay.\");" %>'><%# (bool)Eval("IsLocked") ? "Mở khóa" : "Khóa" %></asp:LinkButton>
                                </div>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>
        <asp:PlaceHolder ID="phEmpty" runat="server" Visible="false"><p class="empty" style="padding:var(--sp-6)">Không có tài khoản nào khớp.</p></asp:PlaceHolder>
    </div>
    <asp:Literal ID="litPager" runat="server" />
</asp:Content>
