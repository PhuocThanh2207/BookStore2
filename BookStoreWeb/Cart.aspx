<%@ Page Title="Giỏ hàng – Nhà Sách SGK" Language="C#" MasterPageFile="~/Layout/Site.master" AutoEventWireup="true" CodeFile="Cart.aspx.cs" Inherits="CartPage" %>
<%-- Gio hang (R5): khach vang lai luu Session, da dang nhap luu bang Carts.
     Sua so luong / xoa dong bang postback (chay ca khi tat JavaScript). --%>

<asp:Content ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="<%= Format.Asset("~/Layout/Catalog.css") %>" />
    <link rel="stylesheet" href="<%= Format.Asset("~/Layout/Cart.css") %>" />
</asp:Content>

<asp:Content ContentPlaceHolderID="main" runat="server">
    <nav class="crumbs" aria-label="Vị trí">
        <a href="<%= ResolveUrl("~/") %>">Trang chủ</a><span aria-current="page">Giỏ hàng</span>
    </nav>

    <h1 class="cart-title">Giỏ hàng <asp:Literal ID="litTitleCount" runat="server" /></h1>
    <asp:Literal ID="litMsg" runat="server" />

    <asp:PlaceHolder ID="phCart" runat="server">
        <div class="cart">
            <div class="card cart__lines">
                <asp:Repeater ID="rptLines" runat="server" OnItemCommand="rptLines_ItemCommand">
                    <ItemTemplate>
                        <div class="cart-line<%# (bool)Eval("IsAvailable") ? "" : " is-out" %>">
                            <a class="cart-line__cover" href="<%# Html.Query("~/ViewBook.aspx", "id", Eval("BookId")) %>">
                                <img src="<%#: ResolveUrl(Format.CoverUrl(Eval("Image"))) %>" alt="" loading="lazy" />
                            </a>
                            <div class="cart-line__info">
                                <span class="chip chip--<%#: Eval("LevelCode") %>"><%#: Eval("CategoryName") %></span>
                                <a class="cart-line__title" href="<%# Html.Query("~/ViewBook.aspx", "id", Eval("BookId")) %>"><%#: Eval("Title") %></a>
                                <span class="muted"><%#: Format.Money(Eval("Price")) %> / cuốn</span>
                                <%# StockNote((int)Eval("Stock"), (int)Eval("Quantity")) %>
                            </div>
                            <div class="cart-line__qty">
                                <asp:HiddenField ID="hfBook" runat="server" Value='<%# Eval("BookId") %>' />
                                <asp:HiddenField ID="hfOld" runat="server" Value='<%# Eval("Quantity") %>' />
                                <div class="qty">
                                    <button type="button" class="qty__btn" data-step="-1" aria-label="Bớt 1">−</button>
                                    <asp:TextBox ID="txtQty" runat="server" CssClass="input qty__input" TextMode="Number" Text='<%# Eval("Quantity") %>'
                                        min="1" max='<%# Math.Max(1, (int)Eval("MaxQuantity")) %>' aria-label="Số lượng" Enabled='<%# (bool)Eval("IsAvailable") %>' />
                                    <button type="button" class="qty__btn" data-step="1" aria-label="Thêm 1">+</button>
                                </div>
                            </div>
                            <strong class="cart-line__total price"><%#: Format.Money(Eval("LineTotal")) %></strong>
                            <asp:LinkButton runat="server" CssClass="cart-line__remove" CommandName="remove" CommandArgument='<%# Eval("BookId") %>'
                                CausesValidation="false" ToolTip="Bỏ khỏi giỏ" aria-label="Bỏ khỏi giỏ">✕</asp:LinkButton>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>

                <div class="cart__tools">
                    <asp:LinkButton ID="btnClear" runat="server" CssClass="btn btn--ghost btn--sm" OnClick="btnClear_Click" CausesValidation="false"
                        OnClientClick="return confirm('Bỏ hết sách trong giỏ?');">Xóa hết giỏ</asp:LinkButton>
                    <asp:Button ID="btnUpdate" runat="server" CssClass="btn btn--secondary btn--sm" Text="Cập nhật số lượng" OnClick="btnUpdate_Click" CausesValidation="false" />
                </div>
            </div>

            <aside class="card cart__sum">
                <h2>Tóm tắt đơn</h2>
                <dl>
                    <dt>Tạm tính (<%= Data.TotalQuantity %> cuốn)</dt><dd><%: Format.Money(Data.Subtotal) %></dd>
                    <dt>Phí giao hàng</dt><dd class="cart__free">Miễn phí</dd>
                    <dt class="cart__grand">Tổng cộng</dt><dd class="cart__grand price price--lg"><%: Format.Money(Data.Subtotal) %></dd>
                </dl>
                <% if (Data.HasUnavailable) { %>
                    <p class="alert alert--warning">Giỏ có sách đã hết hàng. Bạn bỏ sách đó ra để đặt hàng nhé.</p>
                    <span class="btn btn--cta btn--lg btn--block is-disabled" aria-disabled="true">Đặt hàng</span>
                <% } else { %>
                    <a class="btn btn--cta btn--lg btn--block" href="<%= CheckoutUrl %>">Đặt hàng</a>
                <% } %>
                <% if (CurrentUser == null) { %>
                    <p class="muted cart__hint">Bạn cần <a href="<%= ResolveUrl("~/Login.aspx?returnUrl=%2fCart.aspx") %>">đăng nhập</a> để đặt hàng. Giỏ hiện tại sẽ được giữ lại.</p>
                <% } %>
                <a class="cart__more" href="<%= ResolveUrl("~/#bo-sach") %>">← Chọn thêm sách</a>
            </aside>
        </div>
    </asp:PlaceHolder>

    <asp:PlaceHolder ID="phEmpty" runat="server" Visible="false">
        <div class="empty">
            <img class="owl" src="<%= ResolveUrl("~/Layout/img/cu-bong.svg") %>" alt="" />
            <h3>Giỏ hàng đang trống</h3>
            <p>Chọn lớp của con để thêm trọn bộ sách chỉ với 1 nút bấm.</p>
            <a class="btn btn--cta" href="<%= ResolveUrl("~/#bo-sach") %>">Chọn bộ sách theo lớp</a>
        </div>
    </asp:PlaceHolder>
</asp:Content>

<asp:Content ContentPlaceHolderID="scripts" runat="server">
<script>
    // Nut − / + doi so luong; doi xong tu bam "Cap nhat" sau 0,6 giay
    (function () {
        var update = document.getElementById('<%= btnUpdate.ClientID %>'), timer;
        document.querySelectorAll('.qty').forEach(function (box) {
            var input = box.querySelector('input');
            if (!input || input.disabled) return;
            function changed() { clearTimeout(timer); timer = setTimeout(function () { update && update.click(); }, 600); }
            box.querySelectorAll('.qty__btn').forEach(function (btn) {
                btn.addEventListener('click', function () {
                    var v = (parseInt(input.value, 10) || 1) + parseInt(btn.getAttribute('data-step'), 10);
                    input.value = Math.min(parseInt(input.max, 10) || 999, Math.max(1, v));
                    changed();
                });
            });
            input.addEventListener('change', changed);
        });
    })();
</script>
</asp:Content>
