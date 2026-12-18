using System;
using System.Collections.Generic;
using System.Linq;

public partial class DefaultPage : BasePage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;

        // Trang chi goi Use Case, nhan DTO - khong biet gi ve CSDL
        var sets = CompositionRoot.Catalog.GetGradeSets();
        rptSets.DataSource = sets;
        rptSets.DataBind();
        litBookTotal.Text = sets.Sum(s => s.BookCount).ToString();

        // Hero: bia dau tien cua 3 lop dai dien 3 cap hoc (lop dau tien cua moi cap)
        rptHero.DataSource = HeroCovers(sets);
        rptHero.DataBind();

        // Sach moi: truyen tranh, co tich, giai bai tap
        litNew.Text = Html.BookGrid(CompositionRoot.Catalog.GetNewReferenceBooks(10), true);

        litPopular.Text = Html.BookGrid(CompositionRoot.Catalog.GetMostViewedBooks(10));
    }

    private static List<string> HeroCovers(IEnumerable<BookStore.Application.Features.Catalog.GradeSetDto> sets)
    {
        return sets.GroupBy(s => s.LevelCode)
                   .Select(g => g.First().Covers.FirstOrDefault())
                   .Where(c => c != null)
                   .Take(3)
                   .ToList();
    }
}
