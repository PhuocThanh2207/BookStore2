using System;
using System.Collections.Generic;
using BookStore.Application.Features.Catalog;

public partial class ViewBookPage : BasePage
{
    private const string ViewedKey = "DaXemSach";   // Session: cac ma sach da tinh luot xem

    protected BookDetailDto Book;
    protected BookStore.Application.Features.Reviews.BookRatingDto Rating = new BookStore.Application.Features.Reviews.BookRatingDto();
    protected string StockText;
    protected string StockClass;

    protected void Page_Load(object sender, EventArgs e)
    {
        long id;
        long.TryParse(Request.QueryString["id"], out id);

        // Moi phien chi tinh 1 luot xem / cuon, va khong tinh khi postback (bam "Them vao gio")
        var viewed = Session[ViewedKey] as HashSet<long>;
        if (viewed == null) Session[ViewedKey] = viewed = new HashSet<long>();
        bool countView = !IsPostBack && id > 0 && !viewed.Contains(id);

        var result = CompositionRoot.Catalog.GetBookDetail(id, countView);
        if (!result.IsSuccess)
        {
            phFound.Visible = false;
            phNotFound.Visible = true;
            litNotFound.Text = Server.HtmlEncode(result.Error);
            Response.StatusCode = 404;
            Title = "Không tìm thấy sách – Nhà Sách SGK";
            return;
        }
        if (countView) viewed.Add(id);

        Book = result.Value;
        Rating = CompositionRoot.Reviews.ForBook(Book.Id, 4);
        Title = Book.Title + " – Nhà Sách SGK";

        if (!Book.IsInStock) { StockText = "Hết hàng"; StockClass = "out"; }
        else if (Book.IsLowStock) { StockText = "Sắp hết – còn " + Book.Stock + " cuốn"; StockClass = "low"; }
        else { StockText = "Còn hàng"; StockClass = "ok"; }

        pnlBuy.Visible = Book.IsInStock && (CurrentUser == null || !CurrentUser.IsAdmin);
        txtQty.Attributes["max"] = Math.Min(999, Book.Stock).ToString();
        if (CurrentUser != null && !CurrentUser.IsAdmin)
        {
            btnWishlist.Visible = true;
            UpdateWishlistButton(CompositionRoot.Wishlist.IsSaved(Book.Id));
        }

        phRelated.Visible = Book.Related.Count > 0;
        litRelated.Text = Html.BookGrid(Book.Related);
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        int qty;
        if (!int.TryParse(txtQty.Text, out qty) || qty < 1 || qty > Math.Min(999, Book.Stock))
        {
            litQtyError.Text = "<p class=\"field__error\">Số lượng phải từ 1 đến " + Math.Min(999, Book.Stock) + ".</p>";
            return;
        }
        var result = CompositionRoot.Cart.Add(Book.Id, qty);
        litQtyError.Text = result.IsSuccess
            ? "<div class=\"alert alert--success\" role=\"status\">" + Server.HtmlEncode(result.Value.Message)
              + " <a href=\"" + ResolveUrl("~/Cart.aspx") + "\"><b>Xem giỏ hàng</b></a></div>"
            : "<div class=\"alert alert--danger\" role=\"alert\">" + Server.HtmlEncode(result.Error) + "</div>";
    }

    protected void btnWishlist_Click(object sender, EventArgs e)
    {
        if (Book == null) return;
        var r = CompositionRoot.Wishlist.Toggle(Book.Id);
        if (!r.IsSuccess)
        {
            litQtyError.Text = "<div class=\"alert alert--danger\" role=\"alert\">" + Server.HtmlEncode(r.Error) + "</div>";
            return;
        }
        UpdateWishlistButton(r.Value);
        litQtyError.Text = "<div class=\"alert alert--success\" role=\"status\">"
            + (r.Value ? "Đã thêm vào danh sách yêu thích. <a href=\"" + ResolveUrl("~/Wishlist.aspx") + "\"><b>Xem danh sách</b></a>" : "Đã bỏ khỏi danh sách yêu thích.") + "</div>";
    }

    private void UpdateWishlistButton(bool saved)
    {
        btnWishlist.Text = saved ? "♥ Đã yêu thích" : "♡ Yêu thích";
    }
}
