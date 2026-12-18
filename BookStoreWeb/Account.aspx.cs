using System;
using BookStore.Application.Features.Accounts;

public partial class AccountPage : CustomerPage
{
    protected ProfileDto Info;
    protected string Initial;

    protected void Page_Load(object sender, EventArgs e)
    {
        LoadProfile();
        if (IsPostBack) return;

        if (Request.QueryString["welcome"] == "1")
            litWelcome.Text = Alert("success", "Đã tạo tài khoản. Chào mừng <b>" + Server.HtmlEncode(Info.FullName) + "</b> đến Nhà Sách SGK!");
        FillForm();
    }

    private void LoadProfile()
    {
        Info = CompositionRoot.Accounts.GetProfile(CurrentUser.Username);
        string name = string.IsNullOrWhiteSpace(Info.FullName) ? Info.Username : Info.FullName.Trim();
        string[] parts = name.Split(' ');
        Initial = parts[parts.Length - 1].Substring(0, 1).ToUpperInvariant();
    }

    private void FillForm()
    {
        txtName.Text = Info.FullName;
        txtEmail.Text = Info.Email;
        txtPhone.Text = Info.Phone;
        txtAddress.Text = Info.Address;
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        Validate("profile");
        if (!IsValid) return;

        var result = CompositionRoot.Accounts.UpdateProfile(CurrentUser.Username, txtName.Text, txtEmail.Text, txtPhone.Text, txtAddress.Text);
        if (!result.IsSuccess)
        {
            litProfileMsg.Text = Alert("danger", Server.HtmlEncode(result.Error));
            return;
        }
        SessionCurrentUser.SignIn(result.Value);   // ten moi hien ngay tren thanh dau trang
        LoadProfile();
        FillForm();
        litProfileMsg.Text = Alert("success", "Đã lưu hồ sơ.");
    }

    protected void btnChangePass_Click(object sender, EventArgs e)
    {
        Validate("pass");
        if (!IsValid) return;

        var result = CompositionRoot.Accounts.ChangePassword(CurrentUser.Username, txtOld.Text, txtNew.Text);
        litPassMsg.Text = result.IsSuccess
            ? Alert("success", "Đã đổi mật khẩu. Lần sau bạn đăng nhập bằng mật khẩu mới nhé.")
            : Alert("danger", Server.HtmlEncode(result.Error));
    }

    private static string Alert(string kind, string html)
    {
        return "<div class=\"alert alert--" + kind + " form-alert\" role=\"alert\">" + html + "</div>";
    }
}
