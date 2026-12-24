<%@ Page Title="Tìm kiếm" Language="C#" MasterPageFile="~/Layout/Site.master" AutoEventWireup="true" CodeFile="Search.aspx.cs" Inherits="SearchPage" %>
<%-- Tim kiem: Search.aspx?q=toan 6&sort=gia-tang&page=2 (khong phan biet dau) --%>

<asp:Content ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="<%= Format.Asset("~/Layout/Catalog.css") %>" />
</asp:Content>

<asp:Content ContentPlaceHolderID="main" runat="server">
    <nav class="crumbs" aria-label="Vị trí">
        <a href="<%= ResolveUrl("~/") %>">Trang chủ</a><span aria-current="page">Tìm kiếm</span>
    </nav>

    <header class="page-head">
        <div>
            <span class="chip chip--tk">Tìm kiếm</span>
            <h1><asp:Literal ID="litHeading" runat="server" /></h1>
            <p class="muted">Gõ không dấu cũng được, ví dụ <a href="<%= Html.Query("~/Search.aspx", "q", "toan 6") %>">toan 6</a>,
                <a href="<%= Html.Query("~/Search.aspx", "q", "co tich") %>">co tich</a>,
                <a href="<%= Html.Query("~/Search.aspx", "q", "giai bai tap") %>">giai bai tap</a>.</p>
        </div>
    </header>

    <asp:Panel ID="pnlFilter" runat="server" CssClass="card search-filter" DefaultButton="btnFilter">
        <div class="field grow">
            <label class="field__label" for="<%= txtQ.ClientID %>">Từ khóa</label>
            <asp:TextBox ID="txtQ" runat="server" CssClass="input" MaxLength="100" placeholder="Tên sách, môn, lớp…" />
        </div>
        <div class="field">
            <label class="field__label" for="<%= ddlGrade.ClientID %>">Lớp</label>
            <asp:DropDownList ID="ddlGrade" runat="server" CssClass="select" />
        </div>
        <div class="field price-field">
            <label class="field__label" for="<%= txtMin.ClientID %>">Giá từ (đ)</label>
            <asp:TextBox ID="txtMin" runat="server" CssClass="input" TextMode="Number" min="0" step="1000" />
        </div>
        <div class="field price-field">
            <label class="field__label" for="<%= txtMax.ClientID %>">đến (đ)</label>
            <asp:TextBox ID="txtMax" runat="server" CssClass="input" TextMode="Number" min="0" step="1000" />
        </div>
        <div class="field" style="align-self:center">
            <label style="display:flex;align-items:center;gap:6px;font-size:var(--fs-sm);white-space:nowrap;cursor:pointer">
                <asp:CheckBox ID="chkInStock" runat="server" />
                <span>Chỉ còn hàng</span>
            </label>
        </div>
        <asp:Button ID="btnFilter" runat="server" CssClass="btn btn--primary" Text="Lọc" OnClick="btnFilter_Click" CausesValidation="false" />
    </asp:Panel>

    <asp:PlaceHolder ID="phResults" runat="server">
        <div class="list-tools">
            <asp:Literal ID="litSort" runat="server" />
            <span class="muted list-tools__info"><asp:Literal ID="litRange" runat="server" /></span>
        </div>
        <asp:Literal ID="litGrid" runat="server" />
        <asp:Literal ID="litPager" runat="server" />
    </asp:PlaceHolder>

    <asp:PlaceHolder ID="phEmpty" runat="server" Visible="false">
        <div class="empty">
            <img class="owl" src="<%= ResolveUrl("~/Layout/img/cu-bong.svg") %>" alt="" />
            <h3><asp:Literal ID="litEmptyTitle" runat="server" /></h3>
            <p>Bạn thử từ khóa ngắn hơn, hoặc chọn theo lớp:</p>
            <div class="grade-chips grade-chips--center"><asp:Literal ID="litGrades" runat="server" /></div>
        </div>
    </asp:PlaceHolder>
</asp:Content>
