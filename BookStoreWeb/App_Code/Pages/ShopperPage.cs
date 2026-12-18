/// <summary>
/// Trang mua hang can dang nhap (dat hang, don cua toi): quan tri vien khong mua hang
/// nen duoc dua ve trang quan tri (R13).
/// LUU Y: App_Code bien dich bang C# 5.
/// </summary>
public class ShopperPage : CustomerPage
{
    protected override void Authorize()
    {
        base.Authorize();
        if (CurrentUser != null && CurrentUser.IsAdmin) Response.Redirect("~/admin/Default.aspx", true);
    }
}
