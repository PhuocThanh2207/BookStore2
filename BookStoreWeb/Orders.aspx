<%@ Page Title="Đơn hàng của tôi – Nhà Sách SGK" Language="C#" MasterPageFile="~/Layout/Site.master" AutoEventWireup="true" CodeFile="Orders.aspx.cs" Inherits="OrdersPage" %>
<%-- Don cua toi (R11): loc theo trang thai, phan trang. --%>

<asp:Content ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="<%= Format.Asset("~/Layout/Catalog.css") %>" />
    <link rel="stylesheet" href="<%= Format.Asset("~/Layout/Orders.css") %>" />
</asp:Content>

<asp:Content ContentPlaceHolderID="main" runat="server">
    <nav class="crumbs" aria-label="Vị trí">
        <a href="<%= ResolveUrl("~/") %>">Trang chủ</a><a href="<%= ResolveUrl("~/Account.aspx") %>">Tài khoản</a><span aria-current="page">Đơn hàng của tôi</span>
    </nav>
    <h1 class="cart-title">Đơn hàng của tôi</h1>

    <nav class="order-tabs" aria-label="Lọc theo trạng thái"><asp:Literal ID="litTabs" runat="server" /></nav>

    <asp:Repeater ID="rptOrders" runat="server">
        <HeaderTemplate><div class="order-list"></HeaderTemplate>
        <ItemTemplate>
            <a class="card order-card" href="<%# Html.Query("~/OrderDetail.aspx", "id", Eval("Id")) %>">
                <div class="order-card__head">
                    <strong>Đơn #<%# Eval("Id") %></strong>
                    <span class="muted"><%# ((DateTime)Eval("CreatedAt")).ToString("HH:mm · dd/MM/yyyy") %></span>
                    <span class="chip status--<%# Eval("Status") %>"><%#: Eval("StatusName") %></span>
                    <%# (bool)Eval("IsCancelRequested") ? "<span class=\"pill pill--bad\">Chờ duyệt hủy</span>" : "" %>
                </div>
                <div class="order-card__body">
                    <div class="order-card__covers"><%# Covers(Eval("Covers")) %></div>
                    <div class="order-card__info">
                        <span><%# Eval("LineCount") %> đầu sách · <%# Eval("TotalQuantity") %> cuốn</span>
                        <span class="muted"><%#: Eval("PaymentMethodName") %> · <%#: Eval("PaymentStatusName") %></span>
                    </div>
                    <div class="order-card__total"><span class="muted">Tổng tiền</span><strong class="price"><%#: Format.Money(Eval("Total")) %></strong></div>
                </div>
            </a>
        </ItemTemplate>
        <FooterTemplate></div></FooterTemplate>
    </asp:Repeater>
    <asp:Literal ID="litPager" runat="server" />

    <asp:PlaceHolder ID="phEmpty" runat="server" Visible="false">
        <div class="empty">
            <img class="owl" src="<%= ResolveUrl("~/Layout/img/cu-bong.svg") %>" alt="" />
            <h3><asp:Literal ID="litEmpty" runat="server" /></h3>
            <a class="btn btn--cta" href="<%= ResolveUrl("~/#bo-sach") %>">Chọn bộ sách theo lớp</a>
        </div>
    </asp:PlaceHolder>
</asp:Content>
