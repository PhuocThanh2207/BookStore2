<%@ Page Title="Nhật ký thao tác – Quản trị" Language="C#" MasterPageFile="~/Layout/Admin.master" AutoEventWireup="true" CodeFile="AuditLogs.aspx.cs" Inherits="AdminAuditLogsPage" %>
<%-- Nhat ky thao tac quan tri (AuditLogs): theo doi ai da sua don, sach, tai khoan, phan quyen. --%>

<asp:Content ContentPlaceHolderID="pageTitle" runat="server">Nhật ký quản trị</asp:Content>

<asp:Content ContentPlaceHolderID="main" runat="server">
    <asp:Panel ID="pnlFilter" runat="server" CssClass="card toolbar" DefaultButton="btnFind">
        <div class="field grow">
            <label class="field__label" for="<%= txtKey.ClientID %>">Tìm trong nhật ký</label>
            <asp:TextBox ID="txtKey" runat="server" CssClass="input" MaxLength="100" placeholder="Tài khoản, hành động, mã đơn, mã sách…" />
        </div>
        <asp:Button ID="btnFind" runat="server" CssClass="btn btn--secondary" Text="Tìm" OnClick="btnFind_Click" CausesValidation="false" />
    </asp:Panel>

    <div class="admin-table-wrap">
        <table class="admin-table">
            <thead><tr><th>Thời gian</th><th>Người thực hiện</th><th>Hành động</th><th>Đối tượng</th><th>Chi tiết</th></tr></thead>
            <tbody>
                <asp:Repeater ID="rptRows" runat="server">
                    <ItemTemplate>
                        <tr>
                            <td style="white-space:nowrap"><%# ((DateTime)Eval("CreatedAt")).ToString("dd/MM/yyyy HH:mm") %></td>
                            <td><b>@<%#: Eval("Username") %></b></td>
                            <td><span class="pill pill--admin"><%#: Eval("Action") %></span></td>
                            <td><%#: Eval("Target") ?? "—" %></td>
                            <td class="muted"><%#: Eval("Detail") ?? "—" %></td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>
        <asp:PlaceHolder ID="phEmpty" runat="server" Visible="false"><p class="empty" style="padding:var(--sp-6)">Chưa có nhật ký thao tác nào.</p></asp:PlaceHolder>
    </div>
    <asp:Literal ID="litPager" runat="server" />
</asp:Content>
