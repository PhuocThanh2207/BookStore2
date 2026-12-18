using System.Net;
using System.Web.Http;

/// <summary>
/// API sach (muc 9 spec, cong khai):
///  GET books?sort=&page=          - moi sach dang ban, 20 cuon / trang
///  GET books/{id}                 - chi tiet (404 neu khong co / dang an)
///  GET books/search?q=&grade=&min=&max=&sort=&page=
///  GET books/{id}/reviews         - diem trung binh + nhan xet moi nhat
/// LUU Y: App_Code bien dich bang C# 5.
/// </summary>
[RoutePrefix("api/books")]
public class BooksController : ApiControllerBase
{
    private const int PageSize = 20;

    [HttpGet, Route("")]
    public IHttpActionResult List(string sort = null, int page = 1)
    {
        return Ok(CompositionRoot.Catalog.ListAll(sort, page, PageSize));
    }

    [HttpGet, Route("{id:long}")]
    public IHttpActionResult Get(long id)
    {
        return FromResult(CompositionRoot.Catalog.GetBookDetail(id, false));
    }

    [HttpGet, Route("search")]
    public IHttpActionResult Search(string q = null, long grade = 0, decimal? min = null, decimal? max = null, string sort = null, int page = 1)
    {
        if ((min.HasValue && min < 0) || (max.HasValue && max < 0))
            return Error(HttpStatusCode.BadRequest, "Giá không được âm.");
        return Ok(CompositionRoot.Catalog.Search(q, grade, min, max, sort, page, PageSize));
    }

    [HttpGet, Route("{id:long}/reviews")]
    public IHttpActionResult Reviews(long id, int take = 10)
    {
        if (take < 1 || take > 50) return Error(HttpStatusCode.BadRequest, "take phải từ 1 đến 50.");
        if (!CompositionRoot.Catalog.GetBookDetail(id, false).IsSuccess) return Error(HttpStatusCode.NotFound, "Không tìm thấy sách.");
        return Ok(CompositionRoot.Reviews.ForBook(id, take));
    }
}
