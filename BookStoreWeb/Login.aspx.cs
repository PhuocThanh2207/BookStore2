using System;
using System.Web;

public partial class LoginPage : BasePage
{
    protected string RegisterUrl;

    private string ReturnUrl
    {
        get
        {
            string url = Request.QueryString["returnUrl"];
            return SessionCurrentUser.IsLocalUrl(url) ? url : null;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        RegisterUrl = ResolveUrl("~/Register.aspx") + (ReturnUrl == null ? "" : "?returnUrl=" + HttpUtility.UrlEncode(ReturnUrl));
        if (IsPostBack) return;

        if (Request.QueryString["denied"] == "1")
            ShowAlert("warning", "Trang này chỉ dành cho <b>quản trị viên</b>. Bạn đăng nhập bằng tài khoản quản trị nhé.");
        else if (CurrentUser != null)
            GoNext(CurrentUser.IsAdmin);   // da dang nhap roi thi khong can o lai trang nay
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        if (!IsValid) return;
        string ip = Request.UserHostAddress, name = txtUser.Text;
        string blocked = LoginThrottle.Check(ip, name);
        if (blocked != null) { ShowAlert("danger", Server.HtmlEncode(blocked)); return; }

        var result = CompositionRoot.Accounts.Login(name, txtPass.Text);
        if (!result.IsSuccess)
        {
            if (result.Error == BookStore.Application.Features.Accounts.AccountUseCases.WrongLogin) LoginThrottle.Failed(ip, name);
            ShowAlert("danger", Server.HtmlEncode(result.Error));
            txtPass.Focus();
            return;
        }
        LoginThrottle.Succeeded(ip, name);
        SessionCurrentUser.SignIn(result.Value);   // de gop gio Session (cua phien cu) vao CSDL
        string flash = MergeCart();
        SessionCurrentUser.SignInWithNewSession(result.Value, flash);
        GoNext(result.Value.IsAdmin);
    }

    /// <summary>Quan tri -> trang quan tri (tru khi dang quay ve 1 trang /admin); khach -> trang truoc do.</summary>
    private void GoNext(bool isAdmin)
    {
        string back = ReturnUrl;
        string adminRoot = ResolveUrl("~/admin/");
        string target;
        if (isAdmin)
            target = back != null && back.StartsWith(adminRoot, StringComparison.OrdinalIgnoreCase) ? back : ResolveUrl("~/admin/Default.aspx");
        else
            target = back != null && !back.StartsWith(adminRoot, StringComparison.OrdinalIgnoreCase) ? back : ResolveUrl("~/");
        Response.Redirect(target, false);
        Context.ApplicationInstance.CompleteRequest();
    }

    private void ShowAlert(string kind, string html)
    {
        litAlert.Text = "<div class=\"alert alert--" + kind + " form-alert\" role=\"alert\">" + html + "</div>";
    }

    /// <summary>R5: gop gio Session (luc chua dang nhap) vao gio CSDL cua tai khoan.</summary>
    private string MergeCart()
    {
        var merged = CompositionRoot.Cart.MergeGuestCart();
        return merged.IsSuccess && merged.Value.Count > 0 ? string.Join(" ", merged.Value) : null;
    }
}
