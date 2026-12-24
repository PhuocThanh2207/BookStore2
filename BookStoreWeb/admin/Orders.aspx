<%@ Page Title="Đơn hàng – Quản trị" Language="C#" MasterPageFile="~/Layout/Admin.master" AutoEventWireup="true" CodeFile="Orders.aspx.cs" Inherits="AdminOrdersPage" %>
<%-- R16: danh sach don, loc theo trang thai (kem so luong) va tu khoa; bam vao don de xu ly. --%>

<asp:Content ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="<%= Format.Asset("~/Layout/Orders.css") %>" />
</asp:Content>
<asp:Content ContentPlaceHolderID="pageTitle" runat="server">Đơn hàng</asp:Content>

<asp:Content ContentPlaceHolderID="main" runat="server">
    <nav class="order-tabs" aria-label="Lọc theo trạng thái" style="margin:0"><asp:Literal ID="litTabs" runat="server" /></nav>

    <asp:Panel ID="pnlFilter" runat="server" CssClass="card toolbar" DefaultButton="btnFind">
        <div class="field grow">
            <label class="field__label" for="<%= txtKey.ClientID %>">Tìm đơn</label>
            <asp:TextBox ID="txtKey" runat="server" CssClass="input" MaxLength="100" placeholder="Mã đơn, số điện thoại, tên người nhận, tên đăng nhập" />
        </div>
        <asp:Button ID="btnFind" runat="server" CssClass="btn btn--secondary" Text="Tìm" OnClick="btnFind_Click" CausesValidation="false" />
        <asp:Button ID="btnExport" runat="server" CssClass="btn btn--primary" Text="⬇ Xuất Excel (CSV)" OnClick="btnExport_Click" CausesValidation="false" />
    </asp:Panel>

    <div class="admin-table-wrap">
        <table class="admin-table">
            <thead><tr><th>Mã</th><th>Ngày đặt</th><th>Người nhận</th><th class="num">Số cuốn</th><th class="num">Tổng tiền</th><th>Thanh toán</th><th>Trạng thái</th><th></th></tr></thead>
            <tbody>
                <asp:Repeater ID="rptRows" runat="server">
                    <ItemTemplate>
                        <tr>
                            <td class="title"><a href="<%# ResolveUrl("~/admin/OrderDetail.aspx?id=" + Eval("Id")) %>">#<%# Eval("Id") %></a></td>
                            <td><%# ((DateTime)Eval("CreatedAt")).ToString("dd/MM/yyyy HH:mm") %></td>
                            <td><b><%#: Eval("RecipientName") %></b><br /><span class="muted"><%#: Eval("Phone") %> · @<%#: Eval("Username") %></span></td>
                            <td class="num"><%# Eval("TotalQuantity") %></td>
                            <td class="num"><b><%#: Format.Money(Eval("Total")) %></b></td>
                            <td><%# (bool)Eval("IsOnline") ? "Chuyển khoản" : "COD" %><br />
                                <span class="pill <%# (int)Eval("PaymentStatus") == 1 ? "pill--on" : (int)Eval("PaymentStatus") == 2 ? "pill--bad" : "pill--off" %>"><%#: Eval("PaymentStatusName") %></span></td>
                            <td><span class="chip status--<%# Eval("Status") %>"><%#: Eval("StatusName") %></span><%# (bool)Eval("IsCancelRequested") ? "<br /><span class=\"pill pill--bad\" style=\"margin-top:4px\">⚠ Khách yêu cầu hủy</span>" : "" %></td>
                            <td><div class="row-actions"><a href="<%# ResolveUrl("~/admin/OrderDetail.aspx?id=" + Eval("Id")) %>">Xử lý →</a></div></td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>
        <asp:PlaceHolder ID="phEmpty" runat="server" Visible="false"><p class="empty" style="padding:var(--sp-6)">Không có đơn nào.</p></asp:PlaceHolder>
    </div>
    <asp:Literal ID="litPager" runat="server" />
</asp:Content>
