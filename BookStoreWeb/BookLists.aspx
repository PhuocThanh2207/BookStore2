<%@ Page Title="Danh sách sách" Language="C#" MasterPageFile="~/Layout/Site.master" AutoEventWireup="true" CodeFile="BookLists.aspx.cs" Inherits="BookListsPage" %>
<%-- Danh sach sach theo cap hoc / lop: BookLists.aspx?id=5&sort=gia-tang&page=2 --%>

<asp:Content ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="<%= Format.Asset("~/Layout/Catalog.css") %>" />
</asp:Content>

<asp:Content ContentPlaceHolderID="main" runat="server">

    <asp:PlaceHolder ID="phFound" runat="server">
        <nav class="crumbs" aria-label="Vị trí">
            <a href="<%= ResolveUrl("~/") %>">Trang chủ</a>
            <asp:Literal ID="litCrumbs" runat="server" />
        </nav>

        <header class="page-head page-head--<%= Data.LevelCode %>">
            <div>
                <span class="chip chip--<%= Data.LevelCode %>"><%: Data.LevelName %></span>
                <h1><%: Data.Name %></h1>
                <p class="muted"><%= Data.Books.Total %> cuốn sách<%= Data.IsLevel ? " · " + Data.Siblings.Count + " lớp" : "" %></p>
            </div>
            <asp:PlaceHolder ID="phSet" runat="server">
                <div class="set-box">
                    <span class="muted">Mua trọn bộ <%= Data.SetCount %> cuốn</span>
                    <strong class="price price--lg"><%: Format.Money(Data.SetPrice) %></strong>
                    <asp:Button ID="btnAddSet" runat="server" CssClass="btn btn--cta" Text="Thêm cả bộ vào giỏ" OnClick="btnAddSet_Click" CausesValidation="false" />
                </div>
            </asp:PlaceHolder>
        </header>

        <asp:Literal ID="litSetMsg" runat="server" />

        <div class="grade-chips" role="navigation" aria-label="Chọn lớp">
            <asp:Literal ID="litChips" runat="server" />
        </div>

        <div class="list-tools">
            <asp:Literal ID="litSort" runat="server" />
            <span class="muted list-tools__info"><asp:Literal ID="litRange" runat="server" /></span>
        </div>

        <asp:Literal ID="litGrid" runat="server" />
        <asp:Literal ID="litPager" runat="server" />
    </asp:PlaceHolder>

    <asp:PlaceHolder ID="phNotFound" runat="server" Visible="false">
        <div class="empty">
            <img class="owl" src="<%= ResolveUrl("~/Layout/img/cu-bong.svg") %>" alt="" />
            <h3>Không tìm thấy danh mục này</h3>
            <p>Có thể danh mục đã bị ẩn hoặc đường dẫn bị sai.</p>
            <a class="btn btn--primary" href="<%= ResolveUrl("~/") %>">Về trang chủ</a>
        </div>
    </asp:PlaceHolder>

</asp:Content>
