<%@ Page Title="Sách yêu thích – Nhà Sách SGK" Language="C#" MasterPageFile="~/Layout/Site.master" AutoEventWireup="true" CodeFile="Wishlist.aspx.cs" Inherits="WishlistPage" %>

<asp:Content ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="<%= Format.Asset("~/Layout/Catalog.css") %>" />
</asp:Content>

<asp:Content ContentPlaceHolderID="main" runat="server">
    <nav class="crumbs" aria-label="Vị trí">
        <a href="<%= ResolveUrl("~/") %>">Trang chủ</a><span aria-current="page">Sách yêu thích</span>
    </nav>

    <header class="page-head">
        <div>
            <span class="chip chip--tk">Yêu thích</span>
            <h1>Danh sách sách yêu thích (<%= Total %>)</h1>
            <p class="muted">Lưu lại những cuốn SGK, truyện tranh hoặc sách tham khảo bạn muốn mua sau.</p>
        </div>
    </header>

    <asp:Literal ID="litMsg" runat="server" />

    <asp:PlaceHolder ID="phList" runat="server">
        <div class="grid-books">
            <asp:Repeater ID="rptBooks" runat="server" OnItemCommand="rptBooks_ItemCommand">
                <ItemTemplate>
                    <article class="book-card">
                        <a class="book-card__cover" href="<%# Html.Query("~/ViewBook.aspx", "id", Eval("Id")) %>">
                            <img src="<%#: ResolveUrl(Format.CoverUrl(Eval("Image"))) %>" alt="<%#: Eval("Title") %>" loading="lazy" />
                        </a>
                        <div class="book-card__body">
                            <span class="chip chip--<%#: Eval("LevelCode") %>"><%#: Eval("CategoryName") %></span>
                            <h3 class="book-card__title"><a href="<%# Html.Query("~/ViewBook.aspx", "id", Eval("Id")) %>"><%#: Eval("Title") %></a></h3>
                            <div class="book-card__foot">
                                <span class="price"><%#: Format.Money(Eval("Price")) %></span>
                                <div style="display:flex;gap:4px">
                                    <asp:LinkButton runat="server" CssClass="btn btn--primary btn--sm" CommandName="cart" CommandArgument='<%# Eval("Id") %>' CausesValidation="false">+ Giỏ</asp:LinkButton>
                                    <asp:LinkButton runat="server" CssClass="btn btn--ghost btn--sm" CommandName="remove" CommandArgument='<%# Eval("Id") %>' CausesValidation="false" title="Bỏ yêu thích">✕</asp:LinkButton>
                                </div>
                            </div>
                        </div>
                    </article>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </asp:PlaceHolder>

    <asp:PlaceHolder ID="phEmpty" runat="server" Visible="false">
        <div class="empty">
            <img class="owl" src="<%= ResolveUrl("~/Layout/img/cu-bong.svg") %>" alt="" />
            <h3>Chưa có cuốn sách yêu thích nào</h3>
            <p>Bấm nút <b>♡ Yêu thích</b> ở trang chi tiết sách để lưu lại mua sau nhé.</p>
            <a class="btn btn--primary" href="<%= ResolveUrl("~/") %>">Khám phá sách ngay</a>
        </div>
    </asp:PlaceHolder>
</asp:Content>
