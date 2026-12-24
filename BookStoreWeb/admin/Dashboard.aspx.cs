using System;
using System.Globalization;
using System.Text;

/// <summary>Trang Thong ke (R19): so lieu do JavaScript lay tu GET api/admin/dashboard; ho tro xuat CSV Excel (?export=csv).</summary>
public partial class AdminDashboardPage : AdminPage
{
    protected override string RequiredMenuCode { get { return "dashboard"; } }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["export"] != "csv") return;
        DateTime f, t;
        DateTime? df = null, dt = null;
        if (DateTime.TryParseExact(Request.QueryString["from"] ?? "", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out f)) df = f;
        if (DateTime.TryParseExact(Request.QueryString["to"] ?? "", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out t)) dt = t;
        var res = CompositionRoot.Reports.Dashboard(df, dt);
        if (!res.IsSuccess) return;
        var d = res.Value;
        var sb = new StringBuilder();
        sb.AppendLine("BAO CAO DOANH THU," + d.From.ToString("dd/MM/yyyy") + " - " + d.To.ToString("dd/MM/yyyy"));
        sb.AppendLine("Tong doanh thu," + d.Kpis.RevenueInRange.ToString("0"));
        sb.AppendLine("Don giao thanh cong," + d.Kpis.DeliveredInRange);
        sb.AppendLine("Tong don dat," + d.Kpis.OrdersInRange);
        sb.AppendLine();
        sb.AppendLine("Ngay,SoDonGiao,DoanhThu");
        foreach (var p in d.Daily)
            sb.Append("\"").Append(p.Label).Append("\",").Append(p.Orders).Append(',').AppendLine(p.Revenue.ToString("0"));
        sb.AppendLine();
        sb.AppendLine("TopSach,DanhMuc,SoCuon,DoanhThu");
        foreach (var b in d.TopBooks)
            sb.Append("\"").Append((b.Title ?? "").Replace("\"", "\"\"")).Append("\",\"")
              .Append((b.CategoryName ?? "").Replace("\"", "\"\"")).Append("\",")
              .Append(b.Quantity).Append(',').AppendLine(b.Revenue.ToString("0"));

        Response.Clear();
        Response.ContentType = "text/csv; charset=utf-8";
        Response.AddHeader("Content-Disposition", "attachment; filename=thong-ke-" + d.From.ToString("yyyyMMdd") + "-" + d.To.ToString("yyyyMMdd") + ".csv");
        Response.BinaryWrite(Encoding.UTF8.GetPreamble());
        Response.BinaryWrite(Encoding.UTF8.GetBytes(sb.ToString()));
        Response.End();
    }
}
