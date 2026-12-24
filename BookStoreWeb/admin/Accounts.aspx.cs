using System;
using System.Web;
using System.Web.UI.WebControls;

public partial class AdminAccountsPage : AdminPage
{
    protected override string RequiredMenuCode { get { return "accounts"; } }
    private const int PageSize = 20;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) { txtKey.Text = Request.QueryString["q"]; Bind(); }
    }

    private void Bind()
    {
        string q = Request.QueryString["q"] ?? "";
        var data = CompositionRoot.AccountAdmin.List(q, Html.IntParam(Request, "page", 1), PageSize);
        rptRows.DataSource = data.Items;
        rptRows.DataBind();
        phEmpty.Visible = data.Items.Count == 0;
        litPager.Text = Html.Pager(data.Page, data.PageCount, n => Html.Query("~/admin/Accounts.aspx", "q", q, "page", n));
    }

    protected void btnFind_Click(object sender, EventArgs e)
    {
        Response.Redirect(Html.Query("~/admin/Accounts.aspx", "q", txtKey.Text.Trim()), false);
        Context.ApplicationInstance.CompleteRequest();
    }

    protected void rptRows_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        string user = e.CommandArgument as string;
        BookStore.Application.Common.Result<string> r;
        switch (e.CommandName)
        {
            case "lock": r = CompositionRoot.AccountAdmin.SetLocked(user, true); break;
            case "unlock": r = CompositionRoot.AccountAdmin.SetLocked(user, false); break;
            case "admin": r = CompositionRoot.AccountAdmin.SetAdmin(user, true); break;
            case "customer": r = CompositionRoot.AccountAdmin.SetAdmin(user, false); break;
            default: return;
        }
        litMsg.Text = "<div class=\"alert alert--" + (r.IsSuccess ? "success" : "danger") + "\" role=\"status\">"
                    + HttpUtility.HtmlEncode(r.IsSuccess ? r.Value : r.Error) + "</div>";
        Bind();
    }

    protected void btnCreateStaff_Click(object sender, EventArgs e)
    {
        var r = CompositionRoot.AccountAdmin.CreateStaff(new BookStore.Application.Features.Admin.CreateStaffRequest
        {
            Username = txtNewUser.Text,
            Password = txtNewPass.Text,
            FullName = txtNewName.Text,
            Email = txtNewEmail.Text,
            Phone = txtNewPhone.Text,
            Template = ddlTemplate.SelectedValue
        });
        litMsg.Text = "<div class=\"alert alert--" + (r.IsSuccess ? "success" : "danger") + "\" role=\"status\">"
                    + HttpUtility.HtmlEncode(r.IsSuccess ? r.Value : r.Error) + "</div>";
        if (r.IsSuccess)
        {
            txtNewUser.Text = ""; txtNewPass.Text = ""; txtNewName.Text = ""; txtNewEmail.Text = ""; txtNewPhone.Text = "";
        }
        Bind();
    }
}
