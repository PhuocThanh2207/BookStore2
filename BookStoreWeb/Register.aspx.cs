using System;
using System.Web;
using BookStore.Application.Features.Accounts;

public partial class RegisterPage : BasePage
{
    protected string LoginUrl;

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
        LoginUrl = ResolveUrl("~/Login.aspx") + (ReturnUrl == null ? "" : "?returnUrl=" + HttpUtility.UrlEncode(ReturnUrl));
        if (!IsPostBack && CurrentUser != null) Response.Redirect("~/Account.aspx", true);
    }

    protected void btnRegister_Click(object sender, EventArgs e)
    {
        if (!IsValid) return;   // kiem tra lai o may chu (tat JavaScript van an toan)

        var result = CompositionRoot.Accounts.Register(new RegisterRequest
        {
            Username = txtUser.Text,
            Password = txtPass.Text,
            FullName = txtName.Text,
            Email = txtEmail.Text,
            Phone = txtPhone.Text,
            Address = txtAddress.Text
        });

        if (!result.IsSuccess)
        {
            litAlert.Text = "<div class=\"alert alert--danger form-alert\" role=\"alert\">" + Server.HtmlEncode(result.Error) + "</div>";
            return;
        }

        SessionCurrentUser.SignIn(result.Value);
        SessionCurrentUser.SignInWithNewSession(result.Value, MergeCart());   // ma phien moi
        Response.Redirect(ReturnUrl ?? ResolveUrl("~/Account.aspx?welcome=1"), false);
        Context.ApplicationInstance.CompleteRequest();
    }

    /// <summary>R5: gop gio Session (luc chua dang nhap) vao gio CSDL cua tai khoan.</summary>
    private string MergeCart()
    {
        var merged = CompositionRoot.Cart.MergeGuestCart();
        return merged.IsSuccess && merged.Value.Count > 0 ? string.Join(" ", merged.Value) : null;
    }
}
