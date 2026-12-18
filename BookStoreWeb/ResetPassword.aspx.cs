using System;

public partial class ResetPasswordPage : BasePage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;
        string email = Request.QueryString["email"];
        if (!string.IsNullOrEmpty(email) && email.Length <= 100) txtEmail.Text = email;

        // Chua cau hinh Gmail: chi bao cho nguoi dang chay tren may nay biet email nam o dau
        if (!CompositionRoot.RealEmail && Request.IsLocal)
            litDev.Text = "<div class=\"alert alert--info form-alert\">Chế độ thử: chưa cấu hình Gmail nên email được lưu thành file <b>.eml</b> trong "
                        + "<code>BookStoreWeb/App_Data/Mail</code>. Mở file mới nhất để lấy mã.</div>";
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        if (!IsValid) return;
        var result = CompositionRoot.PasswordReset.Reset(txtEmail.Text, txtOtp.Text, txtPass.Text);
        if (!result.IsSuccess)
        {
            litMsg.Text = "<div class=\"alert alert--danger form-alert\" role=\"alert\">" + Server.HtmlEncode(result.Error) + "</div>";
            txtOtp.Text = "";
            return;
        }
        Flash.Set("Đã đặt mật khẩu mới. Bạn đăng nhập bằng mật khẩu mới nhé.");
        Response.Redirect("~/Login.aspx", false);
        Context.ApplicationInstance.CompleteRequest();
    }
}
