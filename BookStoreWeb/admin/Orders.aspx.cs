using System;
using System.Text;
using BookStore.Application.Features.Orders;

public partial class AdminOrdersPage : AdminPage
{
    protected override string RequiredMenuCode { get { return "orders"; } }
    private const int PageSize = 20;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;
        CompositionRoot.Payments.SyncTransfers();
        string loc = Request.QueryString["tt"] ?? "", q = Request.QueryString["q"] ?? "";
        txtKey.Text = q;
        var data = CompositionRoot.OrderAdmin.List(loc, q, Html.IntParam(Request, "page", 1), PageSize);

        var tabs = new StringBuilder();
        Tab(tabs, "", "Tất cả", data);
        for (int s = 0; s <= 5; s++) Tab(tabs, s.ToString(), OrderTexts.StatusNames[s], data);
        litTabs.Text = tabs.ToString();

        rptRows.DataSource = data.Items;
        rptRows.DataBind();
        phEmpty.Visible = data.Items.Count == 0;
        litPager.Text = Html.Pager(data.Page, data.PageCount, n => Html.Query("~/admin/Orders.aspx", "tt", data.Filter, "q", q, "page", n));
    }

    private static void Tab(StringBuilder sb, string code, string text, BookStore.Application.Features.Admin.AdminOrderListDto d)
    {
        bool on = code == d.Filter;
        int n;
        d.Counts.TryGetValue(code, out n);
        sb.Append("<a class=\"order-tab").Append(on ? " is-on" : "").Append("\" href=\"").Append(Html.Query("~/admin/Orders.aspx", "tt", code))
          .Append("\"").Append(on ? " aria-current=\"page\"" : "").Append(">").Append(text)
          .Append(" <span class=\"order-tab__n\">").Append(n).Append("</span></a>");
    }

    protected void btnFind_Click(object sender, EventArgs e)
    {
        Response.Redirect(Html.Query("~/admin/Orders.aspx", "tt", Request.QueryString["tt"], "q", txtKey.Text.Trim()), false);
        Context.ApplicationInstance.CompleteRequest();
    }

    protected void btnExport_Click(object sender, EventArgs e)
    {
        string loc = Request.QueryString["tt"] ?? "", q = Request.QueryString["q"] ?? "";
        var data = CompositionRoot.OrderAdmin.List(loc, q, 1, 5000);
        var sb = new StringBuilder();
        sb.AppendLine("MaDon,NgayDat,TaiKhoan,NguoiNhan,SoDienThoai,SoCuon,TongTien,PhuongThuc,ThanhToan,TrangThai");
        foreach (var o in data.Items)
        {
            sb.Append(o.Id).Append(',')
              .Append(Csv(o.CreatedAt.ToString("dd/MM/yyyy HH:mm"))).Append(',')
              .Append(Csv(o.Username)).Append(',')
              .Append(Csv(o.RecipientName)).Append(',')
              .Append(Csv(o.Phone)).Append(',')
              .Append(o.TotalQuantity).Append(',')
              .Append(o.Total.ToString("0")).Append(',')
              .Append(Csv(o.IsOnline ? "Chuyển khoản (QR)" : "COD")).Append(',')
              .Append(Csv(o.PaymentStatusName)).Append(',')
              .AppendLine(Csv(o.StatusName));
        }
        Response.Clear();
        Response.ContentType = "text/csv; charset=utf-8";
        Response.AddHeader("Content-Disposition", "attachment; filename=don-hang-" + DateTime.Now.ToString("yyyyMMdd-HHmm") + ".csv");
        Response.BinaryWrite(Encoding.UTF8.GetPreamble());
        Response.BinaryWrite(Encoding.UTF8.GetBytes(sb.ToString()));
        Response.End();
    }

    private static string Csv(string v)
    {
        v = v ?? "";
        return "\"" + v.Replace("\"", "\"\"") + "\"";
    }
}
