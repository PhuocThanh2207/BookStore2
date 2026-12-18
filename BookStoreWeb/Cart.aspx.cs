using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using BookStore.Application.Features.Carts;

public partial class CartPage : BasePage
{
    protected CartDto Data;
    protected string CheckoutUrl;

    protected override void Authorize()
    {
        // Quan tri vien khong mua hang (R13)
        if (CurrentUser != null && CurrentUser.IsAdmin) Response.Redirect("~/admin/Default.aspx", true);
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        CheckoutUrl = CurrentUser == null
            ? ResolveUrl("~/Login.aspx?returnUrl=%2fCheckout.aspx")
            : ResolveUrl("~/Checkout.aspx");
        if (!IsPostBack) Bind(null);
    }

    /// <summary>Postback khong do trang nay xu ly (vd. o tim kiem) thi van phai co du lieu de ve.</summary>
    protected void Page_PreRender(object sender, EventArgs e)
    {
        if (Data == null) Bind(null);
    }

    /// <summary>Doc lai gio tu Use Case va ve lai trang. messages: thong bao them (loi / thanh cong).</summary>
    private void Bind(List<string> errors)
    {
        var result = CompositionRoot.Cart.GetCart();
        Data = result.IsSuccess ? result.Value : new CartDto();

        var html = new System.Text.StringBuilder();
        if (errors != null)
            foreach (var err in errors)
                html.Append("<div class=\"alert alert--danger form-alert\" role=\"alert\">").Append(Server.HtmlEncode(err)).Append("</div>");
        foreach (var n in Data.Notices)
            html.Append("<div class=\"alert alert--warning form-alert\" role=\"status\">").Append(Server.HtmlEncode(n)).Append("</div>");
        litMsg.Text = html.ToString();

        bool empty = Data.Lines.Count == 0;
        phCart.Visible = !empty;
        phEmpty.Visible = empty;
        litTitleCount.Text = empty ? "" : "<span class=\"muted\">(" + Data.TotalQuantity + " cuốn)</span>";
        rptLines.DataSource = Data.Lines;
        rptLines.DataBind();
    }

    protected string StockNote(int stock, int quantity)
    {
        if (stock <= 0) return "<span class=\"stock stock--out\">Hết hàng</span>";
        if (stock < 10) return "<span class=\"stock stock--low\">Chỉ còn " + stock + " cuốn</span>";
        return "";
    }

    protected void rptLines_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName != "remove") return;
        long id;
        if (long.TryParse(e.CommandArgument as string, out id)) CompositionRoot.Cart.Remove(id);
        Bind(null);
    }

    /// <summary>Ap dung moi o so luong da doi; dong nao loi thi bao rieng.</summary>
    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        var errors = new List<string>();
        foreach (RepeaterItem item in rptLines.Items)
        {
            var txt = (TextBox)item.FindControl("txtQty");
            if (!txt.Enabled) continue;
            long id = long.Parse(((HiddenField)item.FindControl("hfBook")).Value);
            string old = ((HiddenField)item.FindControl("hfOld")).Value;
            if (txt.Text.Trim() == old) continue;

            int qty;
            if (!int.TryParse(txt.Text.Trim(), out qty)) { errors.Add("Số lượng phải là số nguyên."); continue; }
            var r = CompositionRoot.Cart.SetQuantity(id, qty);
            if (!r.IsSuccess) errors.Add(r.Error);
        }
        Bind(errors);
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        CompositionRoot.Cart.Clear();
        Bind(null);
    }
}
