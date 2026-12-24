using System;
using System.Web;
using System.Web.UI.WebControls;

public partial class AdminReviewsPage : AdminPage
{
    protected override string RequiredMenuCode { get { return "reviews"; } }
    private const int PageSize = 20;

    protected string Filter;
    protected int Total;

    protected void Page_Load(object sender, EventArgs e)
    {
        Filter = (Request.QueryString["f"] ?? "").Trim().ToLowerInvariant();
        if (!IsPostBack) Bind();
    }

    private void Bind()
    {
        var data = CompositionRoot.Reviews.AdminList(Filter, Html.IntParam(Request, "page", 1), PageSize);
        Total = data.Total;
        rptRows.DataSource = data.Items;
        rptRows.DataBind();
        phEmpty.Visible = data.Items.Count == 0;
        litPager.Text = Html.Pager(data.Page, data.PageCount, n => Html.Query("~/admin/Reviews.aspx", "f", Filter, "page", n));
    }

    protected void rptRows_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        long id;
        if (!long.TryParse(e.CommandArgument as string, out id)) return;
        BookStore.Application.Common.Result<string> r;
        switch (e.CommandName)
        {
            case "hide": r = CompositionRoot.Reviews.SetHidden(id, true); break;
            case "show": r = CompositionRoot.Reviews.SetHidden(id, false); break;
            case "reply":
                var box = e.Item.FindControl("txtReply") as TextBox;
                r = CompositionRoot.Reviews.Reply(id, box == null ? "" : box.Text);
                break;
            default: return;
        }
        litMsg.Text = "<div class=\"alert alert--" + (r.IsSuccess ? "success" : "danger") + "\" role=\"status\">"
                    + HttpUtility.HtmlEncode(r.IsSuccess ? r.Value : r.Error) + "</div>";
        Bind();
    }
}
