using System;

public partial class AdminAuditLogsPage : AdminPage
{
    protected override string RequiredMenuCode { get { return "audit"; } }
    private const int PageSize = 25;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;
        string q = Request.QueryString["q"] ?? "";
        txtKey.Text = q;
        var data = CompositionRoot.AuditLogs.List(q, Html.IntParam(Request, "page", 1), PageSize);
        rptRows.DataSource = data.Items;
        rptRows.DataBind();
        phEmpty.Visible = data.Items.Count == 0;
        litPager.Text = Html.Pager(data.Page, data.PageCount, n => Html.Query("~/admin/AuditLogs.aspx", "q", q, "page", n));
    }

    protected void btnFind_Click(object sender, EventArgs e)
    {
        Response.Redirect(Html.Query("~/admin/AuditLogs.aspx", "q", txtKey.Text.Trim()), false);
        Context.ApplicationInstance.CompleteRequest();
    }
}
