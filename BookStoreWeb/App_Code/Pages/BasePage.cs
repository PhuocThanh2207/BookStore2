using System;
using System.Web;
using BookStore.Application.Features.Accounts;

/// <summary>
/// Trang goc cua moi trang .aspx (R13). Moi lan tai trang kiem tra lai tai khoan trong CSDL:
/// bi khoa / bi xoa thi tu dang xuat ngay, doi quyen thi co hieu luc ngay.
/// LUU Y: App_Code bien dich bang C# 5.
/// </summary>
public class BasePage : System.Web.UI.Page
{
    protected SignedInUser CurrentUser { get; private set; }

    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);

        var user = SessionCurrentUser.Get();
        if (user != null)
        {
            user = CompositionRoot.Accounts.Refresh(user.Username);
            if (user == null) SessionCurrentUser.Forget();
            else SessionCurrentUser.SignIn(user);
        }
        CurrentUser = user;
        Authorize();
    }

    /// <summary>Trang con ghi de de chan nguoi khong du quyen.</summary>
    protected virtual void Authorize() { }

    protected void RedirectToLogin(bool denied)
    {
        Response.Redirect("~/Login.aspx?" + (denied ? "denied=1&" : "") + "returnUrl=" + HttpUtility.UrlEncode(Request.RawUrl), true);
    }
}

/// <summary>Trang can dang nhap (ho so, gio hang CSDL, don hang).</summary>
public class CustomerPage : BasePage
{
    protected override void Authorize()
    {
        if (CurrentUser == null) RedirectToLogin(false);
    }
}

/// <summary>Trang quan tri /admin/*: chi tai khoan Permission = 1 va co quyen menu tuong ung.</summary>
public class AdminPage : BasePage
{
    /// <summary>Ma menu bat buoc de vao trang nay (vd. "books", "orders"). Null = chi can la quan tri vien.</summary>
    protected virtual string RequiredMenuCode { get { return null; } }

    protected override void Authorize()
    {
        if (CurrentUser == null)
        {
            RedirectToLogin(false);
            return;
        }
        if (!CurrentUser.IsAdmin)
        {
            RedirectToLogin(true);
            return;
        }
        string required = RequiredMenuCode;
        if (!string.IsNullOrEmpty(required) && !CurrentUser.HasMenu(required))
        {
            string fallback = FirstAllowedAdminUrl();
            if (!Request.AppRelativeCurrentExecutionFilePath.Equals("~/admin/Default.aspx", StringComparison.OrdinalIgnoreCase))
                Flash.Set("Bạn không có quyền truy cập mục này.");
            Response.Redirect(ResolveUrl(fallback), true);
        }
    }

    /// <summary>Tra ve duong dan menu dau tien ma tai khoan quan tri duoc phep vao, hoac trang thong bao neu 0 menu.</summary>
    public static string FirstAllowedAdminUrl()
    {
        var menus = CompositionRoot.AccountAdmin.GetMyMenus();
        return menus != null && menus.Count > 0 ? menus[0].Url : "~/admin/NoAccess.aspx";
    }
}
