using System;
using System.Linq;
using System.Text;
using System.Web;

public partial class SearchPage : BasePage
{
    private const int PageSize = 20;

    // Bo loc tren URL: ?q=&lop=&tu=&den=&conhang=1&sort=&page=
    private string Q { get { return Request.QueryString["q"]; } }
    private long Lop { get { long v; return long.TryParse(Request.QueryString["lop"], out v) ? v : 0; } }
    private decimal? Tu { get { decimal v; return decimal.TryParse(Request.QueryString["tu"], out v) ? v : (decimal?)null; } }
    private decimal? Den { get { decimal v; return decimal.TryParse(Request.QueryString["den"], out v) ? v : (decimal?)null; } }
    private bool ConHang { get { return Request.QueryString["conhang"] == "1"; } }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) FillFilter();
        var result = CompositionRoot.Catalog.Search(Q, Lop, Tu, Den, Request.QueryString["sort"], Html.IntParam(Request, "page", 1), PageSize, ConHang);
        string k = result.Keyword;
        string kHtml = HttpUtility.HtmlEncode(k);

        // Dien lai tu khoa vao o tim kiem tren thanh dau trang
        var box = Master.FindControl("txtSearch") as System.Web.UI.WebControls.TextBox;
        if (box != null && !IsPostBack) box.Text = k;

        var b = result.Books;
        bool filtered = Lop > 0 || Tu.HasValue || Den.HasValue || ConHang;
        string what = k.Length > 0 ? "“" + kHtml + "”" : "bộ lọc đã chọn";
        Title = (k.Length > 0 ? "Tìm “" + k + "”" : "Tìm kiếm") + " – Nhà Sách SGK";
        litHeading.Text = k.Length == 0 && !filtered ? "Bạn muốn tìm sách gì?" : b.Total + " kết quả cho " + what;

        if (b.Total == 0)
        {
            phResults.Visible = false;
            phEmpty.Visible = true;
            litEmptyTitle.Text = k.Length == 0 && !filtered ? "Nhập tên sách, môn học hoặc lớp vào ô tìm kiếm"
                                                            : "Chưa tìm thấy sách nào khớp " + what;
            litGrades.Text = GradeChips();
            return;
        }

        int from = (b.Page - 1) * PageSize + 1;
        litRange.Text = string.Format("Hiển thị {0}–{1} / {2}", from, from + b.Items.Count - 1, b.Total);
        litSort.Text = Html.SortBar(b.Sort, s => Url(s, 1));
        litGrid.Text = Html.BookGrid(b.Items);
        litPager.Text = Html.Pager(b.Page, b.PageCount, n => Url(b.Sort, n));
    }

    private string Url(string sort, int page)
    {
        return Html.Query("~/Search.aspx", "q", Q, "lop", Lop > 0 ? Lop.ToString() : "", "tu", Tu, "den", Den, "conhang", ConHang ? "1" : "", "sort", sort, "page", page);
    }

    private void FillFilter()
    {
        txtQ.Text = Q;
        ddlGrade.Items.Add(new System.Web.UI.WebControls.ListItem("Tất cả", "0"));
        foreach (var level in CompositionRoot.Catalog.GetMenu())
        {
            ddlGrade.Items.Add(new System.Web.UI.WebControls.ListItem(level.Name, level.Id.ToString()));
            foreach (var g in level.Children)
                ddlGrade.Items.Add(new System.Web.UI.WebControls.ListItem("\u00A0\u00A0\u00A0" + g.Name, g.Id.ToString()));
        }
        if (ddlGrade.Items.FindByValue(Lop.ToString()) != null) ddlGrade.SelectedValue = Lop.ToString();
        txtMin.Text = Tu.HasValue ? Tu.Value.ToString("0") : "";
        txtMax.Text = Den.HasValue ? Den.Value.ToString("0") : "";
        chkInStock.Checked = ConHang;
    }

    protected void btnFilter_Click(object sender, EventArgs e)
    {
        Response.Redirect(Html.Query("~/Search.aspx", "q", txtQ.Text.Trim(), "lop", ddlGrade.SelectedValue == "0" ? "" : ddlGrade.SelectedValue,
                                     "tu", txtMin.Text.Trim(), "den", txtMax.Text.Trim(), "conhang", chkInStock.Checked ? "1" : ""), false);
        Context.ApplicationInstance.CompleteRequest();
    }

    private static string GradeChips()
    {
        var sb = new StringBuilder();
        foreach (var level in CompositionRoot.Catalog.GetMenu())
            foreach (var g in level.Children)
                sb.Append("<a class=\"grade-chip\" href=\"").Append(Html.Query("~/BookLists.aspx", "id", g.Id)).Append("\">")
                  .Append(HttpUtility.HtmlEncode(g.Name)).Append("</a>");
        return sb.ToString();
    }
}
