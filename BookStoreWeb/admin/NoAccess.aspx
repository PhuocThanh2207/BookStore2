<%@ Page Title="Chưa được cấp quyền – Quản trị" Language="C#" MasterPageFile="~/Layout/Admin.master" AutoEventWireup="true" CodeFile="NoAccess.aspx.cs" Inherits="AdminNoAccessPage" %>

<asp:Content ContentPlaceHolderID="pageTitle" runat="server">Chưa được cấp quyền</asp:Content>

<asp:Content ContentPlaceHolderID="main" runat="server">
    <div class="card" style="max-width:540px">
        <h2 style="margin-top:0;font-size:var(--fs-lg)">Tài khoản chưa được cấp menu quản trị nào</h2>
        <p class="muted">Tài khoản <b>@<%: CurrentUser.Username %></b> hiện là quản trị viên nhưng chưa được phân quyền truy cập mục nào trong khu vực quản trị. Vui lòng liên hệ quản trị viên chính để cấp quyền menu.</p>
        <div class="form-actions">
            <a class="btn btn--primary" href="<%= ResolveUrl("~/") %>">Về trang cửa hàng</a>
        </div>
    </div>
</asp:Content>
