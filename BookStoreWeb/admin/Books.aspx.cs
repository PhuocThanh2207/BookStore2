using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI.WebControls;
using BookStore.Application.Abstractions.Persistence;
using BookStore.Application.Features.Admin;

public partial class AdminBooksPage : AdminPage
{
    protected override string RequiredMenuCode { get { return "books"; } }
    private const int PageSize = 20;

    // Bo loc nam tren URL (?cat=&tt=&q=&page=) de link phan trang / F5 giu nguyen
    private long Cat { get { long v; return long.TryParse(Request.QueryString["cat"], out v) ? v : 0; } }
    private string Tt { get { return Request.QueryString["tt"] ?? ""; } }
    private string Q { get { return Request.QueryString["q"] ?? ""; } }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;
        FillCategories();
        if (ddlCat.Items.FindByValue(Cat.ToString()) != null) ddlCat.SelectedValue = Cat.ToString();
        if (ddlStatus.Items.FindByValue(Tt) != null) ddlStatus.SelectedValue = Tt;
        txtKey.Text = Q;
        Bind();
    }

    private void FillCategories()
    {
        ddlCat.Items.Add(new ListItem("Tất cả", "0"));
        foreach (var level in CompositionRoot.BookAdmin.Categories(0))
        {
            ddlCat.Items.Add(new ListItem(level.Name + " (cả cấp)", level.Id.ToString()));
            foreach (var g in CompositionRoot.BookAdmin.Categories(level.Id))
                ddlCat.Items.Add(new ListItem("\u00A0\u00A0\u00A0" + level.Name + " › " + g.Name, g.Id.ToString()));
        }
    }

    private static AdminBookStatus StatusOf(string code)
    {
        switch (code)
        {
            case "dang-ban": return AdminBookStatus.Visible;
            case "dang-an": return AdminBookStatus.Hidden;
            case "sap-het": return AdminBookStatus.LowStock;
            default: return AdminBookStatus.All;
        }
    }

    private void Bind()
    {
        var data = CompositionRoot.BookAdmin.List(new AdminBookFilter
        {
            CategoryId = Cat, Keyword = Q.TrimStart('#'), Status = StatusOf(Tt), Page = Html.IntParam(Request, "page", 1), PageSize = PageSize
        });
        rptRows.DataSource = data.Items;
        rptRows.DataBind();
        phEmpty.Visible = data.Items.Count == 0;
        litCount.Text = data.Total + " sách";
        litPager.Text = Html.Pager(data.Page, data.PageCount, n => Html.Query("~/admin/Books.aspx", "cat", Cat == 0 ? "" : Cat.ToString(), "tt", Tt, "q", Q, "page", n));
        litLow.Text = data.LowStockCount > 0 && Tt != "sap-het"
            ? "<div class=\"alert alert--warning\">⚠ <b>" + data.LowStockCount + " sách sắp hết hàng</b> (dưới 10 cuốn). <a href=\""
              + Html.Query("~/admin/Books.aspx", "tt", "sap-het") + "\">Xem danh sách →</a></div>"
            : "";
    }

    protected void btnFilter_Click(object sender, EventArgs e)
    {
        Response.Redirect(Html.Query("~/admin/Books.aspx", "cat", ddlCat.SelectedValue == "0" ? "" : ddlCat.SelectedValue,
                                     "tt", ddlStatus.SelectedValue, "q", txtKey.Text.Trim()), false);
        Context.ApplicationInstance.CompleteRequest();
    }

    protected void rptRows_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        long id;
        if (!long.TryParse(e.CommandArgument as string, out id)) return;
        Apply(e.CommandName, new[] { id });
    }

    protected void btnBulk_Click(object sender, EventArgs e)
    {
        var ids = new List<long>();
        foreach (RepeaterItem item in rptRows.Items)
            if (((CheckBox)item.FindControl("chk")).Checked)
                ids.Add(long.Parse(((HiddenField)item.FindControl("hfRowId")).Value));
        if (ids.Count == 0) { Msg("warning", "Bạn chưa chọn dòng nào."); Bind(); return; }
        Apply(((Button)sender).CommandName, ids);
    }

    private void Apply(string command, IEnumerable<long> ids)
    {
        if (command == "show" || command == "hide")
        {
            var r = CompositionRoot.BookAdmin.SetHidden(ids, command == "hide");
            if (r.IsSuccess) Msg("success", (command == "hide" ? "Đã ẩn " : "Đã hiện ") + r.Value + " sách.");
            else Msg("danger", r.Error);
        }
        else if (command == "delete")
        {
            var r = CompositionRoot.BookAdmin.Delete(ids);
            if (!r.IsSuccess) Msg("danger", r.Error);
            else
            {
                string text = r.Value.Done > 0 ? "Đã xóa " + r.Value.Done + " sách." : "Không xóa được sách nào.";
                if (r.Value.Skipped.Count > 0) text += " Giữ lại: " + string.Join("; ", r.Value.Skipped) + ".";
                Msg(r.Value.Skipped.Count > 0 ? "warning" : "success", text);
            }
        }
        Bind();
    }

    private void Msg(string kind, string text)
    {
        litMsg.Text = "<div class=\"alert alert--" + kind + "\" role=\"status\">" + HttpUtility.HtmlEncode(text) + "</div>";
    }
}
