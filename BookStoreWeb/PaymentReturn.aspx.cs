using System;
using BookStore.Application.Features.Payments;

public partial class PaymentReturnPage : BasePage
{
    protected string Kind, Icon, Heading, Detail;
    protected long OrderId;

    protected void Page_Load(object sender, EventArgs e)
    {
        var o = CompositionRoot.Payments.HandleCallback(PaymentHelper.QueryOf(Request));
        OrderId = o.OrderId;
        if (o.NeedsRefund)
        {
            Set("fail", "!", "Đã nhận tiền nhưng đơn đã hủy", "Đơn #" + o.OrderId + " đã hủy hoặc hết hàng. Cửa hàng sẽ hoàn tiền cho bạn.");
            Title = Heading + " – Nhà Sách SGK";
            return;
        }
        switch (o.Kind)
        {
            case PaymentOutcomeKind.Paid:
                Set("ok", "✓", "Thanh toán thành công!", "Đơn #" + o.OrderId + " đã được thanh toán. Email xác nhận đã gửi tới bạn.");
                break;
            case PaymentOutcomeKind.AlreadyProcessed:
                if (o.OrderIsPaid) Set("ok", "✓", "Đơn đã được thanh toán", "Giao dịch đã được ghi nhận trước đó.");
                else Set("fail", "!", "Giao dịch đã được ghi nhận", "Đơn #" + o.OrderId + " chưa được thanh toán. Bạn có thể thanh toán lại trong trang đơn hàng.");
                break;
            case PaymentOutcomeKind.Failed:
                Set("fail", "✕", "Thanh toán thất bại", o.Message + " Sách đã được trả lại kho; bạn có thể thanh toán lại hoặc hủy đơn.");
                break;
            default:
                Set("fail", "✕", "Không xác nhận được giao dịch", o.Message);
                Response.StatusCode = 400;
                break;
        }
        Title = Heading + " – Nhà Sách SGK";
    }

    private void Set(string kind, string icon, string heading, string detail)
    {
        Kind = kind; Icon = icon; Heading = heading; Detail = detail;
    }
}
