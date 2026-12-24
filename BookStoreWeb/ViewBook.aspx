<%@ Page Title="Chi tiết sách" Language="C#" MasterPageFile="~/Layout/Site.master" AutoEventWireup="true" CodeFile="ViewBook.aspx.cs" Inherits="ViewBookPage" %>
<%-- Chi tiet sach: ViewBook.aspx?id=12 --%>

<asp:Content ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="<%= Format.Asset("~/Layout/Catalog.css") %>" />
</asp:Content>

<asp:Content ContentPlaceHolderID="main" runat="server">

    <asp:PlaceHolder ID="phFound" runat="server">
        <nav class="crumbs" aria-label="Vị trí">
            <a href="<%= ResolveUrl("~/") %>">Trang chủ</a>
            <a href="<%= Html.Query("~/BookLists.aspx", "id", Book.LevelId) %>"><%: Book.LevelName %></a>
            <a href="<%= Html.Query("~/BookLists.aspx", "id", Book.CategoryId) %>"><%: Book.CategoryName %></a>
            <span aria-current="page"><%: Book.Title %></span>
        </nav>

        <article class="detail">
            <div class="detail__media">
                <div class="book3d book3d--lg"><div class="book3d__cover">
                    <img src="<%: ResolveUrl(Format.CoverUrl(Book.Image)) %>" alt="Bìa sách <%: Book.Title %>" />
                </div></div>
            </div>

            <div class="detail__info">
                <div class="detail__chips">
                    <span class="chip chip--<%= Book.LevelCode %>"><%: Book.CategoryName %></span>
                    <span class="muted"><%= Book.Views %> lượt xem</span>
                </div>
                <h1><%: Book.Title %></h1>
                <p class="rating-line">
                    <% if (Rating.Count > 0) { %>
                        <span class="stars" style="--v:<%= Rating.Average.ToString(System.Globalization.CultureInfo.InvariantCulture) %>" aria-label="<%= Rating.Average %> trên 5 sao"></span>
                        <b><%= Rating.Average.ToString("0.0") %></b> <span class="muted">(<%= Rating.Count %> đánh giá từ đơn đã giao)</span>
                    <% } else { %><span class="muted">Chưa có đánh giá</span><% } %>
                </p>

                <dl class="detail__facts">
                    <dt>Tác giả</dt><dd><%: Book.Author ?? "—" %></dd>
                    <dt>Nhà xuất bản</dt><dd><%: Book.Publisher ?? "—" %></dd>
                    <dt>Mã sách</dt><dd>#<%= Book.Id %></dd>
                </dl>

                <div class="detail__buy card">
                    <div class="detail__price"><span class="price price--xl"><%: Format.Money(Book.Price) %></span>
                        <span class="stock stock--<%= StockClass %>"><%: StockText %></span></div>

                    <asp:Panel ID="pnlBuy" runat="server" CssClass="detail__form" DefaultButton="btnAdd">
                        <label class="field__label" for="<%= txtQty.ClientID %>">Số lượng</label>
                        <div class="qty">
                            <button type="button" class="qty__btn" data-step="-1" aria-label="Bớt 1">−</button>
                            <asp:TextBox ID="txtQty" runat="server" Text="1" CssClass="input qty__input" TextMode="Number" min="1" max="999" />
                            <button type="button" class="qty__btn" data-step="1" aria-label="Thêm 1">+</button>
                        </div>
                        <asp:Button ID="btnAdd" runat="server" Text="Thêm vào giỏ" CssClass="btn btn--cta btn--lg" OnClick="btnAdd_Click" />
                        <asp:Button ID="btnWishlist" runat="server" Text="♡ Yêu thích" CssClass="btn btn--secondary btn--lg" OnClick="btnWishlist_Click" CausesValidation="false" Visible="false" />
                    </asp:Panel>
                    <asp:Literal ID="litQtyError" runat="server" />

                    <ul class="detail__perks">
                        <li>Giao tận nhà trong 2 – 3 ngày</li>
                        <li>Trả tiền khi nhận hàng hoặc chuyển khoản mã QR</li>
                    </ul>
                </div>

                <p class="detail__summary"><%: Book.Summary %></p>
            </div>
        </article>

        <section class="section">
            <div class="section__head"><div><h2>Nội dung sách</h2></div></div>
            <%-- HTML do quan tri vien soan (trinh soan thao o trang quan tri) --%>
            <div class="card prose"><%= Book.ContentHtml %></div>
        </section>

        <% if (Rating.Recent.Count > 0) { %>
        <section class="section">
            <div class="section__head"><div><h2>Đánh giá</h2></div></div>
            <div class="reviews">
                <% foreach (var rv in Rating.Recent) { %>
                    <figure class="card review">
                        <span class="stars" style="--v:<%= rv.Stars %>" aria-label="<%= rv.Stars %> trên 5 sao"></span>
                        <blockquote><%: rv.Content %></blockquote>
                        <figcaption class="muted"><%: rv.Username %> · <%= rv.CreatedAt.ToString("dd/MM/yyyy") %></figcaption>
                        <% if (!string.IsNullOrEmpty(rv.AdminReply)) { %>
                            <div style="margin-top:8px;padding:8px 10px;border-left:3px solid var(--c-primary);background:var(--c-paper);font-size:var(--fs-sm)">
                                <b>Phản hồi từ Nhà Sách SGK:</b> <%: rv.AdminReply %>
                            </div>
                        <% } %>
                    </figure>
                <% } %>
            </div>
        </section>
        <% } %>

        <asp:PlaceHolder ID="phRelated" runat="server">
            <section class="section">
                <div class="section__head">
                    <div><h2>Có thể bạn cần thêm</h2></div>
                    <a class="btn btn--ghost btn--sm" href="<%= Html.Query("~/BookLists.aspx", "id", Book.CategoryId) %>">Xem cả lớp</a>
                </div>
                <asp:Literal ID="litRelated" runat="server" />
            </section>
        </asp:PlaceHolder>
    </asp:PlaceHolder>

    <asp:PlaceHolder ID="phNotFound" runat="server" Visible="false">
        <div class="empty">
            <img class="owl" src="<%= ResolveUrl("~/Layout/img/cu-bong.svg") %>" alt="" />
            <h3><asp:Literal ID="litNotFound" runat="server" /></h3>
            <p>Bạn thử tìm sách khác nhé.</p>
            <a class="btn btn--primary" href="<%= ResolveUrl("~/") %>">Về trang chủ</a>
        </div>
    </asp:PlaceHolder>

</asp:Content>

<asp:Content ContentPlaceHolderID="scripts" runat="server">
<script>
    // Nut − / + cho o so luong (khong co JS van nhap tay duoc)
    document.querySelectorAll('.qty').forEach(function (box) {
        var input = box.querySelector('input');
        box.querySelectorAll('.qty__btn').forEach(function (btn) {
            btn.addEventListener('click', function () {
                var v = (parseInt(input.value, 10) || 1) + parseInt(btn.dataset.step, 10);
                input.value = Math.min(parseInt(input.max, 10) || 999, Math.max(1, v));
            });
        });
    });
</script>
</asp:Content>
