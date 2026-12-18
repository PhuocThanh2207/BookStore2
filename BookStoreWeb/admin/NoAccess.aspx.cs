using System;

public partial class AdminNoAccessPage : AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // Neu vua duoc cap quyen lai thi chuyen thang vao menu dau tien
        var menus = CompositionRoot.AccountAdmin.GetMyMenus();
        if (menus != null && menus.Count > 0)
        {
            Response.Redirect(ResolveUrl(menus[0].Url), false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
