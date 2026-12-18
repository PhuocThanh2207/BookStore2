<%@ Page Language="C#" AutoEventWireup="true" CodeFile="VnPaySimulator.aspx.cs" Inherits="VnPaySimulatorPage" %>
<!DOCTYPE html>
<%-- CONG THANH TOAN GIA LAP - chi chay tren may khi CHUA co khoa VNPay sandbox (Secrets.config).
     Co khoa that thi trang nay tra 404 va web chuyen sang trang cua VNPay. --%>
<html lang="vi">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Cổng thanh toán GIẢ LẬP – chỉ để thử</title>
    <link rel="stylesheet" href="<%= Format.Asset("~/Layout/tokens.css") %>" />
    <style>
        body { margin: 0; min-height: 100vh; display: grid; place-items: center; background: repeating-linear-gradient(45deg, #f3f3f3 0 14px, #ebebeb 14px 28px); font-family: system-ui, Segoe UI, Arial, sans-serif; color: #222; }
        .sim { width: min(92vw, 460px); background: #fff; border: 2px dashed #999; border-radius: 12px; padding: 26px; box-shadow: 0 8px 30px rgba(0,0,0,.1); }
        .sim__tag { display: inline-block; background: #fde68a; color: #7c2d12; font-weight: 700; font-size: 12px; padding: 4px 10px; border-radius: 999px; }
        h1 { font-size: 20px; margin: 12px 0 4px; }
        dl { display: grid; grid-template-columns: auto 1fr; gap: 6px 14px; margin: 18px 0; font-size: 14px; }
        dt { color: #666; } dd { margin: 0; font-weight: 600; word-break: break-all; }
        .amount { font-size: 26px; color: #b91c1c; }
        .ok { color: #15803d; } .bad { color: #b91c1c; }
        .btns { display: grid; gap: 10px; }
        .btns input { font: inherit; font-weight: 700; padding: 12px; border-radius: 8px; border: 1px solid #ccc; background: #fff; cursor: pointer; }
        .btns .pay { background: #15803d; color: #fff; border-color: #15803d; }
        p.note { font-size: 12px; color: #666; margin: 16px 0 0; }
    </style>
</head>
<body>
    <form id="form1" runat="server" class="sim">
        <span class="sim__tag">⚠ GIẢ LẬP – KHÔNG PHẢI VNPAY</span>
        <h1>Cổng thanh toán thử nghiệm</h1>
        <div class="muted">Dùng để thử luồng thanh toán khi chưa có khóa VNPay sandbox. Không có tiền thật.</div>

        <dl>
            <dt>Số tiền</dt><dd class="amount"><%: AmountText %></dd>
            <dt>Nội dung</dt><dd><%: Request.QueryString["vnp_OrderInfo"] %></dd>
            <dt>Mã giao dịch</dt><dd><%: Request.QueryString["vnp_TxnRef"] %></dd>
            <dt>Chữ ký link</dt><dd class="<%= SignatureOk ? "ok" : "bad" %>"><%= SignatureOk ? "✓ Hợp lệ (HMAC-SHA512)" : "✕ Sai chữ ký" %></dd>
        </dl>

        <asp:PlaceHolder ID="phButtons" runat="server">
            <div class="btns">
                <asp:Button ID="btnPay" runat="server" CssClass="pay" Text="✓ Thanh toán thành công (ngân hàng NCB)" OnClick="btnPay_Click" />
                <asp:Button ID="btnCancel" runat="server" Text="✕ Hủy giao dịch (mã 24)" OnClick="btnCancel_Click" />
                <asp:Button ID="btnNoMoney" runat="server" Text="Tài khoản không đủ số dư (mã 51)" OnClick="btnNoMoney_Click" />
            </div>
        </asp:PlaceHolder>
        <p class="note">Sau khi chọn, trang sẽ quay về <b>PaymentReturn.aspx</b> với kết quả được ký giống hệt cách VNPay ký.</p>
    </form>
</body>
</html>
