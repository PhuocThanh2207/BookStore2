<%@ Page Title="Kết quả thanh toán – Nhà Sách SGK" Language="C#" MasterPageFile="~/Layout/Site.master" AutoEventWireup="true" CodeFile="PaymentReturn.aspx.cs" Inherits="PaymentReturnPage" %>
<%-- VNPay chuyen khach ve day kem ket qua (R9). Kiem chu ky + so tien roi cap nhat don (giong IPN, chi xu ly 1 lan). --%>

<asp:Content ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="<%= Format.Asset("~/Layout/Orders.css") %>" />
</asp:Content>

<asp:Content ContentPlaceHolderID="main" runat="server">
    <div class="pay-result card pay-result--<%= Kind %>">
        <div class="pay-result__icon" aria-hidden="true"><%= Icon %></div>
        <h1><%: Heading %></h1>
        <p class="muted"><%: Detail %></p>
        <div class="pay-result__actions">
            <% if (OrderId > 0) { %>
                <a class="btn btn--primary" href="<%= Html.Query("~/OrderDetail.aspx", "id", OrderId) %>">Xem đơn #<%= OrderId %></a>
            <% } %>
            <a class="btn btn--secondary" href="<%= ResolveUrl("~/") %>">Về trang chủ</a>
        </div>
    </div>
</asp:Content>
