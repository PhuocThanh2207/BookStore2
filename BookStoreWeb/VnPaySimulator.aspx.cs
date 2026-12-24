using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Web;

/// <summary>
/// Cong thanh toan truc tuyen bang ma QR (VietQR) & gia lap VNPay (chi tren may khi chua co khoa VNPay that).
/// Tu sinh ma QR chuan VietQR dung so tien + ma don, va tra ket qua ky HMAC-SHA512 ve PaymentReturn.aspx.
/// </summary>
public partial class VnPaySimulatorPage : System.Web.UI.Page
{
    protected bool SignatureOk;
    protected string AmountText;
    protected string BankCode;
    protected string AccountNo;
    protected string AccountName;
    protected string TransferNote;
    protected string QrImageUrl;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (CompositionRoot.RealVnPay || !Request.IsLocal)
        {
            Response.StatusCode = 404;
            Response.End();
            return;
        }
        SignatureOk = CompositionRoot.VerifySimulatedVnPayRequest(PaymentHelper.QueryOf(Request));
        phButtons.Visible = SignatureOk && ReturnUrlIsOurs();

        long amount100;
        long.TryParse(Request.QueryString["vnp_Amount"], out amount100);
        long amountVnd = amount100 / 100;
        AmountText = amountVnd.ToString("#,0", new CultureInfo("vi-VN")) + "đ";

        var cfg = ConfigurationManager.AppSettings;
        BankCode = string.IsNullOrWhiteSpace(cfg["QrPay:BankCode"]) ? "MB" : cfg["QrPay:BankCode"].Trim();
        AccountNo = string.IsNullOrWhiteSpace(cfg["QrPay:AccountNo"]) ? "0900000001" : cfg["QrPay:AccountNo"].Trim();
        AccountName = string.IsNullOrWhiteSpace(cfg["QrPay:AccountName"]) ? "NHA SACH SGK DONG THAP" : cfg["QrPay:AccountName"].Trim();

        string txnRef = Request.QueryString["vnp_TxnRef"] ?? "";
        int dash = txnRef.IndexOf('-');
        string orderId = dash > 0 ? txnRef.Substring(0, dash) : txnRef;
        TransferNote = "NHASACHSGK DH" + orderId;

        QrImageUrl = ResolveUrl(Format.Asset("~/Layout/img/qr-thanh-toan.png"));
    }

    protected void btnPay_Click(object sender, EventArgs e) { Finish("00", "00", "VIETQR-" + BankCode); }
    protected void btnCancel_Click(object sender, EventArgs e) { Finish("24", "02", "VIETQR"); }
    protected void btnNoMoney_Click(object sender, EventArgs e) { Finish("51", "02", "VIETQR"); }

    private void Finish(string responseCode, string status, string bank)
    {
        if (!SignatureOk || !ReturnUrlIsOurs()) return;
        var result = new Dictionary<string, string>
        {
            { "vnp_Amount", Request.QueryString["vnp_Amount"] },
            { "vnp_BankCode", bank },
            { "vnp_OrderInfo", Request.QueryString["vnp_OrderInfo"] },
            { "vnp_PayDate", DateTime.Now.ToString("yyyyMMddHHmmss") },
            { "vnp_ResponseCode", responseCode },
            { "vnp_TransactionNo", responseCode == "00" ? DateTime.Now.Ticks.ToString().Substring(8) : "0" },
            { "vnp_TransactionStatus", status },
            { "vnp_TxnRef", Request.QueryString["vnp_TxnRef"] }
        };
        Response.Redirect(Request.QueryString["vnp_ReturnUrl"] + "?" + CompositionRoot.SignSimulatedVnPayResult(result), false);
        Context.ApplicationInstance.CompleteRequest();
    }

    /// <summary>Chi tra ve trang cua chinh web nay (chong chuyen huong sang trang la).</summary>
    private bool ReturnUrlIsOurs()
    {
        Uri u;
        return Uri.TryCreate(Request.QueryString["vnp_ReturnUrl"], UriKind.Absolute, out u)
               && u.Host == Request.Url.Host && u.Port == Request.Url.Port
               && u.AbsolutePath.EndsWith("/PaymentReturn.aspx", StringComparison.OrdinalIgnoreCase);
    }
}
