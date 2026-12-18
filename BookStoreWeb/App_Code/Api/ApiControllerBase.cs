using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using BookStore.Application.Common;

/// <summary>
/// Lop cha cua moi API controller:
///  - doi Result cua Use Case thanh HTTP: thanh cong 200 + du lieu, that bai 400 { error }
///  - khong tim thay -> 404; chua dang nhap -> 401 ([RequireCustomer]); khong du quyen -> 403 ([RequireAdmin])
/// </summary>
public abstract class ApiControllerBase : ApiController
{
    protected IHttpActionResult FromResult(Result result)
    {
        return result.IsSuccess ? (IHttpActionResult)Ok(new { ok = true }) : Failure(result);
    }

    protected IHttpActionResult FromResult<T>(Result<T> result)
    {
        return result.IsSuccess ? (IHttpActionResult)Ok(result.Value) : Failure(result);
    }

    /// <summary>Khong tim thay -> 404, loi nghiep vu / du lieu sai -> 400.</summary>
    private IHttpActionResult Failure(Result result)
    {
        return Error(result.IsNotFound ? HttpStatusCode.NotFound : HttpStatusCode.BadRequest, result.Error);
    }

    protected IHttpActionResult Error(HttpStatusCode status, string message)
    {
        return ResponseMessage(Request.CreateResponse(status, new { error = message }));
    }
}

/// <summary>
/// Chong CSRF: request GHI (POST/PUT/DELETE) phai co header "X-Requested-With: XMLHttpRequest".
/// jQuery $.ajax tu gan header nay; trang web khac khong gan duoc (bi CORS chan).
/// </summary>
public class ValidateAjaxRequestFilter : AuthorizationFilterAttribute
{
    public override void OnAuthorization(HttpActionContext ctx)
    {
        if (ctx.Request.Method == HttpMethod.Get || ctx.Request.Method == HttpMethod.Head) return;

        IEnumerable<string> values;
        bool ajax = ctx.Request.Headers.TryGetValues("X-Requested-With", out values)
                    && values.Contains("XMLHttpRequest");
        if (!ajax)
            ctx.Response = ctx.Request.CreateResponse(HttpStatusCode.Forbidden, new { error = "Yêu cầu không hợp lệ." });
    }
}


/// <summary>
/// Chi khach da dang nhap (ke ca quan tri vien) moi goi duoc; chua dang nhap -> 401.
/// Kiem lai tai khoan trong CSDL moi lan goi: bi khoa / bi xoa thi xoa khoi Session va tra 401.
/// </summary>
public class RequireCustomerAttribute : AuthorizationFilterAttribute
{
    public override void OnAuthorization(HttpActionContext ctx)
    {
        var user = SessionCurrentUser.Get();
        if (user != null)
        {
            user = CompositionRoot.Accounts.Refresh(user.Username);
            if (user == null) SessionCurrentUser.Forget(); else SessionCurrentUser.SignIn(user);
        }
        if (user == null)
            ctx.Response = ctx.Request.CreateResponse(HttpStatusCode.Unauthorized, new { error = "Bạn cần đăng nhập." });
        else if (!Allowed(user))
            ctx.Response = ctx.Request.CreateResponse(HttpStatusCode.Forbidden, new { error = "Bạn không có quyền dùng chức năng này." });
    }

    protected virtual bool Allowed(BookStore.Application.Features.Accounts.SignedInUser user) { return true; }
}

/// <summary>Chi quan tri vien (va co quyen menu neu truyen menuCode): chua dang nhap -> 401, khong du quyen -> 403.</summary>
public class RequireAdminAttribute : RequireCustomerAttribute
{
    private readonly string _menuCode;

    public RequireAdminAttribute(string menuCode = null)
    {
        _menuCode = menuCode;
    }

    protected override bool Allowed(BookStore.Application.Features.Accounts.SignedInUser user)
    {
        return user.IsAdmin && user.HasMenu(_menuCode);
    }
}
