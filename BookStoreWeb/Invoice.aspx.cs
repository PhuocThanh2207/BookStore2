using System;
using BookStore.Application.Features.Orders;

/// <summary>Hoa don: can dang nhap; Use Case chi tra don cho chu don hoac quan tri vien.</summary>
public partial class InvoicePage : CustomerPage
{
    protected OrderDetailDto O;

    protected void Page_Load(object sender, EventArgs e)
    {
        long id;
        long.TryParse(Request.QueryString["id"], out id);
        O = id > 0 ? CompositionRoot.Orders.GetOrder(id) : null;
        if (O == null)
        {
            phFound.Visible = false;
            phNotFound.Visible = true;
            Response.StatusCode = 404;
            return;
        }
        Title = "Hóa đơn HD" + O.Id.ToString("000000") + " – Nhà Sách SGK";
        rptLines.DataSource = O.Lines;
        rptLines.DataBind();
    }
}
