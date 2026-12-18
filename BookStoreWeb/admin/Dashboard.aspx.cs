using System;

/// <summary>Trang Thong ke (R19): so lieu do JavaScript lay tu GET api/admin/dashboard.</summary>
public partial class AdminDashboardPage : AdminPage
{
    protected override string RequiredMenuCode { get { return "dashboard"; } }
    protected void Page_Load(object sender, EventArgs e) { }
}
