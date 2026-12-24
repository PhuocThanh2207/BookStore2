using System;
using BookStore.Application.Features.Orders;

/// <summary>Trang ma QR chuyen khoan cua 1 don (R9). Don da tra tien -> man hinh thanh cong; da huy / COD -> ve trang don.</summary>
public partial class TransferPayPage : ShopperPage
{
    protected OrderDetailDto O;
    private long _id;

    protected void Page_Load(object sender, EventArgs e)
    {
        long.TryParse(Request.QueryString["id"], out _id);
        O = _id > 0 ? CompositionRoot.Orders.GetOrder(_id) : null;
        if (O == null)
        {
            phPay.Visible = false;
            phNotFound.Visible = true;
            Response.StatusCode = 404;
            return;
        }
        if (O.IsOnlinePayment && O.PaymentStatus == 1 && !O.NeedsRefund)
        {
            phPay.Visible = false;
            phPaid.Visible = true;
            Title = "Thanh toán thành công – Nhà Sách SGK";
            return;
        }
        // PaymentStatus 2 = that bai: kho da tra, phai bam "Thanh toan" o trang don de giu hang lai truoc
        if (!O.CanPayOnline || O.PaymentStatus == 2)
        {
            Response.Redirect("~/OrderDetail.aspx?id=" + O.Id, true);
            return;
        }
        Title = "Thanh toán đơn #" + O.Id + " – Nhà Sách SGK";
        btnVnPay.Visible = CompositionRoot.RealVnPay;
    }

    protected void btnVnPay_Click(object sender, EventArgs e)
    {
        var pay = CompositionRoot.Payments.StartVnPay(_id, PaymentHelper.ClientIp(Request));
        if (!pay.IsSuccess)
        {
            litMsg.Text = "<div class=\"alert alert--danger form-alert\" role=\"alert\">" + Server.HtmlEncode(pay.Error) + "</div>";
            return;
        }
        Response.Redirect(pay.Value, false);
        Context.ApplicationInstance.CompleteRequest();
    }
}
