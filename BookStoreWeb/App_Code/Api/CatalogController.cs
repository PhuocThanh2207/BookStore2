using System.Web.Http;

/// <summary>API cong khai: sach, menu. (Ngay 2 them chi tiet, tim kiem.)</summary>
[RoutePrefix("api")]
public class CatalogController : ApiControllerBase
{
    /// <summary>GET api/books/new?take=8</summary>
    [HttpGet, Route("books/new")]
    public IHttpActionResult NewBooks(int take = 8)
    {
        if (take < 1 || take > 50) return Error(System.Net.HttpStatusCode.BadRequest, "take phải từ 1 đến 50.");
        return Ok(CompositionRoot.Catalog.GetNewBooks(take));
    }

    /// <summary>GET api/books/popular?take=8</summary>
    [HttpGet, Route("books/popular")]
    public IHttpActionResult PopularBooks(int take = 8)
    {
        if (take < 1 || take > 50) return Error(System.Net.HttpStatusCode.BadRequest, "take phải từ 1 đến 50.");
        return Ok(CompositionRoot.Catalog.GetMostViewedBooks(take));
    }

    /// <summary>GET api/categories - menu 2 cap</summary>
    [HttpGet, Route("categories")]
    public IHttpActionResult Categories()
    {
        return Ok(CompositionRoot.Catalog.GetMenu());
    }
}
