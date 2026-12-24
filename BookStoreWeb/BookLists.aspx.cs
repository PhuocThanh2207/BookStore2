using System;
using System.Linq;
using System.Text;
using System.Web;
using BookStore.Application.Features.Catalog;

public partial class BookListsPage : BasePage
{
    private const int PageSize = 20;

    protected CategoryPageDto Data;
    private string _sort;

    protected void Page_Load(object sender, EventArgs e)
    {
        long id;
        long.TryParse(Request.QueryString["id"], out id);
        _sort = Request.QueryString["sort"];
        int page = Html.IntParam(Request, "page", 1);

        Data = id > 0 ? CompositionRoot.Catalog.GetCategoryPage(id, _sort, page, PageSize) : null;
        if (Data == null)
        {
            phFound.Visible = false;
            phNotFound.Visible = true;
            Response.StatusCode = 404;
            Title = "Không tìm thấy – Nhà Sách SGK";
            return;
        }

        Title = Data.Name + (Data.IsLevel ? "" : " – " + Data.LevelName) + " – Nhà Sách SGK";
        _sort = Data.Books.Sort;
        phSet.Visible = Data.SetCount > 0 && (CurrentUser == null || !CurrentUser.IsAdmin);
        phSetPicker.Visible = phSet.Visible && Data.Books.Items.Count > 0;
        if (phSetPicker.Visible && !IsPostBack)
        {
            rptSetPicker.DataSource = Data.Books.Items;
            rptSetPicker.DataBind();
        }

        litCrumbs.Text = Data.IsLevel
            ? "<span aria-current=\"page\">" + HttpUtility.HtmlEncode(Data.LevelName) + "</span>"
            : "<a href=\"" + Html.Query("~/BookLists.aspx", "id", Data.LevelId) + "\">" + HttpUtility.HtmlEncode(Data.LevelName) + "</a>"
              + "<span aria-current=\"page\">" + HttpUtility.HtmlEncode(Data.Name) + "</span>";

        litChips.Text = Chips();
        litSort.Text = Html.SortBar(_sort, s => Html.Query("~/BookLists.aspx", "id", Data.Id, "sort", s));

        var b = Data.Books;
        int from = (b.Page - 1) * PageSize + 1;
        litRange.Text = b.Total == 0 ? "" : string.Format("Hiển thị {0}–{1} / {2}", from, from + b.Items.Count - 1, b.Total);
        litGrid.Text = b.Total == 0
            ? "<div class=\"empty\"><h3>Chưa có sách</h3><p>Danh mục này đang được cập nhật.</p></div>"
            : Html.BookGrid(b.Items);
        litPager.Text = Html.Pager(b.Page, b.PageCount, n => Html.Query("~/BookLists.aspx", "id", Data.Id, "sort", _sort, "page", n));
    }

    /// <summary>Chip "Tat ca" (ca cap hoc) + tung lop; chip dang xem duoc to sang.</summary>
    private string Chips()
    {
        var sb = new StringBuilder();
        sb.Append(Chip(Data.LevelId, "Tất cả", Data.IsLevel));
        foreach (var g in Data.Siblings) sb.Append(Chip(g.Id, g.Name, !Data.IsLevel && g.Id == Data.Id));
        return sb.ToString();
    }

    private string Chip(long id, string name, bool on)
    {
        return "<a class=\"grade-chip" + (on ? " is-on" : "") + "\" href=\"" + Html.Query("~/BookLists.aspx", "id", id, "sort", _sort) + "\""
             + (on ? " aria-current=\"page\"" : "") + ">" + HttpUtility.HtmlEncode(name) + "</a>";
    }

    protected void btnAddSet_Click(object sender, EventArgs e)
    {
        if (Data == null) return;
        ShowSetResult(CompositionRoot.Cart.AddSet(Data.Id));
    }

    protected void btnAddSelected_Click(object sender, EventArgs e)
    {
        if (Data == null) return;
        string raw = Request.Form["pickBook"] ?? "";
        var ids = new System.Collections.Generic.List<long>();
        foreach (var part in raw.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
        {
            long bid;
            if (long.TryParse(part.Trim(), out bid)) ids.Add(bid);
        }
        ShowSetResult(CompositionRoot.Cart.AddMany(ids));
    }

    private void ShowSetResult(BookStore.Application.Common.Result<BookStore.Application.Features.Carts.CartSummaryDto> result)
    {
        litSetMsg.Text = result.IsSuccess
            ? "<div class=\"alert alert--success form-alert\" role=\"status\">" + HttpUtility.HtmlEncode(result.Value.Message)
              + " <a href=\"" + ResolveUrl("~/Cart.aspx") + "\"><b>Xem giỏ hàng</b></a></div>"
            : "<div class=\"alert alert--warning form-alert\" role=\"alert\">" + HttpUtility.HtmlEncode(result.Error) + "</div>";
    }
}
