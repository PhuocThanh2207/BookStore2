using System;
using System.Web;

public partial class ForgotPasswordPage : BasePage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack && CurrentUser != null) Response.Redirect("~/Account.aspx#mat-khau", true);
    }

    protected void btnSend_Click(object sender, EventArgs e)
    {
        if (!IsValid) return;
        var result = CompositionRoot.PasswordReset.RequestCode(txtEmail.Text);
        if (!result.IsSuccess)
        {
            litMsg.Text = "<div class=\"alert alert--danger form-alert\" role=\"alert\">" + Server.HtmlEncode(result.Error) + "</div>";
            return;
        }
        // Cung 1 thong bao du email co that hay khong; chuyen sang buoc nhap ma
        Flash.Set(result.Value);
        Response.Redirect("~/ResetPassword.aspx?email=" + HttpUtility.UrlEncode(txtEmail.Text.Trim()), false);
        Context.ApplicationInstance.CompleteRequest();
    }
}
