<%@ Page Title="Tổng quan – Quản trị" Language="C#" MasterPageFile="~/Layout/Admin.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="AdminHomePage" %>
<%-- Trang dich sau khi quan tri vien dang nhap (R13). Chi hien KPI / loi tat theo quyen menu. --%>

<asp:Content ContentPlaceHolderID="pageTitle" runat="server">Tổng quan</asp:Content>

<asp:Content ContentPlaceHolderID="main" runat="server">
    <p class="muted" style="margin:0">Xin chào <b><%: CurrentUserName %></b> 👋 Chào mừng bạn quay lại trang quản trị.</p>
    <% if (CanBooks || CanCategories) { %>
    <div class="kpis">
        <% if (CanBooks) { %>
        <div class="card kpi"><span>Sách đang bán</span><b><%= OnSale %></b><a href="<%= ResolveUrl("~/admin/Books.aspx?tt=dang-ban") %>">Quản lý sách →</a></div>
        <div class="card kpi"><span>Sách sắp hết hàng (&lt; 10)</span><b class="<%= LowStock > 0 ? "stock-low" : "" %>"><%= LowStock %></b><a href="<%= ResolveUrl("~/admin/Books.aspx?tt=sap-het") %>">Xem để nhập thêm →</a></div>
        <div class="card kpi"><span>Sách đang ẩn</span><b><%= Hidden %></b><a href="<%= ResolveUrl("~/admin/Books.aspx?tt=dang-an") %>">Xem →</a></div>
        <% } %>
        <% if (CanCategories) { %>
        <div class="card kpi"><span>Cấp học / lớp</span><b><%= Levels %> / <%= Grades %></b><a href="<%= ResolveUrl("~/admin/Categories.aspx") %>">Quản lý danh mục →</a></div>
        <% } %>
    </div>
    <% } %>
    <div class="card">
        <h2 style="font-size:var(--fs-lg)">Việc cần làm</h2>
        <p class="muted" style="margin:0"><%= QuickLinksHtml %></p>
    </div>
</asp:Content>
