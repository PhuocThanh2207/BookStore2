using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using BookStore.Application.Features.Catalog;

/// <summary>
/// Sinh doan HTML dung lai o nhieu trang: the sach, thanh phan trang, thanh sap xep.
/// Moi chuoi tu CSDL / nguoi dung deu qua HtmlEncode.
/// LUU Y: App_Code bien dich bang C# 5 (khong dung =>, ?., $"").
/// </summary>
public static class Html
{
    private static string E(object s) { return HttpUtility.HtmlEncode(s == null ? "" : s.ToString()); }

    private static string Url(string virtualPath) { return VirtualPathUtility.ToAbsolute(virtualPath); }

    /// <summary>
    /// The sach. Ca the bam duoc (link o ten sach phu kin the bang ::after),
    /// nut "+ Gio" nam tren cung, goi API bang Ajax (Layout/js/cart.js).
    /// isNew = true: hien chip "Moi" thay cho luot xem.
    /// </summary>
    public static string BookCard(BookCardDto b, bool isNew)
    {
        string href = Url("~/ViewBook.aspx") + "?id=" + b.Id;
        var sb = new StringBuilder();
        sb.Append("<article class=\"book-card\">");
        sb.Append("<div class=\"book-card__media\"><div class=\"book3d\"><div class=\"book3d__cover\">");
        sb.Append("<img src=\"").Append(E(Url(Format.CoverUrl(b.Image)))).Append("\" alt=\"\" loading=\"lazy\" />");
        sb.Append("</div></div></div>");
        sb.Append("<div class=\"book-card__meta\"><span class=\"chip chip--").Append(E(b.LevelCode)).Append("\">")
          .Append(E(b.CategoryName)).Append("</span>");
        if (b.Stock <= 0) sb.Append("<span class=\"chip chip--out\">Hết hàng</span>");
        else if (isNew) sb.Append("<span class=\"chip chip--new\">Mới</span>");
        else sb.Append("<span class=\"muted\" style=\"font-size:var(--fs-xs)\">").Append(b.Views).Append(" lượt xem</span>");
        sb.Append("</div>");
        sb.Append("<a class=\"book-card__title\" href=\"").Append(E(href)).Append("\">").Append(E(b.Title)).Append("</a>");
        sb.Append("<div class=\"book-card__foot\"><span class=\"price\">").Append(E(Format.Money(b.Price))).Append("</span>");
        if (b.Stock > 0 && !IsAdmin())
            sb.Append("<button type=\"button\" class=\"btn btn--cta btn--sm js-add-cart\" data-book=\"").Append(b.Id)
              .Append("\" aria-label=\"Thêm ").Append(E(b.Title)).Append(" vào giỏ\">+ Giỏ</button>");
        sb.Append("</div></article>");
        return sb.ToString();
    }

    public static string BookCard(BookCardDto b) { return BookCard(b, false); }

    private static bool IsAdmin()
    {
        var u = SessionCurrentUser.Get();
        return u != null && u.IsAdmin;
    }

    public static string BookGrid(IEnumerable<BookCardDto> books) { return BookGrid(books, false); }

    public static string BookGrid(IEnumerable<BookCardDto> books, bool isNew)
    {
        var sb = new StringBuilder("<div class=\"grid-books\">");
        foreach (var b in books) sb.Append(BookCard(b, isNew));
        return sb.Append("</div>").ToString();
    }

    /// <summary>
    /// Thanh phan trang: « 1 … 4 [5] 6 … 12 ».
    /// pageUrl(n) tra ve link toi trang n (da giu cac tham so khac).
    /// </summary>
    public static string Pager(int page, int pageCount, Func<int, string> pageUrl)
    {
        if (pageCount <= 1) return "";
        var sb = new StringBuilder("<nav class=\"pager\" aria-label=\"Phân trang\">");
        if (page > 1) sb.Append(Link(pageUrl(page - 1), "‹", "Trang trước"));

        int from = Math.Max(1, page - 2), to = Math.Min(pageCount, page + 2);
        if (from > 1) { sb.Append(Link(pageUrl(1), "1", null)); if (from > 2) sb.Append("<em>…</em>"); }
        for (int i = from; i <= to; i++)
        {
            if (i == page) sb.Append("<span aria-current=\"page\">").Append(i).Append("</span>");
            else sb.Append(Link(pageUrl(i), i.ToString(), null));
        }
        if (to < pageCount) { if (to < pageCount - 1) sb.Append("<em>…</em>"); sb.Append(Link(pageUrl(pageCount), pageCount.ToString(), null)); }

        if (page < pageCount) sb.Append(Link(pageUrl(page + 1), "›", "Trang sau"));
        return sb.Append("</nav>").ToString();
    }

    private static string Link(string href, string text, string label)
    {
        return "<a href=\"" + E(href) + "\"" + (label == null ? "" : " aria-label=\"" + label + "\"") + ">" + text + "</a>";
    }

    private static readonly string[][] SortOptions =
    {
        new[] { "",          "Mặc định" },
        new[] { "moi",       "Mới nhất" },
        new[] { "xem-nhieu", "Xem nhiều" },
        new[] { "gia-tang",  "Giá thấp → cao" },
        new[] { "gia-giam",  "Giá cao → thấp" }
    };

    /// <summary>Hang nut sap xep; sortUrl(code) tra ve link (ve trang 1).</summary>
    public static string SortBar(string current, Func<string, string> sortUrl)
    {
        var sb = new StringBuilder("<div class=\"sortbar\" role=\"group\" aria-label=\"Sắp xếp\"><span class=\"muted\">Sắp xếp:</span>");
        foreach (var o in SortOptions)
        {
            bool on = string.Equals(o[0], current ?? "", StringComparison.OrdinalIgnoreCase);
            sb.Append("<a class=\"sortbar__opt").Append(on ? " is-on" : "").Append("\" href=\"").Append(E(sortUrl(o[0]))).Append("\"")
              .Append(on ? " aria-current=\"true\"" : "").Append(">").Append(o[1]).Append("</a>");
        }
        return sb.Append("</div>").ToString();
    }

    /// <summary>Ghep query string: bo tham so rong. Query("~/BookLists.aspx", "id", 5, "page", 2)</summary>
    public static string Query(string virtualPath, params object[] pairs)
    {
        var sb = new StringBuilder(Url(virtualPath));
        char sep = '?';
        for (int i = 0; i + 1 < pairs.Length; i += 2)
        {
            string v = pairs[i + 1] == null ? "" : pairs[i + 1].ToString();
            if (v.Length == 0 || (pairs[i].ToString() == "page" && v == "1")) continue;
            sb.Append(sep).Append(pairs[i]).Append('=').Append(HttpUtility.UrlEncode(v));
            sep = '&';
        }
        return sb.ToString();
    }

    /// <summary>Doc so nguyen tu query string, sai thi tra mac dinh.</summary>
    public static int IntParam(HttpRequest req, string name, int fallback)
    {
        int v;
        return int.TryParse(req.QueryString[name], out v) ? v : fallback;
    }
}
