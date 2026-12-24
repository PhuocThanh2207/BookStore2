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
}
