using System;
using System.Web.UI.WebControls;

public partial class WishlistPage : ShopperPage
{
    protected int Total;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) Bind();
    }

    private void Bind()
    {
        var items = CompositionRoot.Wishlist.List();
        Total = items.Count;
        phList.Visible = Total > 0;
        phEmpty.Visible = Total == 0;
        rptBooks.DataSource = items;
        rptBooks.DataBind();
    }

    protected void rptBooks_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        long bookId;
        if (!long.TryParse(e.CommandArgument as string, out bookId)) return;
        if (e.CommandName == "remove")
        {
            CompositionRoot.Wishlist.Remove(bookId);
            litMsg.Text = "<div class=\"alert alert--success form-alert\" role=\"status\">Đã bỏ khỏi danh sách yêu thích.</div>";
        }
        else if (e.CommandName == "cart")
        {
            var r = CompositionRoot.Cart.Add(bookId, 1);
            litMsg.Text = r.IsSuccess
                ? "<div class=\"alert alert--success form-alert\" role=\"status\">" + Server.HtmlEncode(r.Value.Message) + " <a href=\"" + ResolveUrl("~/Cart.aspx") + "\"><b>Xem giỏ hàng</b></a></div>"
                : "<div class=\"alert alert--danger form-alert\" role=\"alert\">" + Server.HtmlEncode(r.Error) + "</div>";
        }
        Bind();
    }
}
