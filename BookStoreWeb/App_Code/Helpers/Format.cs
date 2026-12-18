using System.Globalization;

/// <summary>Dinh dang hien thi dung chung cho trang .aspx (chi la giao dien, khong co luat nghiep vu).</summary>
public static class Format
{
    private static readonly CultureInfo Vi = new CultureInfo("vi-VN");

    /// <summary>10000 -> "10.000đ"</summary>
    public static string Money(object amount)
    {
        return System.Convert.ToDecimal(amount).ToString("#,0", Vi) + "đ";
    }

    /// <summary>
    /// Duong dan file tinh kem ?v=ngay-sua (vd. Style.css?v=6389...) de trinh duyet
    /// tai lai ngay khi file CSS / JS duoc sua, khong dung ban cu trong bo nho dem.
    /// </summary>
    public static string Asset(string virtualPath)
    {
        var ctx = System.Web.HttpContext.Current;
        string physical = ctx.Server.MapPath(virtualPath);
        long version = System.IO.File.Exists(physical) ? System.IO.File.GetLastWriteTimeUtc(physical).Ticks : 0;
        return System.Web.VirtualPathUtility.ToAbsolute(virtualPath) + "?v=" + version.ToString();
    }

    /// <summary>Ten file anh bia -> duong dan; thieu anh thi dung noimage.png</summary>
    public static string CoverUrl(object image)
    {
        string file = image as string;
        return "~/uploads/iconpages/" + (string.IsNullOrWhiteSpace(file) ? "noimage.png" : file);
    }
}
