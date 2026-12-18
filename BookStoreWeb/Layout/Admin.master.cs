using System;
using System.Web;

public partial class AdminMaster : System.Web.UI.MasterPage
{
    protected string UserName;
    protected string Initial;

    protected void Page_PreRender(object sender, EventArgs e)
    {
        var u = SessionCurrentUser.Get();
        UserName = u == null ? "" : (string.IsNullOrWhiteSpace(u.FullName) ? u.Username : u.FullName);
        Initial = UserName.Length > 0 ? UserName.Substring(0, 1).ToUpperInvariant() : "?";

        string flash = Response.IsRequestBeingRedirected ? null : Session[Flash.Key] as string;
        if (flash != null)
        {
            litFlash.Text = Server.HtmlEncode(flash);
            Session.Remove(Flash.Key);
        }
    }

    /// <summary>Render danh sach menu ben trai theo quyen cua tai khoan dang dang nhap (doc tu CSDL AdminMenus).</summary>
    protected string RenderNav()
    {
        var menus = CompositionRoot.AccountAdmin.GetMyMenus();
        if (menus == null || menus.Count == 0) return "";
        var sb = new System.Text.StringBuilder();
        for (int i = 0; i < menus.Count; i++)
        {
            var m = menus[i];
            sb.Append(NavLink(m.Url, m.Icon, m.Title, true));
        }
        return sb.ToString();
    }

    /// <summary>Muc menu ben trai; ready = false thi hien "sap co" (chua lam).</summary>
    protected string NavLink(string path, string icon, string text, bool ready)
    {
        string current = Request.AppRelativeCurrentExecutionFilePath;
        bool on = current.Equals(path, StringComparison.OrdinalIgnoreCase)
               || (path == "~/admin/Books.aspx" && current.Equals("~/admin/BookEdit.aspx", StringComparison.OrdinalIgnoreCase))
               || (path == "~/admin/Orders.aspx" && current.Equals("~/admin/OrderDetail.aspx", StringComparison.OrdinalIgnoreCase))
               || (path == "~/admin/Accounts.aspx" && current.Equals("~/admin/Permissions.aspx", StringComparison.OrdinalIgnoreCase));
        if (!ready)
            return "<span class=\"admin-nav__item is-soon\" title=\"Sắp có\"><span aria-hidden=\"true\">" + icon + "</span>" + text + "<small>sắp có</small></span>";
        return "<a class=\"admin-nav__item" + (on ? " is-on" : "") + "\" href=\"" + ResolveUrl(path) + "\"" + (on ? " aria-current=\"page\"" : "") + ">"
             + "<span aria-hidden=\"true\">" + icon + "</span>" + HttpUtility.HtmlEncode(text) + "</a>";
    }

    protected void lnkLogout_Click(object sender, EventArgs e)
    {
        SessionCurrentUser.SignOut();
        Response.Redirect("~/Login.aspx", false);
        Context.ApplicationInstance.CompleteRequest();
    }
}
