using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI.WebControls;
using BookStore.Application.Features.Admin;

public partial class AdminPermissionsPage : AdminPage
{
    protected override string RequiredMenuCode { get { return "accounts"; } }

    protected string TargetUsername;
    protected string TargetFullName;
    protected string TargetEmail;
    protected bool TargetIsMe;

    protected void Page_Load(object sender, EventArgs e)
    {
        TargetUsername = (Request.QueryString["user"] ?? "").Trim();
        if (string.IsNullOrEmpty(TargetUsername))
        {
            ShowAlert("danger", "Thiếu tên tài khoản cần phân quyền.");
            return;
        }
        if (!IsPostBack) Bind();
        else LoadHeaderOnly();
    }

    private void LoadHeaderOnly()
    {
        var r = CompositionRoot.AccountAdmin.GetPermissions(TargetUsername);
        if (!r.IsSuccess) return;
        TargetUsername = r.Value.Username;
        TargetFullName = string.IsNullOrWhiteSpace(r.Value.FullName) ? r.Value.Username : r.Value.FullName;
        TargetEmail = r.Value.Email;
        TargetIsMe = r.Value.IsMe;
    }

    private void Bind()
    {
        var r = CompositionRoot.AccountAdmin.GetPermissions(TargetUsername);
        if (!r.IsSuccess)
        {
            phForm.Visible = false;
            ShowAlert("danger", HttpUtility.HtmlEncode(r.Error));
            return;
        }
        var dto = r.Value;
        TargetUsername = dto.Username;
        TargetFullName = string.IsNullOrWhiteSpace(dto.FullName) ? dto.Username : dto.FullName;
        TargetEmail = dto.Email;
        TargetIsMe = dto.IsMe;

        phForm.Visible = true;
        rptMenus.DataSource = dto.Menus;
        rptMenus.DataBind();
    }

    protected void rptMenus_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem) return;
        var menu = (AdminMenuDto)e.Item.DataItem;
        if (TargetIsMe && string.Equals(menu.Code, "accounts", StringComparison.OrdinalIgnoreCase))
        {
            var chk = (CheckBox)e.Item.FindControl("chkMenu");
            var note = (Literal)e.Item.FindControl("litNote");
            chk.Checked = true;
            chk.Enabled = false;
            note.Text = "<small class=\"perm-item__lock\">Không thể tự bỏ quyền mục này</small>";
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        var selected = new List<string>();
        for (int i = 0; i < rptMenus.Items.Count; i++)
        {
            var item = rptMenus.Items[i];
            var hf = (HiddenField)item.FindControl("hfCode");
            var chk = (CheckBox)item.FindControl("chkMenu");
            if (hf == null || chk == null) continue;
            if (chk.Checked || (TargetIsMe && string.Equals(hf.Value, "accounts", StringComparison.OrdinalIgnoreCase)))
                selected.Add(hf.Value);
        }

        var r = CompositionRoot.AccountAdmin.SavePermissions(TargetUsername, selected);
        if (r.IsSuccess)
        {
            // Neu dang sua chinh minh, lam moi ngay Session de thanh menu cap nhat tuc thi
            if (TargetIsMe)
            {
                var refreshed = CompositionRoot.Accounts.Refresh(CurrentUser.Username);
                if (refreshed != null) SessionCurrentUser.SignIn(refreshed);
            }
            ShowAlert("success", HttpUtility.HtmlEncode(r.Value));
        }
        else
        {
            ShowAlert("danger", HttpUtility.HtmlEncode(r.Error));
        }
        Bind();
    }

    private void ShowAlert(string kind, string html)
    {
        litMsg.Text = "<div class=\"alert alert--" + kind + "\" role=\"status\">" + html + "</div>";
    }
}
