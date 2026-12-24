using System;
using BookStore.Application.Features.Carts;
using BookStore.Application.Features.Orders;
using BookStore.Domain.Enums;

public partial class CheckoutPage : ShopperPage
{
    protected CartDto Data;

    protected void Page_Load(object sender, EventArgs e)
    {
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
            PaymentMethod = rbVnPay.Checked ? PaymentMethod.VnPay : PaymentMethod.Cod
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
        if (rbVnPay.Checked)
        {
            // R9: chuyen sang cong VNPay; loi tao link thi ve trang don (con nut "Thanh toan VNPay" de thu lai)
            var pay = CompositionRoot.Payments.StartVnPay(result.Value, PaymentHelper.ClientIp(Request));
            if (pay.IsSuccess) next = pay.Value;
            else Flash.Set(pay.Error);
        }
        Response.Redirect(next, false);
        Context.ApplicationInstance.CompleteRequest();
    }
}
