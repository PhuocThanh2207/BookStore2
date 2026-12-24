using System;
using System.Web;

public partial class SiteMaster : System.Web.UI.MasterPage
{
    /// <summary>Dang o trang chu thi to sang muc "Trang chu".</summary>
    protected bool IsHome
    {
        get { return Request.AppRelativeCurrentExecutionFilePath.Equals("~/Default.aspx", StringComparison.OrdinalIgnoreCase); }
    }

    /// <summary>Session key cua thong bao 1 lan, trang nao cung dat duoc: Session[SiteMaster.FlashKey] = "...".</summary>
    public const string FlashKey = Flash.Key;

    protected bool IsAdminUser;

    /// <summary>"guest" / "customer" / "admin" - khung chat biet ai dang dung.</summary>
    protected string ChatRole
    {
        get
        {
            var u = SessionCurrentUser.Get();
            return u == null ? "guest" : u.IsAdmin ? "admin" : "customer";
        }
    }
    protected string DisplayName;
    protected string Initial;

    /// <summary>Link dang nhap kem trang hien tai de dang nhap xong quay lai.</summary>
    protected string LoginUrl
    {
        get
        {
            string path = Request.AppRelativeCurrentExecutionFilePath;
            bool skip = path.Equals("~/Login.aspx", StringComparison.OrdinalIgnoreCase)
                     || path.Equals("~/Register.aspx", StringComparison.OrdinalIgnoreCase)
                     || path.Equals("~/Default.aspx", StringComparison.OrdinalIgnoreCase);
            return ResolveUrl("~/Login.aspx") + (skip ? "" : "?returnUrl=" + HttpUtility.UrlEncode(Request.RawUrl));
        }
    }

    protected void Page_PreRender(object sender, EventArgs e)
    {
        // Doc sau khi trang da xu ly su kien (dang nhap / dang xuat / sua ho so trong cung request)
        var user = SessionCurrentUser.Get();
        IsAdminUser = user != null && user.IsAdmin;
        phGuest.Visible = user == null;
        phUser.Visible = user != null;
        phCart.Visible = !IsAdminUser;
        phAdminLink.Visible = IsAdminUser;
        phOrdersLink.Visible = user != null && !IsAdminUser;
        phTrackOrder.Visible = user != null && !IsAdminUser;
        if (!IsAdminUser) litCartCount.Text = CompositionRoot.Cart.Count().ToString();

        // Thong bao 1 lan (flash) do trang truoc de lai, vd. sau khi gop gio luc dang nhap
        // (trang dang chuyen huong thi chua doc, de trang dich hien)
        string flash = Response.IsRequestBeingRedirected ? null : Session[FlashKey] as string;
        if (flash != null)
        {
            litFlash.Text = Server.HtmlEncode(flash);
            Session.Remove(FlashKey);
        }

        if (user != null)
        {
            DisplayName = IsAdminUser ? "Quản trị"
                        : string.IsNullOrWhiteSpace(user.FullName) ? user.Username : LastWord(user.FullName);
            Initial = DisplayName.Substring(0, 1).ToUpperInvariant();
        }
    }

    /// <summary>"Nguyen Van Khach" -> "Khach" cho gon thanh tren.</summary>
    private static string LastWord(string fullName)
    {
        var parts = fullName.Trim().Split(' ');
        return parts[parts.Length - 1];
    }

    protected void lnkLogout_Click(object sender, EventArgs e)
    {
        SessionCurrentUser.SignOut();
        Response.Redirect("~/", false);
        Context.ApplicationInstance.CompleteRequest();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;
        rptMenu.DataSource = CompositionRoot.Catalog.GetMenu();
        rptMenu.DataBind();
    }

    /// <summary>"Trung hoc co so" -> "THCS" cho gon thanh menu.</summary>
    protected static string ShortLevel(string name)
    {
        switch (name)
        {
            case "Trung học cơ sở": return "THCS";
            case "Trung học phổ thông": return "THPT";
            case "Sách tham khảo": return "Tham khảo";
            default: return name;
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        string q = txtSearch.Text.Trim();
        Response.Redirect("~/Search.aspx" + (q.Length > 0 ? "?q=" + HttpUtility.UrlEncode(q) : ""));
    }
}
