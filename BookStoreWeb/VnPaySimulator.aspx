<%@ Page Language="C#" AutoEventWireup="true" CodeFile="VnPaySimulator.aspx.cs" Inherits="VnPaySimulatorPage" %>
<!DOCTYPE html>
<%-- CONG THANH TOAN TRUC TUYEN BANG MA QR (VietQR) & GIA LAP VNPAY.
     Khi cau hinh khoa VNPay sandbox that trong Secrets.config, web tu chuyen sang cong VNPay that. --%>
<html lang="vi">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Thanh toán QR Ngân hàng – Nhà Sách SGK</title>
    <link rel="stylesheet" href="<%= Format.Asset("~/Layout/tokens.css") %>" />
    <style>
        * { box-sizing: border-box; }
        body { margin: 0; min-height: 100vh; display: grid; place-items: center; padding: 20px; background: linear-gradient(135deg, #ecfdf5 0%, #eff6ff 100%); font-family: "Be Vietnam Pro", system-ui, Segoe UI, Arial, sans-serif; color: #1e293b; }
        .pay-wrap { width: min(96vw, 860px); background: #fff; border: 1px solid #cbd5e1; border-radius: 16px; box-shadow: 0 14px 40px rgba(15, 23, 42, .08); overflow: hidden; }
        .pay-top { display: flex; flex-wrap: wrap; align-items: center; justify-content: space-between; gap: 12px; padding: 16px 24px; background: #0b4f33; color: #fff; }
        .pay-top__brand { display: flex; align-items: center; gap: 10px; font-weight: 700; font-size: 16px; }
        .pay-top__tag { background: rgba(255,255,255,.18); padding: 4px 10px; border-radius: 999px; font-size: 12px; font-weight: 600; }
        .pay-timer { font-variant-numeric: tabular-nums; background: #fef08a; color: #713f12; padding: 4px 10px; border-radius: 999px; font-size: 13px; font-weight: 700; }
        .pay-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 24px; padding: 24px; }
        @media (max-width: 720px) { .pay-grid { grid-template-columns: 1fr; } }
        .qr-box { display: grid; justify-items: center; gap: 12px; padding: 18px; border-radius: 12px; background: #f8fafc; border: 1px solid #e2e8f0; text-align: center; }
        .qr-box h2 { margin: 0; font-size: 16px; color: #0b4f33; }
        .qr-img { width: 250px; max-width: 100%; height: auto; border-radius: 10px; border: 1px solid #e2e8f0; background: #fff; padding: 6px; }
        .qr-fallback { display: none; padding: 18px; border: 1px dashed #94a3b8; border-radius: 10px; background: #fff; font-size: 13px; color: #475569; }
        .bank-info { width: 100%; text-align: left; font-size: 13px; display: grid; gap: 6px; border-top: 1px dashed #cbd5e1; padding-top: 12px; }
        .bank-row { display: flex; justify-content: space-between; align-items: center; gap: 8px; }
        .bank-row span { color: #64748b; }
        .bank-row b { color: #0f172a; text-align: right; word-break: break-word; }
        .copy-btn { border: 1px solid #cbd5e1; background: #fff; color: #0b4f33; font-size: 11px; font-weight: 700; padding: 2px 8px; border-radius: 6px; cursor: pointer; margin-left: 6px; }
        .copy-btn:hover { background: #ecfdf5; }
        .info-col { display: flex; flex-direction: column; gap: 14px; }
        .info-col h1 { margin: 0; font-size: 20px; color: #0f172a; }
        .amount { font-size: 30px; font-weight: 800; color: #b91c1c; line-height: 1.1; }
        dl { display: grid; grid-template-columns: auto 1fr; gap: 8px 14px; margin: 0; font-size: 13.5px; padding: 14px; background: #f8fafc; border-radius: 10px; border: 1px solid #e2e8f0; }
        dt { color: #64748b; } dd { margin: 0; font-weight: 600; word-break: break-all; }
        .ok { color: #15803d; } .bad { color: #b91c1c; }
        .btns { display: grid; gap: 10px; margin-top: auto; }
        .btns input { font: inherit; font-weight: 700; padding: 12px 14px; border-radius: 10px; border: 1px solid #cbd5e1; background: #fff; color: #334155; cursor: pointer; font-size: 14px; }
        .btns input:hover { background: #f1f5f9; }
        .btns .pay { background: #14794f; color: #fff; border-color: #14794f; font-size: 15px; }
        .btns .pay:hover { background: #0b4f33; }
        .btns .sub-row { display: grid; grid-template-columns: 1fr 1fr; gap: 8px; }
        p.note { font-size: 12px; color: #64748b; margin: 0; line-height: 1.45; }
    </style>
</head>
<body>
    <form id="form1" runat="server" class="pay-wrap">
        <header class="pay-top">
            <div class="pay-top__brand">
                <span>Nhà Sách SGK</span>
                <span class="pay-top__tag">VietQR · VNPay</span>
            </div>
            <div class="pay-timer">Hết hạn sau: <span id="qrClock">15:00</span></div>
        </header>

        <div class="pay-grid">
            <div class="qr-box">
                <h2>Quét mã QR để thanh toán</h2>
                <img id="qrImg" class="qr-img" src="<%= QrImageUrl %>" alt="Mã QR thanh toán VietQR"
                     onerror="this.style.display='none';document.getElementById('qrFallback').style.display='block';" />
                <div id="qrFallback" class="qr-fallback">
                    Không tải được ảnh mã QR (máy đang không có mạng). Bạn có thể chuyển khoản thủ công theo thông tin bên dưới.
                </div>
                <p class="note">Mở ứng dụng ngân hàng (MB, VCB, BIDV, ACB, MoMo…) và quét mã QR. Số tiền và nội dung sẽ tự động điền chính xác.</p>

                <div class="bank-info">
                    <div class="bank-row"><span>Ngân hàng</span><b><%: BankCode %></b></div>
                    <div class="bank-row">
                        <span>Số tài khoản</span>
                        <span><b><%: AccountNo %></b><button type="button" class="copy-btn" onclick="copyText('<%: AccountNo %>', this)">Sao chép</button></span>
                    </div>
                    <div class="bank-row"><span>Chủ tài khoản</span><b><%: AccountName %></b></div>
                    <div class="bank-row">
                        <span>Nội dung CK</span>
                        <span><b><%: TransferNote %></b><button type="button" class="copy-btn" onclick="copyText('<%: TransferNote %>', this)">Sao chép</button></span>
                    </div>
                </div>
            </div>

            <div class="info-col">
                <div>
                    <h1>Thông tin thanh toán</h1>
                    <div class="amount"><%: AmountText %></div>
                </div>

                <dl>
                    <dt>Nội dung</dt><dd><%: Request.QueryString["vnp_OrderInfo"] %></dd>
                    <dt>Mã giao dịch</dt><dd><%: Request.QueryString["vnp_TxnRef"] %></dd>
                    <dt>Chữ ký bảo mật</dt><dd class="<%= SignatureOk ? "ok" : "bad" %>"><%= SignatureOk ? "✓ Hợp lệ (HMAC-SHA512)" : "✕ Sai chữ ký" %></dd>
                </dl>

                <asp:PlaceHolder ID="phButtons" runat="server">
                    <div class="btns">
                        <asp:Button ID="btnPay" runat="server" CssClass="pay" Text="✓ Tôi đã quét mã QR / Thanh toán thành công" OnClick="btnPay_Click" />
                        <div class="sub-row">
                            <asp:Button ID="btnCancel" runat="server" Text="✕ Hủy giao dịch" OnClick="btnCancel_Click" />
                            <asp:Button ID="btnNoMoney" runat="server" Text="Lỗi không đủ số dư" OnClick="btnNoMoney_Click" />
                        </div>
                    </div>
                </asp:PlaceHolder>

                <p class="note">Sau khi bấm xác nhận, hệ thống ký kết quả bằng <b>HMAC-SHA512</b> và chuyển về <b>PaymentReturn.aspx</b> để cập nhật đơn hàng thành <i>Đã thanh toán</i> và gửi email xác nhận.</p>
            </div>
        </div>
    </form>

    <script>
        function copyText(txt, btn) {
            if (navigator.clipboard) navigator.clipboard.writeText(txt);
            var old = btn.textContent;
            btn.textContent = 'Đã chép';
            setTimeout(function () { btn.textContent = old; }, 1400);
        }
        (function () {
            var sec = 15 * 60, el = document.getElementById('qrClock');
            setInterval(function () {
                if (sec <= 0) { el.textContent = '00:00'; return; }
                sec--;
                var m = Math.floor(sec / 60), s = sec % 60;
                el.textContent = (m < 10 ? '0' : '') + m + ':' + (s < 10 ? '0' : '') + s;
            }, 1000);
        })();
    </script>
</body>
</html>
