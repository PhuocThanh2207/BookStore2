using System.Net;
using System.Web.Http;

/// <summary>Du lieu gui len khi them / sua 1 dong gio.</summary>
public class CartItemRequest
{
    public long BookId { get; set; }
    public int? Quantity { get; set; }
}

/// <summary>
/// API gio hang (R5, muc 9 spec). Cong khai: khach vang lai dung gio Session, da dang nhap dung bang Carts.
/// Request ghi phai co X-Requested-With (ValidateAjaxRequestFilter). Quan tri vien -> 403.
/// LUU Y: App_Code bien dich bang C# 5.
/// </summary>
[RoutePrefix("api/cart")]
public class CartController : ApiControllerBase
{
    /// <summary>GET api/cart - gio day du</summary>
    [HttpGet, Route("")]
    public IHttpActionResult Get()
    {
        if (IsAdmin()) return AdminForbidden();
        return FromResult(CompositionRoot.Cart.GetCart());
    }

    /// <summary>POST api/cart/items { bookId, quantity } - them (cong don neu da co)</summary>
    [HttpPost, Route("items")]
    public IHttpActionResult Add([FromBody] CartItemRequest body)
    {
        if (IsAdmin()) return AdminForbidden();
        if (body == null || body.BookId <= 0) return Error(HttpStatusCode.BadRequest, "Thiếu mã sách.");
        return FromResult(CompositionRoot.Cart.Add(body.BookId, body.Quantity ?? 1));
    }

    /// <summary>PUT api/cart/items/12 { quantity } - dat lai so luong</summary>
    [HttpPut, Route("items/{bookId:long}")]
    public IHttpActionResult Update(long bookId, [FromBody] CartItemRequest body)
    {
        if (IsAdmin()) return AdminForbidden();
        if (body == null || body.Quantity == null) return Error(HttpStatusCode.BadRequest, "Thiếu số lượng.");
        return FromResult(CompositionRoot.Cart.SetQuantity(bookId, body.Quantity.Value));
    }

    /// <summary>DELETE api/cart/items/12 - bo 1 dong</summary>
    [HttpDelete, Route("items/{bookId:long}")]
    public IHttpActionResult Remove(long bookId)
    {
        if (IsAdmin()) return AdminForbidden();
        return FromResult(CompositionRoot.Cart.Remove(bookId));
    }

    private static bool IsAdmin()
    {
        var u = SessionCurrentUser.Get();
        return u != null && u.IsAdmin;
    }

    private IHttpActionResult AdminForbidden()
    {
        return Error(HttpStatusCode.Forbidden, "Tài khoản quản trị không dùng giỏ hàng.");
    }
}
