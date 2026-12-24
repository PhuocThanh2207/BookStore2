<%@ Page Title="Chi tiết đơn hàng – Nhà Sách SGK" Language="C#" MasterPageFile="~/Layout/Site.master" AutoEventWireup="true" CodeFile="OrderDetail.aspx.cs" Inherits="OrderDetailPage" %>
<%-- Chi tiet don (R11): thanh tien trinh 6 buoc, huy khi con "Cho xac nhan", in hoa don. --%>

<asp:Content ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="<%= Format.Asset("~/Layout/Catalog.css") %>" />
    <link rel="stylesheet" href="<%= Format.Asset("~/Layout/Orders.css") %>" />
</asp:Content>

<asp:Content ContentPlaceHolderID="main" runat="server">
    <asp:PlaceHolder ID="phFound" runat="server">
        <nav class="crumbs" aria-label="Vị trí">
            <a href="<%= ResolveUrl("~/") %>">Trang chủ</a><a href="<%= ResolveUrl("~/Orders.aspx") %>">Đơn hàng của tôi</a><span aria-current="page">Đơn #<%= O.Id %></span>
        </nav>

        <asp:Literal ID="litMsg" runat="server" />

        <header class="order-head">
            <div>
                <h1>Đơn #<%= O.Id %> <span class="chip status--<%= O.Status %>"><%: O.StatusName %></span></h1>
                <p class="muted">Đặt lúc <%= O.CreatedAt.ToString("HH:mm, dd/MM/yyyy") %> · <%: O.PaymentMethodName %> · <%: O.PaymentStatusName %></p>
            </div>
            <div class="order-head__actions">
                <a class="btn btn--secondary btn--sm" href="<%= Html.Query("~/Invoice.aspx", "id", O.Id) %>" target="_blank" rel="noopener">Xem / in hóa đơn</a>
                <asp:Button ID="btnPay" runat="server" CssClass="btn btn--cta btn--sm" Text="Thanh toán chuyển khoản (QR)" OnClick="btnPay_Click" CausesValidation="false" />
                <asp:HiddenField ID="hfCancelReason" runat="server" />
                <asp:Button ID="btnCancel" runat="server" CssClass="btn btn--danger btn--sm" Text="Hủy đơn" OnClick="btnCancel_Click" CausesValidation="false"
                    OnClientClick="var r = prompt('Lý do hủy đơn (không bắt buộc):', ''); if (r === null) return false; document.getElementById(this.id.replace('btnCancel','hfCancelReason')).value = r; return true;" />
            </div>
        </header>

        <div class="card order-progress">
            <asp:Literal ID="litSteps" runat="server" />
        </div>

        <div class="order-detail">
            <section class="card">
                <h2>Sách trong đơn</h2>
                <ul class="mini-lines mini-lines--lg">
                    <asp:Repeater ID="rptLines" runat="server">
                        <ItemTemplate>
                            <li>
                                <img src="<%#: ResolveUrl(Format.CoverUrl(Eval("Image"))) %>" alt="" loading="lazy" />
                                <span class="mini-lines__title"><a href="<%# Html.Query("~/ViewBook.aspx", "id", Eval("BookId")) %>"><%#: Eval("Title") %></a><br />
                                    <span class="muted"><%#: Format.Money(Eval("UnitPrice")) %> × <%# Eval("Quantity") %></span></span>
                                <span class="mini-lines__price"><%#: Format.Money(Eval("LineTotal")) %></span>
                            </li>
                        </ItemTemplate>
                    </asp:Repeater>
                </ul>
                <dl class="sum-table">
                    <dt>Tạm tính (<%= O.TotalQuantity %> cuốn)</dt><dd><%: Format.Money(O.Total) %></dd>
                    <dt>Phí giao hàng</dt><dd class="text-success">Miễn phí</dd>
                    <dt class="sum-table__grand">Tổng cộng</dt><dd class="sum-table__grand price price--lg"><%: Format.Money(O.Total) %></dd>
                </dl>
            </section>

            <aside class="card order-ship">
                <asp:PlaceHolder ID="phReview" runat="server" Visible="false">
                    <h2>Đánh giá đơn hàng</h2>
                    <asp:Panel ID="pnlReviewForm" runat="server" DefaultButton="btnReview">
                        <fieldset class="star-input">
                            <legend class="field__label">Bạn hài lòng mấy sao?</legend>
                            <asp:RadioButtonList ID="rblStars" runat="server" RepeatLayout="Flow" RepeatDirection="Horizontal" CssClass="star-input__list">
                                <asp:ListItem Value="5" Selected="True">5★</asp:ListItem>
                                <asp:ListItem Value="4">4★</asp:ListItem>
                                <asp:ListItem Value="3">3★</asp:ListItem>
                                <asp:ListItem Value="2">2★</asp:ListItem>
                                <asp:ListItem Value="1">1★</asp:ListItem>
                            </asp:RadioButtonList>
                        </fieldset>
                        <div class="field">
                            <label class="field__label" for="<%= txtReview.ClientID %>">Nhận xét (không bắt buộc)</label>
                            <asp:TextBox ID="txtReview" runat="server" CssClass="textarea" TextMode="MultiLine" Rows="3" MaxLength="1000" ValidateRequestMode="Disabled"
                                placeholder="Sách có đúng, đẹp không? Giao hàng thế nào?" />
                        </div>
                        <asp:Button ID="btnReview" runat="server" CssClass="btn btn--cta btn--block" Text="Gửi đánh giá" OnClick="btnReview_Click" CausesValidation="false" />
                    </asp:Panel>
                    <hr style="border:0;border-top:1px dashed var(--c-line);margin:var(--sp-5) 0" />
                </asp:PlaceHolder>
                <% if (O.Review != null) { %>
                    <h2>Đánh giá của bạn</h2>
                    <p><span class="stars" style="--v:<%= O.Review.Stars %>" aria-label="<%= O.Review.Stars %> trên 5 sao"></span> <b><%= O.Review.Stars %>/5</b><br />
                       <span class="muted"><%: O.Review.Content ?? "" %></span></p>
                    <% if (!string.IsNullOrEmpty(O.Review.AdminReply)) { %>
                        <div class="alert alert--info" style="margin-top:var(--sp-2)"><b>Phản hồi từ cửa hàng:</b> <%: O.Review.AdminReply %></div>
                    <% } %>
                    <hr style="border:0;border-top:1px dashed var(--c-line);margin:var(--sp-5) 0" />
                <% } %>
                <% if (O.Status == 5 && !string.IsNullOrEmpty(O.CancelReason)) { %>
                    <div class="alert alert--warning" style="margin-bottom:var(--sp-4)"><b>Lý do hủy đơn:</b> <%: O.CancelReason %></div>
                <% } %>
                <h2>Giao tới</h2>
                <p><b><%: O.RecipientName %></b><br /><%: O.Phone %><br /><%: O.Address %></p>
                <% if (!string.IsNullOrEmpty(O.Note)) { %>
                    <h3>Ghi chú</h3><p class="muted"><%: O.Note %></p>
                <% } %>
                <a class="cart__more" href="<%= ResolveUrl("~/Orders.aspx") %>">← Tất cả đơn hàng</a>
            </aside>
        </div>
    </asp:PlaceHolder>

    <asp:PlaceHolder ID="phNotFound" runat="server" Visible="false">
        <div class="empty">
            <img class="owl" src="<%= ResolveUrl("~/Layout/img/cu-bong.svg") %>" alt="" />
            <h3>Không tìm thấy đơn hàng</h3>
            <p>Đơn không tồn tại hoặc không thuộc tài khoản của bạn.</p>
            <a class="btn btn--primary" href="<%= ResolveUrl("~/Orders.aspx") %>">Đơn hàng của tôi</a>
        </div>
    </asp:PlaceHolder>
</asp:Content>
