using System.Web;
using BookStore.Application.Abstractions.Services;

/// <summary>
/// ADAPTER cua ISiteLinks: link day du theo dia chi trang dang chay (localhost:8086 khi thu,
/// ten mien that khi dua len mang). Neu Web.config co "Site:Url" thi uu tien gia tri do.
/// LUU Y: App_Code bien dich bang C# 5.
/// </summary>
public class SiteLinks : ISiteLinks
{
    private readonly string _configured;

    public SiteLinks(string configuredBaseUrl)
    {
        _configured = string.IsNullOrWhiteSpace(configuredBaseUrl) ? null : configuredBaseUrl.TrimEnd('/') + "/";
    }

    public string Absolute(string relativePath)
    {
        string baseUrl = _configured;
        if (baseUrl == null)
        {
            var ctx = HttpContext.Current;
            baseUrl = ctx == null
                ? "http://localhost/"
                : ctx.Request.Url.GetLeftPart(System.UriPartial.Authority) + VirtualPathUtility.ToAbsolute("~/");
        }
        return baseUrl + (relativePath ?? "").TrimStart('/');
    }
}
