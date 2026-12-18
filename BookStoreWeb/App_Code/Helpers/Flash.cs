/// <summary>
/// Thong bao 1 lan (flash): trang nay dat, trang ke tiep (sau chuyen huong) hien bang toast roi xoa.
/// Dat o App_Code de Global.asax, MasterPage va moi trang deu dung duoc.
/// </summary>
public static class Flash
{
    public const string Key = "ThongBao";

    public static void Set(string message)
    {
        var ctx = System.Web.HttpContext.Current;
        if (ctx != null && ctx.Session != null) ctx.Session[Key] = message;
    }
}
