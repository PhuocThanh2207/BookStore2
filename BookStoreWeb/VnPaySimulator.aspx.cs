using System;
using System.Collections.Generic;
using System.Globalization;

/// <summary>
/// Cong thanh toan GIA LAP (chi tren may, chi khi chua cau hinh VNPay that).
/// Kiem chu ky link do web tao, roi tra ket qua co chu ky ve PaymentReturn.aspx giong VNPay.
/// </summary>
public partial class VnPaySimulatorPage : System.Web.UI.Page
{
    protected bool SignatureOk;
    protected string AmountText;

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
        AmountText = (amount100 / 100m).ToString("#,0", new CultureInfo("vi-VN")) + "đ";
    }

    protected void btnPay_Click(object sender, EventArgs e) { Finish("00", "00", "NCB"); }
    protected void btnCancel_Click(object sender, EventArgs e) { Finish("24", "02", "NCB"); }
    protected void btnNoMoney_Click(object sender, EventArgs e) { Finish("51", "02", "NCB"); }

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
