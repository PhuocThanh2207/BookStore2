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

        <asp:PlaceHolder ID="phSetPicker" runat="server" Visible="false">
            <details class="card" style="margin-bottom:var(--sp-5)">
                <summary style="cursor:pointer;font-weight:var(--fw-semi);color:var(--c-primary)">Tùy chọn cuốn trong bộ (bỏ bớt cuốn đã có sẵn)</summary>
                <div style="margin-top:var(--sp-3);display:grid;gap:var(--sp-2)">
                    <asp:Repeater ID="rptSetPicker" runat="server">
                        <ItemTemplate>
                            <label style="display:flex;align-items:center;justify-content:space-between;gap:var(--sp-3);padding:6px 10px;border:1px solid var(--c-line);border-radius:var(--r-md);background:var(--c-paper);cursor:pointer">
                                <span style="display:flex;align-items:center;gap:8px">
                                    <input type="checkbox" name="pickBook" value="<%# Eval("Id") %>" data-price="<%# Eval("Price") %>" <%# ((int)Eval("Stock")) > 0 ? "checked" : "disabled" %> onchange="recalcSetPick()" />
                                    <span><%#: Eval("Title") %><%# ((int)Eval("Stock")) <= 0 ? " <span class=\"muted\">(Hết hàng)</span>" : "" %></span>
                                </span>
                                <b class="price"><%#: Format.Money(Eval("Price")) %></b>
                            </label>
                        </ItemTemplate>
                    </asp:Repeater>
                    <div style="display:flex;flex-wrap:wrap;align-items:center;justify-content:space-between;gap:var(--sp-3);padding-top:var(--sp-2)">
                        <span class="muted">Đã chọn <b id="pickCount">0</b> cuốn · Tổng <b class="price" id="pickTotal">0đ</b></span>
                        <asp:Button ID="btnAddSelected" runat="server" CssClass="btn btn--primary" Text="Thêm các cuốn đã chọn vào giỏ" OnClick="btnAddSelected_Click" CausesValidation="false" />
                    </div>
                </div>
            </details>
            <script>
                function recalcSetPick() {
                    var boxes = document.querySelectorAll('input[name="pickBook"]:checked');
                    var total = 0;
                    for (var i = 0; i < boxes.length; i++) total += Number(boxes[i].getAttribute('data-price') || 0);
                    var c = document.getElementById('pickCount'), t = document.getElementById('pickTotal');
                    if (c) c.textContent = boxes.length;
                    if (t) t.textContent = total.toLocaleString('vi-VN') + 'đ';
                }
                document.addEventListener('DOMContentLoaded', recalcSetPick);
            </script>
        </asp:PlaceHolder>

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
