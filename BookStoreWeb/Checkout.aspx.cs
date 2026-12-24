using System;
using BookStore.Application.Features.Carts;
using BookStore.Application.Features.Orders;
using BookStore.Domain.Enums;

public partial class CheckoutPage : ShopperPage
{
    protected CartDto Data;

    /// <summary>Da khai bao tai khoan ngan hang (Bank:*) hoac khoa VNPay that.</summary>
    protected bool OnlineReady { get { return BankTransfer.IsConfigured || CompositionRoot.RealVnPay; } }

    protected void Page_Load(object sender, EventArgs e)
    {
        rbOnline.Enabled = OnlineReady;
        var cart = CompositionRoot.Cart.GetCart();
        Data = cart.IsSuccess ? cart.Value : new CartDto();

        // Gio trong, co sach het hang hoac vua bi dieu chinh -> quay lai gio de khach xem lai
        if (Data.Lines.Count == 0 || Data.HasUnavailable || Data.Notices.Count > 0)
        {
            if (Data.Notices.Count > 0) Session[SiteMaster.FlashKey] = string.Join(" ", Data.Notices);
            Response.Redirect("~/Cart.aspx", true);
        }

        rptLines.DataSource = Data.Lines;
        rptLines.DataBind();

        if (!IsPostBack)
        {
            var me = CompositionRoot.Accounts.GetProfile(CurrentUser.Username);
            txtName.Text = me.FullName;
            txtPhone.Text = me.Phone;
            txtAddress.Text = me.Address;
        }
    }

    protected void btnPlace_Click(object sender, EventArgs e)
    {
        if (!IsValid) return;
        var result = CompositionRoot.Orders.PlaceOrder(new PlaceOrderRequest
        {
            RecipientName = txtName.Text,
            Phone = txtPhone.Text,
            Address = txtAddress.Text,
            Note = txtNote.Text,
            PaymentMethod = rbOnline.Checked ? PaymentMethod.VnPay : PaymentMethod.Cod
        });

        if (!result.IsSuccess)
        {
            litMsg.Text = "<div class=\"alert alert--danger form-alert\" role=\"alert\">" + Server.HtmlEncode(result.Error) + "</div>";
            return;
        }
        if (chkSaveAddr.Checked)
        {
            var me = CompositionRoot.Accounts.GetProfile(CurrentUser.Username);
            if (me != null)
                CompositionRoot.Accounts.UpdateProfile(CurrentUser.Username, me.FullName, me.Email, txtPhone.Text, txtAddress.Text);
        }
        string next = ResolveUrl("~/OrderDetail.aspx?id=" + result.Value + "&new=1");
        if (rbOnline.Checked) next = ResolveUrl("~/TransferPay.aspx?id=" + result.Value);   // R9: hien ma QR chuyen khoan
        Response.Redirect(next, false);
        Context.ApplicationInstance.CompleteRequest();
    }
}
