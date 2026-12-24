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
        litBookTotal.Text = CompositionRoot.Catalog.ListAll("", 1, 1).Total.ToString();

        var sbLevels = new System.Text.StringBuilder();
        var menu = CompositionRoot.Catalog.GetMenu();
        for (int i = 0; i < menu.Count; i++)
        {
            var m = menu[i];
            string cls = i == 0 ? "th" : i == 1 ? "thcs" : i == 2 ? "thpt" : "tk";
            sbLevels.Append("<a class=\"chip chip--").Append(cls).Append("\" href=\"")
                    .Append(ResolveUrl("~/BookLists.aspx?id=" + m.Id)).Append("\">")
                    .Append(Server.HtmlEncode(m.Name)).Append("</a>");
        }
        litLevelLinks.Text = sbLevels.ToString();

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
