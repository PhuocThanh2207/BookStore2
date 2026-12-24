using System.Web.Http;

/// <summary>
/// API danh sach sach yeu thich:
///   GET    api/wishlist            -> danh sach sach da luu
///   POST   api/wishlist/{bookId}   -> toggle (luu / bo luu)
///   DELETE api/wishlist/{bookId}   -> bo luu
/// </summary>
[RoutePrefix("api/wishlist"), RequireCustomer]
public class WishlistController : ApiControllerBase
{
    [HttpGet, Route("")]
    public IHttpActionResult List()
    {
        return Ok(CompositionRoot.Wishlist.List());
    }

    [HttpPost, Route("{bookId:long}")]
    public IHttpActionResult Toggle(long bookId)
    {
        var r = CompositionRoot.Wishlist.Toggle(bookId);
        return r.IsSuccess ? (IHttpActionResult)Ok(new { saved = r.Value }) : FromResult(r);
    }

    [HttpDelete, Route("{bookId:long}")]
    public IHttpActionResult Remove(long bookId)
    {
        return FromResult(CompositionRoot.Wishlist.Remove(bookId));
    }
}
