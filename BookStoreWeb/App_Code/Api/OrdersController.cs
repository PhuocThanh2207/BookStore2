using System.Net;
using System.Web;
using System.Web.Http;
using BookStore.Application.Features.Orders;
using BookStore.Domain.Enums;

public class PlaceOrderBody
{
    public string RecipientName { get; set; }
    public string Phone { get; set; }
    public string Address { get; set; }
    public string Note { get; set; }

    /// <summary>"cod" (mac dinh) hoac "vnpay".</summary>
    public string PaymentMethod { get; set; }
}

public class ReviewBody
{
    public int Stars { get; set; }
    public string Content { get; set; }
}

public class CancelOrderBody
{
    public string Reason { get; set; }
}

/// <summary>
/// API don hang cua khach (muc 9 spec), can dang nhap:
///  POST orders                 - dat hang tu gio CSDL; VNPay thi tra them paymentUrl
///  GET  orders/mine?loc=&page= - don cua toi
///  POST orders/{id}/cancel     - huy khi con "Cho xac nhan"
///  POST orders/{id}/review     - danh gia don da giao
/// LUU Y: App_Code bien dich bang C# 5.
/// </summary>
[RoutePrefix("api/orders"), RequireCustomer]
public class OrdersController : ApiControllerBase
{
    [HttpPost, Route("")]
    public IHttpActionResult Place([FromBody] PlaceOrderBody body)
    {
        if (body == null) return Error(HttpStatusCode.BadRequest, "Thiếu thông tin đặt hàng.");
        bool vnpay = string.Equals(body.PaymentMethod, "vnpay", System.StringComparison.OrdinalIgnoreCase);
        var placed = CompositionRoot.Orders.PlaceOrder(new PlaceOrderRequest
        {
            RecipientName = body.RecipientName, Phone = body.Phone, Address = body.Address, Note = body.Note,
            PaymentMethod = vnpay ? PaymentMethod.VnPay : PaymentMethod.Cod
        });
        if (!placed.IsSuccess) return FromResult(placed);

        string paymentUrl = null;
        if (vnpay)
        {
            var pay = CompositionRoot.Payments.StartVnPay(placed.Value, PaymentHelper.ClientIp(HttpContext.Current.Request));
            if (pay.IsSuccess) paymentUrl = pay.Value;
        }
        return Ok(new { orderId = placed.Value, paymentUrl = paymentUrl });
    }

    [HttpGet, Route("mine")]
    public IHttpActionResult Mine(string loc = null, int page = 1)
    {
        return Ok(CompositionRoot.Orders.GetMyOrders(loc, page, 10));
    }

    [HttpGet, Route("{id:long}")]
    public IHttpActionResult Get(long id)
    {
        var o = CompositionRoot.Orders.GetOrder(id);
        return o == null ? Error(HttpStatusCode.NotFound, "Không tìm thấy đơn hàng.") : (IHttpActionResult)Ok(o);
    }

    [HttpPost, Route("{id:long}/cancel")]
    public IHttpActionResult Cancel(long id, [FromBody] CancelOrderBody body)
    {
        string reason = body == null || body.Reason == null ? "" : body.Reason.Trim();
        if (reason.Length == 0) return Error(HttpStatusCode.BadRequest, "Vui lòng chọn lý do hủy đơn.");
        return FromResult(CompositionRoot.Orders.CancelMyOrder(id, reason));
    }

    [HttpPost, Route("{id:long}/review")]
    public IHttpActionResult Review(long id, [FromBody] ReviewBody body)
    {
        if (body == null) return Error(HttpStatusCode.BadRequest, "Thiếu số sao.");
        return FromResult(CompositionRoot.Reviews.Submit(id, body.Stars, body.Content));
    }
}

/// <summary>
/// API quan tri don (muc 9 spec): chi quan tri vien (khach -> 403, chua dang nhap -> 401).
///  POST admin/orders/{id}/next   - sang buoc ke tiep (email cho khach)
///  POST admin/orders/{id}/cancel - huy don (hoan kho, email cho khach)
/// </summary>
[RoutePrefix("api/admin/orders"), RequireAdmin("orders")]
public class AdminOrdersController : ApiControllerBase
{
    [HttpPost, Route("{id:long}/next")]
    public IHttpActionResult Next(long id)
    {
        var r = CompositionRoot.OrderAdmin.Advance(id);
        return r.IsSuccess ? (IHttpActionResult)Ok(new { status = r.Value }) : FromResult(r);
    }

    [HttpPost, Route("{id:long}/cancel")]
    public IHttpActionResult Cancel(long id, [FromBody] CancelOrderBody body)
    {
        string reason = body == null || body.Reason == null ? "" : body.Reason.Trim();
        if (reason.Length == 0) return Error(HttpStatusCode.BadRequest, "Vui lòng chọn lý do hủy đơn.");
        var r = CompositionRoot.OrderAdmin.Cancel(id, reason);
        return r.IsSuccess ? (IHttpActionResult)Ok(new { message = r.Value }) : FromResult(r);
    }

    [HttpPost, Route("{id:long}/approve-cancel")]
    public IHttpActionResult ApproveCancel(long id)
    {
        var r = CompositionRoot.OrderAdmin.ApproveCancel(id);
        return r.IsSuccess ? (IHttpActionResult)Ok(new { message = r.Value }) : FromResult(r);
    }

    [HttpPost, Route("{id:long}/reject-cancel")]
    public IHttpActionResult RejectCancel(long id)
    {
        var r = CompositionRoot.OrderAdmin.RejectCancel(id);
        return r.IsSuccess ? (IHttpActionResult)Ok(new { message = r.Value }) : FromResult(r);
    }
}


/// <summary>
/// GET api/admin/dashboard?from=2026-11-01&amp;to=2026-11-30 - so lieu Dashboard (R19) cho Chart.js.
/// Ngay dang yyyy-MM-dd; bo trong = 30 ngay gan nhat. Chi quan tri vien.
/// </summary>
[RoutePrefix("api/admin"), RequireAdmin("dashboard")]
public class AdminReportsController : ApiControllerBase
{
    [HttpGet, Route("dashboard")]
    public IHttpActionResult Dashboard(string from = null, string to = null)
    {
        System.DateTime f, t;
        System.DateTime? df = null, dt = null;
        var vi = System.Globalization.CultureInfo.InvariantCulture;
        if (!string.IsNullOrEmpty(from))
        {
            if (!System.DateTime.TryParseExact(from, "yyyy-MM-dd", vi, System.Globalization.DateTimeStyles.None, out f))
                return Error(HttpStatusCode.BadRequest, "from phải có dạng yyyy-MM-dd.");
            df = f;
        }
        if (!string.IsNullOrEmpty(to))
        {
            if (!System.DateTime.TryParseExact(to, "yyyy-MM-dd", vi, System.Globalization.DateTimeStyles.None, out t))
                return Error(HttpStatusCode.BadRequest, "to phải có dạng yyyy-MM-dd.");
            dt = t;
        }
        return FromResult(CompositionRoot.Reports.Dashboard(df, dt));
    }
}
