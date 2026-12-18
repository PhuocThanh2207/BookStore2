using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI.WebControls;
using BookStore.Application.Features.Admin;

public partial class AdminCategoriesPage : AdminPage
{
    protected override string RequiredMenuCode { get { return "categories"; } }
    /// <summary>Dang xem cac cap hoc (goc) hay cac lop cua 1 cap.</summary>
    protected bool IsRoot { get { return ParentId == 0; } }

    private long ParentId
    {
        get { long v; return long.TryParse(ddlParent.SelectedValue, out v) ? v : 0; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;
        ddlParent.Items.Add(new ListItem("Các cấp học (gốc)", "0"));
        foreach (var level in CompositionRoot.CategoryAdmin.List(0))
            ddlParent.Items.Add(new ListItem("— " + level.Name, level.Id.ToString()));
        string p = Request.QueryString["parent"];
        if (p != null && ddlParent.Items.FindByValue(p) != null) ddlParent.SelectedValue = p;
        Bind();
    }

    private void Bind()
    {
        var rows = CompositionRoot.CategoryAdmin.List(ParentId);
        rptRows.DataSource = rows;
        rptRows.DataBind();
        phEmpty.Visible = rows.Count == 0;
    }

    protected void ddlParent_Changed(object sender, EventArgs e)
    {
        pnlEdit.Visible = false;
        Bind();
    }

    protected void btnNew_Click(object sender, EventArgs e)
    {
        hfId.Value = "0";
        txtName.Text = "";
        txtPos.Text = CompositionRoot.CategoryAdmin.NextPosition(ParentId).ToString();
        chkHidden.Checked = false;
        litEditTitle.Text = IsRoot ? "Thêm cấp học" : "Thêm lớp vào " + HttpUtility.HtmlEncode(ddlParent.SelectedItem.Text.TrimStart('—', ' '));
        pnlEdit.Visible = true;
        txtName.Focus();
    }

    protected void rptRows_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        long id;
        if (!long.TryParse(e.CommandArgument as string, out id)) return;
        if (e.CommandName == "edit")
        {
            var c = CompositionRoot.CategoryAdmin.Get(id);
            if (c == null) return;
            hfId.Value = c.Id.ToString();
            txtName.Text = c.Name;
            txtPos.Text = c.Position.ToString();
            chkHidden.Checked = c.IsHidden;
            litEditTitle.Text = "Sửa “" + HttpUtility.HtmlEncode(c.Name) + "”";
            pnlEdit.Visible = true;
        }
        else if (e.CommandName == "delete")
        {
            ShowBulk(CompositionRoot.CategoryAdmin.Delete(new[] { id }));
            Bind();
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        Validate("cat");
        if (!IsValid) return;
        var result = CompositionRoot.CategoryAdmin.Save(new CategorySaveRequest
        {
            Id = long.Parse(hfId.Value),
            ParentId = ParentId,
            Name = txtName.Text,
            Position = int.Parse(txtPos.Text),
            IsHidden = chkHidden.Checked
        });
        if (!result.IsSuccess) { Msg("danger", result.Error); return; }
        pnlEdit.Visible = false;
        Msg("success", "Đã lưu danh mục “" + txtName.Text.Trim() + "”.");
        Bind();
    }

    protected void btnCancelEdit_Click(object sender, EventArgs e)
    {
        pnlEdit.Visible = false;
    }

    protected void btnBulkDelete_Click(object sender, EventArgs e)
    {
        var ids = new List<long>();
        foreach (RepeaterItem item in rptRows.Items)
            if (((CheckBox)item.FindControl("chk")).Checked)
                ids.Add(long.Parse(((HiddenField)item.FindControl("hfRowId")).Value));
        if (ids.Count == 0) { Msg("warning", "Bạn chưa chọn dòng nào."); return; }
        ShowBulk(CompositionRoot.CategoryAdmin.Delete(ids));
        Bind();
    }

    private void ShowBulk(BookStore.Application.Common.Result<BulkResult> r)
    {
        if (!r.IsSuccess) { Msg("danger", r.Error); return; }
        string text = r.Value.Done > 0 ? "Đã xóa " + r.Value.Done + " danh mục." : "Không xóa được danh mục nào.";
        if (r.Value.Skipped.Count > 0) text += " Giữ lại: " + string.Join("; ", r.Value.Skipped) + ".";
        Msg(r.Value.Skipped.Count > 0 ? "warning" : "success", text);
    }

    private void Msg(string kind, string text)
    {
        litMsg.Text = "<div class=\"alert alert--" + kind + "\" role=\"status\">" + HttpUtility.HtmlEncode(text) + "</div>";
    }
}
