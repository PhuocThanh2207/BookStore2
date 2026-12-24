using System;
using System.Web;
using System.Web.UI.WebControls;
using BookStore.Application.Abstractions.Services;
using BookStore.Application.Features.Admin;

public partial class AdminBookEditPage : AdminPage
{
    protected override string RequiredMenuCode { get { return "books"; } }
    protected string CoverUrl;
    private long _id;

    protected void Page_Load(object sender, EventArgs e)
    {
        long.TryParse(Request.QueryString["id"], out _id);
        litTitle.Text = _id > 0 ? "Sửa sách #" + _id : "Thêm sách mới";
        Title = (_id > 0 ? "Sửa sách #" + _id : "Thêm sách") + " – Quản trị";
        CoverUrl = ResolveUrl(Format.CoverUrl(null));
        if (IsPostBack) { LoadCover(); return; }

        ddlCat.Items.Add(new ListItem("— Chọn lớp —", "0"));
        foreach (var level in CompositionRoot.BookAdmin.Categories(0))
            foreach (var g in CompositionRoot.BookAdmin.Categories(level.Id))
                ddlCat.Items.Add(new ListItem(level.Name + " › " + g.Name, g.Id.ToString()));

        if (_id == 0)
        {
            long cat;
            if (long.TryParse(Request.QueryString["cat"], out cat) && ddlCat.Items.FindByValue(cat.ToString()) != null)
                ddlCat.SelectedValue = cat.ToString();
            txtPublisher.Text = "NXB Giáo dục Việt Nam";
            txtStock.Text = "0";
            return;
        }

        var b = CompositionRoot.BookAdmin.Get(_id);
        if (b == null)
        {
            phForm.Visible = false;
            Msg("danger", "Không tìm thấy sách #" + _id + ".");
            Response.StatusCode = 404;
            return;
        }
        txtTitle.Text = b.Title;
        if (ddlCat.Items.FindByValue(b.CategoryId.ToString()) != null) ddlCat.SelectedValue = b.CategoryId.ToString();
        txtAuthor.Text = b.Author;
        txtPublisher.Text = b.Publisher;
        txtPrice.Text = b.Price.ToString("0");
        txtStock.Text = b.Stock.ToString();
        ViewState["KhoLucMo"] = b.Stock;     // de luu chi cong / tru phan chenh lech
        txtSummary.Text = b.Summary;
        txtContent.Text = HtmlSanitizer.Clean(b.ContentHtml);
        chkHidden.Checked = b.IsHidden;
        CoverUrl = ResolveUrl(Format.CoverUrl(b.Image));
        litMeta.Text = "<p class=\"field__hint\" style=\"margin-top:var(--sp-3)\">👁 " + b.Views + " lượt xem · Tạo " + b.CreatedAt.ToString("dd/MM/yyyy")
                     + (b.ModifiedAt.HasValue ? " · Sửa " + b.ModifiedAt.Value.ToString("dd/MM/yyyy HH:mm") : "")
                     + " · <a href=\"" + ResolveUrl("~/ViewBook.aspx?id=" + b.Id) + "\" target=\"_blank\" rel=\"noopener\">Xem trang khách ↗</a></p>";
    }

    private void LoadCover()
    {
        if (_id == 0) return;
        var b = CompositionRoot.BookAdmin.Get(_id);
        if (b != null) CoverUrl = ResolveUrl(Format.CoverUrl(b.Image));
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (!IsValid) return;
        decimal price; int stock; long cat;
        if (!decimal.TryParse(txtPrice.Text, out price) || !int.TryParse(txtStock.Text, out stock) || !long.TryParse(ddlCat.SelectedValue, out cat))
        {
            Msg("danger", "Giá, tồn kho hoặc lớp chưa hợp lệ.");
            return;
        }

        ImageUpload upload = null;
        if (fuCover.HasFile)
            upload = new ImageUpload { Content = fuCover.PostedFile.InputStream, FileName = fuCover.FileName, Length = fuCover.PostedFile.ContentLength };

        var result = CompositionRoot.BookAdmin.Save(new BookSaveRequest
        {
            Id = _id,
            CategoryId = cat,
            Title = txtTitle.Text,
            Summary = txtSummary.Text,
            ContentHtml = HtmlSanitizer.Clean(txtContent.Text),
            Author = txtAuthor.Text,
            Publisher = txtPublisher.Text,
            Price = price,
            Stock = stock,
            OriginalStock = ViewState["KhoLucMo"] as int?,
            IsHidden = chkHidden.Checked,
            NewImage = upload
        });

        if (!result.IsSuccess)
        {
            Msg("danger", result.Error);
            txtContent.Text = HtmlSanitizer.Clean(txtContent.Text);
            return;
        }
        Flash.Set("Đã lưu sách “" + txtTitle.Text.Trim() + "” (#" + result.Value + ").");
        Response.Redirect("~/admin/Books.aspx", false);
        Context.ApplicationInstance.CompleteRequest();
    }

    private void Msg(string kind, string text)
    {
        litMsg.Text = "<div class=\"alert alert--" + kind + "\" role=\"alert\">" + HttpUtility.HtmlEncode(text) + "</div>";
    }
}
