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
                <h1>Đơn #<%= O.Id %> <span class="chip status--<%= O.Status %>"><%: O.StatusName %></span><% if (O.IsCancelRequested) { %> <span class="pill pill--bad" style="font-size:var(--fs-xs);vertical-align:middle">Chờ duyệt hủy</span><% } %></h1>
                <p class="muted">Đặt lúc <%= O.CreatedAt.ToString("HH:mm, dd/MM/yyyy") %> · <%: O.PaymentMethodName %> · <%: O.PaymentStatusName %></p>
            </div>
            <div class="order-head__actions">
                <a class="btn btn--secondary btn--sm" href="<%= Html.Query("~/Invoice.aspx", "id", O.Id) %>" target="_blank" rel="noopener">Xem / in hóa đơn</a>
                <asp:Button ID="btnPay" runat="server" CssClass="btn btn--cta btn--sm" Text="Thanh toán chuyển khoản (QR)" OnClick="btnPay_Click" CausesValidation="false" />
                <asp:PlaceHolder ID="phCancelBtn" runat="server">
                    <button type="button" class="btn btn--danger btn--sm" onclick="openCancelModal()">Yêu cầu hủy đơn</button>
                </asp:PlaceHolder>
                <asp:Button ID="btnWithdrawCancel" runat="server" Visible="false" CssClass="btn btn--secondary btn--sm" Text="Rút lại yêu cầu hủy"
                    OnClick="btnWithdrawCancel_Click" CausesValidation="false"
                    OnClientClick="return confirm('Bạn muốn rút lại yêu cầu hủy và tiếp tục giữ đơn hàng này?');" />
            </div>
        </header>

        <% if (O.IsCancelRequested) { %>
            <div class="alert alert--warning form-alert" role="status">
                <b>Đang chờ cửa hàng xác nhận hủy đơn.</b> Lý do bạn đã chọn: <i><%: O.CancelReason %></i>. Đơn hàng sẽ chính thức hủy sau khi quản trị viên xác nhận.
            </div>
        <% } %>

        <asp:PlaceHolder ID="phCancelModal" runat="server">
            <div id="cancelModal" style="display:none;position:fixed;inset:0;z-index:1000;background:rgba(15,23,42,.45);place-items:center;padding:16px">
                <div class="card" style="width:min(94vw,460px);display:grid;gap:12px">
                    <h2 style="margin:0;font-size:var(--fs-lg)">Chọn lý do hủy đơn #<%= O.Id %></h2>
                    <% if (O.CanPayOnline) { %>
                        <p class="alert alert--warning" style="margin:0;font-size:var(--fs-sm)">Nếu bạn đã chuyển khoản thì <b>đừng hủy</b>, hãy chờ cửa hàng xác nhận nhé.</p>
                    <% } %>
                    <p class="muted" style="margin:0;font-size:var(--fs-sm)">Vui lòng chọn 1 lý do bên dưới (bắt buộc):</p>
                    <div id="cancelChoices" style="display:grid;gap:8px;font-size:var(--fs-sm)">
                        <label style="display:flex;align-items:center;gap:8px;cursor:pointer"><input type="radio" name="cancelOpt" value="Muốn thay đổi địa chỉ / số điện thoại nhận hàng" /> Muốn thay đổi địa chỉ / số điện thoại nhận hàng</label>
                        <label style="display:flex;align-items:center;gap:8px;cursor:pointer"><input type="radio" name="cancelOpt" value="Muốn thay đổi sách hoặc số lượng trong đơn" /> Muốn thay đổi sách hoặc số lượng trong đơn</label>
                        <label style="display:flex;align-items:center;gap:8px;cursor:pointer"><input type="radio" name="cancelOpt" value="Đặt nhầm lớp / nhầm bộ sách" /> Đặt nhầm lớp / nhầm bộ sách</label>
                        <label style="display:flex;align-items:center;gap:8px;cursor:pointer"><input type="radio" name="cancelOpt" value="__other__" /> Lý do khác</label>
                    </div>
                    <input id="txtOtherReason" type="text" class="input" maxlength="250" placeholder="Nhập lý do khác…" style="display:none" />
                    <p id="cancelErr" class="field__error" style="display:none;margin:0"></p>
                    <asp:HiddenField ID="hfCancelReason" runat="server" />
                    <div style="display:flex;justify-content:flex-end;gap:8px;padding-top:4px">
                        <button type="button" class="btn btn--secondary btn--sm" onclick="closeCancelModal()">Đóng</button>
                        <asp:Button ID="btnCancel" runat="server" CssClass="btn btn--danger btn--sm" Text="Gửi yêu cầu hủy" OnClick="btnCancel_Click" CausesValidation="false"
                            OnClientClick="return submitCancelModal();" />
                    </div>
                </div>
            </div>
            <script>
                function openCancelModal() {
                    var m = document.getElementById('cancelModal');
                    if (m) m.style.display = 'grid';
                }
                function closeCancelModal() {
                    var m = document.getElementById('cancelModal');
                    if (m) m.style.display = 'none';
                }
                document.addEventListener('change', function (e) {
                    if (e.target && e.target.name === 'cancelOpt') {
                        var other = document.getElementById('txtOtherReason');
                        if (other) other.style.display = e.target.value === '__other__' ? 'block' : 'none';
                        var err = document.getElementById('cancelErr');
                        if (err) err.style.display = 'none';
                    }
                });
                function submitCancelModal() {
                    var sel = document.querySelector('input[name="cancelOpt"]:checked');
                    var err = document.getElementById('cancelErr');
                    if (!sel) {
                        err.textContent = 'Vui lòng chọn lý do hủy đơn.';
                        err.style.display = 'block';
                        return false;
                    }
                    var val = sel.value;
                    if (val === '__other__') {
                        val = (document.getElementById('txtOtherReason').value || '').trim();
                        if (!val) {
                            err.textContent = 'Vui lòng nhập cụ thể lý do hủy đơn.';
                            err.style.display = 'block';
                            return false;
                        }
                    }
                    document.getElementById('<%= hfCancelReason.ClientID %>').value = val;
                    return true;
                }
            </script>
        </asp:PlaceHolder>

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
