<%@ Page Title="Chuyển khoản – Nhà Sách SGK" Language="C#" MasterPageFile="~/Layout/Site.master" AutoEventWireup="true" CodeFile="TransferPay.aspx.cs" Inherits="TransferPayPage" %>
<%-- Thanh toan truc tuyen: ma VietQR dien san so tien + noi dung. Trang tu chuyen khi cua hang xac nhan da nhan tien. --%>

<asp:Content ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="<%= Format.Asset("~/Layout/Catalog.css") %>" />
    <link rel="stylesheet" href="<%= Format.Asset("~/Layout/Orders.css") %>" />
</asp:Content>

<asp:Content ContentPlaceHolderID="main" runat="server">
    <asp:PlaceHolder ID="phPay" runat="server">
        <nav class="crumbs" aria-label="Vị trí">
            <a href="<%= ResolveUrl("~/") %>">Trang chủ</a><a href="<%= ResolveUrl("~/Orders.aspx") %>">Đơn hàng của tôi</a><span aria-current="page">Thanh toán đơn #<%= O.Id %></span>
        </nav>
        <asp:Literal ID="litMsg" runat="server" />

        <section class="card qr-pay">
            <% if (BankTransfer.IsConfigured) { %>
            <div class="qr-pay__code">
                <img src="<%= ResolveUrl(Format.Asset("~/Layout/img/qr-thanh-toan.png")) %>" width="280" height="280"
                     style="border:1px solid var(--c-line);border-radius:10px;background:#fff;padding:6px"
                     alt="Mã QR chuyển khoản <%: Format.Money(O.Total) %>, nội dung <%: BankTransfer.Memo(O.Id) %>"
                     onerror="this.hidden = true; document.getElementById('qrErr').hidden = false;" />
                <p id="qrErr" class="alert alert--warning" hidden>Không tải được mã QR. Bạn chuyển khoản theo thông tin bên cạnh nhé.</p>
            </div>
            <% } %>
            <div class="qr-pay__info">
                <h1>Đã đặt đơn #<%= O.Id %>. Mời bạn thanh toán</h1>
                <% if (BankTransfer.IsConfigured) { %>
                <p class="muted">Mở app ngân hàng, quét mã QR bên cạnh rồi nhập đúng số tiền và nội dung chuyển khoản bên dưới.</p>
                <dl class="qr-pay__rows">
                    <dt>Ngân hàng</dt><dd><%: BankTransfer.BankName %></dd>
                    <dt>Số tài khoản</dt><dd><b><%: BankTransfer.AccountNo %></b> <button type="button" class="btn btn--ghost btn--sm" data-copy="<%: BankTransfer.AccountNo %>">Chép</button></dd>
                    <dt>Chủ tài khoản</dt><dd><%: BankTransfer.AccountName %></dd>
                    <dt>Số tiền</dt><dd><b class="price price--lg"><%: Format.Money(O.Total) %></b></dd>
                    <dt>Nội dung</dt><dd><b><%: BankTransfer.Memo(O.Id) %></b> <button type="button" class="btn btn--ghost btn--sm" data-copy="<%: BankTransfer.Memo(O.Id) %>">Chép</button></dd>
                </dl>
                <p class="alert alert--info">Giữ đúng số tiền và nội dung <b><%: BankTransfer.Memo(O.Id) %></b>. Chuyển xong bạn cứ để trang này mở: khi cửa hàng nhận được tiền, màn hình báo thành công sẽ tự hiện.</p>
                <p class="muted" role="status">⏳ <%= CompositionRoot.Payments.AutoConfirmTransfers ? "Đang chờ tiền về, thường mất vài giây đến một phút…" : "Đang chờ cửa hàng xác nhận tiền…" %></p>
                <% } else { %>
                <p class="alert alert--warning">Cửa hàng chưa khai báo tài khoản nhận tiền. Bạn nhắn nhân viên để được hướng dẫn nhé.</p>
                <% } %>
                <div class="qr-pay__actions">
                    <asp:Button ID="btnVnPay" runat="server" CssClass="btn btn--primary" Text="Trả bằng thẻ qua VNPay" OnClick="btnVnPay_Click" CausesValidation="false" />
                    <a class="btn btn--secondary" href="<%= Html.Query("~/OrderDetail.aspx", "id", O.Id) %>">Xem đơn hàng</a>
                </div>
            </div>
        </section>
    </asp:PlaceHolder>

    <asp:PlaceHolder ID="phPaid" runat="server" Visible="false">
        <div class="pay-result card pay-result--ok" role="status">
            <div class="pay-result__icon" aria-hidden="true">✓</div>
            <h1>Bạn đã thanh toán thành công</h1>
            <p class="muted">Cửa hàng đã nhận <b><%: Format.Money(O.Total) %></b> cho đơn #<%= O.Id %>. Cảm ơn bạn, sách sẽ được giao trong 2 – 3 ngày.</p>
            <div class="pay-result__actions">
                <a class="btn btn--primary" href="<%= Html.Query("~/OrderDetail.aspx", "id", O.Id) %>">Xem đơn #<%= O.Id %></a>
                <a class="btn btn--secondary" href="<%= ResolveUrl("~/") %>">Về trang chủ</a>
            </div>
        </div>
    </asp:PlaceHolder>

    <asp:PlaceHolder ID="phNotFound" runat="server" Visible="false">
        <div class="empty">
            <h3>Không tìm thấy đơn hàng</h3>
            <p>Đơn không tồn tại hoặc không thuộc tài khoản của bạn.</p>
            <a class="btn btn--primary" href="<%= ResolveUrl("~/Orders.aspx") %>">Đơn hàng của tôi</a>
        </div>
    </asp:PlaceHolder>
</asp:Content>

<asp:Content ContentPlaceHolderID="scripts" runat="server">
    <% if (phPay.Visible) { %>
    <script>
    (function () {
        'use strict';
        document.querySelectorAll('[data-copy]').forEach(function (b) {
            b.addEventListener('click', function () {
                if (!navigator.clipboard) { Cart.toast('Trình duyệt không cho chép, bạn chép tay nhé.', true); return; }
                navigator.clipboard.writeText(b.getAttribute('data-copy'))
                    .then(function () { Cart.toast('Đã chép ' + b.getAttribute('data-copy')); },
                          function () { Cart.toast('Không chép được, bạn chép tay nhé.', true); });
            });
        });
        // Don bi huy (status = 5) -> ve trang don. Da nhan tien (paymentStatus = 1) -> tai lai, trang hien "thanh cong"
        function check() {
            if (document.hidden) return;
            Cart.call('POST', 'api/payments/transfer/<%= O.Id %>/check').then(function (o) {
                if (o.status === 5) location.href = '<%= Html.Query("~/OrderDetail.aspx", "id", O.Id) %>';
                else if (o.paymentStatus === 1) location.reload();
            }).catch(function () { /* mat mang tam thoi: lan sau thu lai */ });
        }
        setInterval(check, 5000);
        document.addEventListener('visibilitychange', check);   // vua tu app ngan hang quay lai: kiem tra ngay
    })();
    </script>
    <% } %>
</asp:Content>
