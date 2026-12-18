using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using BookStore.Application.Features.Orders;

public partial class OrdersPage : ShopperPage
{
    private const int PageSize = 10;

    private static readonly string[][] Tabs =
    {
        new[] { "",             "Tất cả" },
        new[] { "cho-xac-nhan", "Chờ xác nhận" },
        new[] { "dang-xu-ly",   "Đang xử lý" },
        new[] { "da-giao",      "Đã giao" },
        new[] { "da-huy",       "Đã hủy" }
    };

    protected void Page_Load(object sender, EventArgs e)
    {
        var data = CompositionRoot.Orders.GetMyOrders(Request.QueryString["loc"], Html.IntParam(Request, "page", 1), PageSize);

        var tabs = new StringBuilder();
        foreach (var t in Tabs)
        {
            bool on = t[0] == data.Filter;
            int n;
            data.Counts.TryGetValue(t[0], out n);
            tabs.Append("<a class=\"order-tab").Append(on ? " is-on" : "").Append("\" href=\"")
                .Append(Html.Query("~/Orders.aspx", "loc", t[0])).Append("\"").Append(on ? " aria-current=\"page\"" : "").Append(">")
                .Append(t[1]).Append(" <span class=\"order-tab__n\">").Append(n).Append("</span></a>");
        }
        litTabs.Text = tabs.ToString();

        rptOrders.DataSource = data.Orders;
        rptOrders.DataBind();
        rptOrders.Visible = data.Orders.Count > 0;
        phEmpty.Visible = data.Orders.Count == 0;
        litEmpty.Text = data.Filter == "" ? "Bạn chưa có đơn hàng nào" : "Không có đơn nào ở mục này";
        litPager.Text = Html.Pager(data.Page, data.PageCount, n => Html.Query("~/Orders.aspx", "loc", data.Filter, "page", n));
    }

    protected string Covers(object covers)
    {
        var sb = new StringBuilder();
        foreach (var img in (IEnumerable<string>)covers)
            sb.Append("<img src=\"").Append(HttpUtility.HtmlAttributeEncode(ResolveUrl(Format.CoverUrl(img)))).Append("\" alt=\"\" loading=\"lazy\" />");
        return sb.ToString();
    }
}
