using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using BookStore.Application.Features.Payments;

/// <summary>
/// API thanh toan (muc 9 spec):
///  POST api/payments/vnpay/{orderId} - khach lay link thanh toan (can dang nhap).
///  POST api/payments/transfer/{orderId}/check - trang QR hoi: tien chuyen khoan da ve chua (can dang nhap).
///  GET  api/payments/vnpay/ipn       - VNPay goi ve may chu (server-to-server), tra RspCode theo tai lieu VNPay.
/// LUU Y: App_Code bien dich bang C# 5.
/// </summary>
[RoutePrefix("api/payments/vnpay")]
public class PaymentsController : ApiControllerBase
{
    [HttpPost, Route("{orderId:long}"), RequireCustomer]
    public IHttpActionResult Start(long orderId)
    {
        var result = CompositionRoot.Payments.StartVnPay(orderId, PaymentHelper.ClientIp(System.Web.HttpContext.Current.Request));
        if (!result.IsSuccess) return FromResult(result);
        return Ok(new { url = result.Value });
    }

    /// <summary>Doc giao dich ngan hang (neu da noi SePay) roi tra trang thai don cua chinh khach.</summary>
    [HttpPost, Route("~/api/payments/transfer/{orderId:long}/check"), RequireCustomer]
    public IHttpActionResult CheckTransfer(long orderId)
    {
        var o = CompositionRoot.Orders.GetOrder(orderId);
        if (o != null && o.CanPayOnline)
        {
            CompositionRoot.Payments.SyncTransfers();
            o = CompositionRoot.Orders.GetOrder(orderId);
        }
        if (o == null) return Error(HttpStatusCode.NotFound, "Không tìm thấy đơn hàng.");
        return Ok(new { status = o.Status, paymentStatus = o.PaymentStatus });
    }

    /// <summary>IPN: VNPay co the goi nhieu lan; TxnRef duy nhat nen chi xu ly 1 lan (tra 02 cac lan sau).</summary>
    [HttpGet, Route("ipn")]
    public IHttpActionResult Ipn()
    {
        // Tham so lap lai thi lay gia tri cuoi (khong de loi 500)
        var query = new System.Collections.Generic.Dictionary<string, string>();
        foreach (var kv in Request.GetQueryNameValuePairs()) query[kv.Key] = kv.Value;
        var o = CompositionRoot.Payments.HandleCallback(query);
        string code, message;
        switch (o.Kind)
        {
            case PaymentOutcomeKind.InvalidSignature: code = "97"; message = "Invalid signature"; break;
            case PaymentOutcomeKind.OrderNotFound: code = "01"; message = "Order not found"; break;
            case PaymentOutcomeKind.AmountMismatch: code = "04"; message = "Invalid amount"; break;
            case PaymentOutcomeKind.AlreadyProcessed: code = "02"; message = "Order already confirmed"; break;
            default: code = "00"; message = "Confirm Success"; break;   // Paid hoac Failed: da ghi nhan
        }
        // VNPay doc dung ten "RspCode" / "Message" (chu hoa) -> tu ghi JSON, khong qua bo doi camelCase
        var res = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{\"RspCode\":\"" + code + "\",\"Message\":\"" + message + "\"}",
                                        System.Text.Encoding.UTF8, "application/json")
        };
        return ResponseMessage(res);
    }
}
