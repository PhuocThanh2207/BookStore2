using System;
using System.Web;
using BookStore.Application.Abstractions.Services;
using BookStore.Application.Features.Accounts;

/// <summary>
/// ADAPTER cua ICurrentUser: nguoi dang nhap luu trong Session["NguoiDung"] (giao trinh Ch.7).
/// LUU Y: App_Code bien dich bang C# 5.
/// </summary>
public class SessionCurrentUser : ICurrentUser
{
    private const string Key = "NguoiDung";

    private const string HandoffCookie = "dn-chuyen";

    /// <summary>Nguoi dang nhap trong request hien tai, null neu chua dang nhap.</summary>
    public static SignedInUser Get()
    {
        var ctx = HttpContext.Current;
        if (ctx == null || ctx.Session == null) return null;
        var user = ctx.Session[Key] as SignedInUser;
        return user ?? AdoptHandoff(ctx);
    }

    /// <summary>
    /// Dang nhap xong: HUY phien cu va bat dau phien moi voi ma moi (chong "co dinh phien" - session fixation).
    /// Nguoi dung + thong bao duoc chuyen sang phien moi qua 1 ma ngau nhien dung 1 lan, song 1 phut
    /// (cookie HttpOnly + bo nho may chu). Goi SAU khi da gop gio Session vao CSDL.
    /// </summary>
    public static void SignInWithNewSession(SignedInUser user, string flash)
    {
        var ctx = HttpContext.Current;
        string token = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
        HttpRuntime.Cache.Insert(HandoffCookie + token, new object[] { user, flash }, null,
                                 DateTime.UtcNow.AddMinutes(1), System.Web.Caching.Cache.NoSlidingExpiration);

        ctx.Items[HandoffCookie] = true;   // phien nay da huy: khong nhan lai ma trong chinh request nay
        ctx.Session.Clear();
        ctx.Session.Abandon();
        // Xoa cookie ma phien cu -> request ke tiep duoc cap ma phien moi
        ctx.Response.Cookies.Add(new HttpCookie("ASP.NET_SessionId", "") { Expires = DateTime.UtcNow.AddYears(-1), HttpOnly = true });
        ctx.Response.Cookies.Add(new HttpCookie(HandoffCookie, token) { HttpOnly = true, Secure = ctx.Request.IsSecureConnection });
    }

    /// <summary>Request dau tien cua phien moi: nhan nguoi dung tu ma chuyen giao (chi 1 lan).</summary>
    private static SignedInUser AdoptHandoff(HttpContext ctx)
    {
        // Luu y: cookie vua them vao Response cung hien trong Request.Cookies cua CHINH request nay,
        // nen phai bo qua request vua dang nhap (phien cu da huy) - chi request ke tiep moi nhan ma.
        if (ctx.Items[HandoffCookie] != null) return null;
        var cookie = ctx.Request.Cookies[HandoffCookie];
        if (cookie == null || string.IsNullOrEmpty(cookie.Value)) return null;
        var payload = HttpRuntime.Cache.Remove(HandoffCookie + cookie.Value) as object[];
        ctx.Response.Cookies.Add(new HttpCookie(HandoffCookie, "") { Expires = DateTime.UtcNow.AddYears(-1), HttpOnly = true });
        if (payload == null) return null;

        var user = (SignedInUser)payload[0];
        ctx.Session[Key] = user;
        if (payload[1] != null) ctx.Session[Flash.Key] = payload[1];
        return user;
    }

    public static void SignIn(SignedInUser user)
    {
        HttpContext.Current.Session[Key] = user;
    }

    /// <summary>Chi xoa nguoi dung (giu Session de con dung tiep trong request).</summary>
    public static void Forget()
    {
        HttpContext.Current.Session.Remove(Key);
    }

    /// <summary>Dang xuat: xoa nguoi dung va huy ca phien.</summary>
    public static void SignOut()
    {
        var session = HttpContext.Current.Session;
        session.Remove(Key);
        session.Abandon();
    }

    /// <summary>Chi cho phep quay ve duong dan trong trang web (chong chuyen huong sang trang la).</summary>
    public static bool IsLocalUrl(string url)
    {
        return !string.IsNullOrEmpty(url) && url.StartsWith("/") && !url.StartsWith("//") && !url.StartsWith("/\\");
    }

    // ----- ICurrentUser (truyen vao Use Case khi can) -----
    public bool IsAuthenticated { get { return Get() != null; } }
    public string Username { get { var u = Get(); return u == null ? null : u.Username; } }
    public string FullName { get { var u = Get(); return u == null ? null : u.FullName; } }
    public bool IsAdmin { get { var u = Get(); return u != null && u.IsAdmin; } }
    public System.Collections.Generic.IReadOnlyCollection<string> AllowedMenus
    {
        get
        {
            var u = Get();
            return u != null && u.AllowedMenus != null ? (System.Collections.Generic.IReadOnlyCollection<string>)u.AllowedMenus : new string[0];
        }
    }
    public bool HasMenu(string menuCode)
    {
        var u = Get();
        return u != null && u.HasMenu(menuCode);
    }
}
