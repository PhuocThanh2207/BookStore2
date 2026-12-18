using System;
using System.Collections.Generic;
using System.Linq;
using BookStore.Application.Abstractions.Persistence;
using BookStore.Application.Features.Admin;

public partial class AdminHomePage : AdminPage
{
    protected override string RequiredMenuCode { get { return "home"; } }

    protected string CurrentUserName;
    protected int OnSale, LowStock, Hidden, Levels, Grades;
    protected bool CanBooks, CanCategories;
    protected string QuickLinksHtml;

    protected void Page_Load(object sender, EventArgs e)
    {
        CurrentUserName = CurrentUser.FullName ?? CurrentUser.Username;
        CanBooks = CurrentUser.HasMenu("books");
        CanCategories = CurrentUser.HasMenu("categories");

        if (CanBooks)
        {
            var books = CompositionRoot.BookAdmin;
            OnSale = books.List(new AdminBookFilter { Status = AdminBookStatus.Visible, Page = 1, PageSize = 1 }).Total;
            var hidden = books.List(new AdminBookFilter { Status = AdminBookStatus.Hidden, Page = 1, PageSize = 1 });
            Hidden = hidden.Total;
            LowStock = hidden.LowStockCount;
        }
        if (CanCategories)
        {
            var levels = CompositionRoot.CategoryAdmin.List(0);
            Levels = levels.Count;
            Grades = levels.Sum(l => l.ChildCount);
        }

        var links = new List<string>();
        if (CurrentUser.HasMenu("orders"))
            links.Add("<a href=\"" + ResolveUrl("~/admin/Orders.aspx?tt=0") + "\">Duyệt đơn chờ xác nhận</a>");
        if (CurrentUser.HasMenu("dashboard"))
            links.Add("<a href=\"" + ResolveUrl("~/admin/Dashboard.aspx") + "\">Xem thống kê doanh thu</a>");
        if (CanBooks)
            links.Add("<a href=\"" + ResolveUrl("~/admin/Books.aspx?tt=sap-het") + "\">Nhập thêm sách sắp hết</a>");
        if (CurrentUser.HasMenu("chat"))
            links.Add("<a href=\"" + ResolveUrl("~/admin/Chat.aspx") + "\">Trả lời tin nhắn khách</a>");
        if (CurrentUser.HasMenu("accounts"))
            links.Add("<a href=\"" + ResolveUrl("~/admin/Accounts.aspx") + "\">Quản lý &amp; phân quyền tài khoản</a>");
        QuickLinksHtml = links.Count > 0 ? string.Join(" · ", links.ToArray()) : "Chọn một mục ở thanh bên trái để bắt đầu làm việc.";
    }
}
