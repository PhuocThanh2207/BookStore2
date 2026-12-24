using System;
using System.Text;
using BookStore.Application.Features.Orders;

public partial class OrderDetailPage : ShopperPage
{
    protected OrderDetailDto O;
    private long _id;

    protected void Page_Load(object sender, EventArgs e)
    {
        long.TryParse(Request.QueryString["id"], out _id);
        LoadOrder(null, null);
        if (!IsPostBack && O != null && Request.QueryString["new"] == "1")
            litMsg.Text = "<div class=\"alert alert--success form-alert\" role=\"status\"><b>Đã đặt hàng.</b> Mã đơn của bạn là <b>#"
                        + O.Id + "</b>. Cửa hàng sẽ gọi xác nhận trong giờ làm việc.</div>";
    }

    private void LoadOrder(string ok, string error)
    {
        O = _id > 0 ? CompositionRoot.Orders.GetOrder(_id) : null;
        if (O == null)
        {
            phFound.Visible = false;
            phNotFound.Visible = true;
            Response.StatusCode = 404;
            return;
        }
        Title = "Đơn #" + O.Id + " – Nhà Sách SGK";
        phCancelBtn.Visible = O.CanCancel;
        phCancelModal.Visible = O.CanCancel;
        btnWithdrawCancel.Visible = O.IsCancelRequested;
        phReview.Visible = O.CanReview;
        btnPay.Visible = O.CanPayOnline && !O.IsCancelRequested;
        if (O.CanPayOnline && O.PaymentStatus == 2 && ok == null && error == null)
            litMsg.Text = "<div class=\"alert alert--warning form-alert\" role=\"status\"><b>Thanh toán chưa thành công.</b> "
                        + "Sách đã được trả lại kho. Bạn bấm <b>Thanh toán chuyển khoản</b> để thử lại, hoặc hủy đơn.</div>";
        if (O.NeedsRefund && ok == null && error == null)
            litMsg.Text = "<div class=\"alert alert--warning form-alert\" role=\"status\"><b>Đơn đã hủy nhưng cửa hàng đã nhận tiền.</b> "
                        + "Cửa hàng sẽ hoàn tiền cho bạn, bạn có thể nhắn nhân viên để được hỗ trợ nhanh hơn.</div>";
        rptLines.DataSource = O.Lines;
        rptLines.DataBind();
        litSteps.Text = Steps(O.Status);
        if (ok != null) litMsg.Text = "<div class=\"alert alert--success form-alert\" role=\"status\">" + ok + "</div>";
        if (error != null) litMsg.Text = "<div class=\"alert alert--danger form-alert\" role=\"alert\">" + Server.HtmlEncode(error) + "</div>";
    }

    /// <summary>Thanh tien trinh 5 buoc; don huy thi hien thong bao thay the.</summary>
    private static string Steps(int status)
    {
        if (status == 5)
            return "<p class=\"order-cancelled\">Đơn hàng đã hủy. Sách đã được trả lại kho.</p>";
        var sb = new StringBuilder("<ol class=\"steps\">");
        for (int i = 0; i <= 4; i++)
            sb.Append("<li class=\"").Append(i < status ? "done" : i == status ? (status == 4 ? "done" : "current") : "")
              .Append("\"").Append(i == status ? " aria-current=\"step\"" : "").Append(">").Append(OrderTexts.StatusNames[i]).Append("</li>");
        return sb.Append("</ol>").ToString();
    }

    protected void btnPay_Click(object sender, EventArgs e)
    {
        var pay = CompositionRoot.Payments.StartTransfer(_id);
        if (!pay.IsSuccess) { LoadOrder(null, pay.Error); return; }
        Response.Redirect("~/TransferPay.aspx?id=" + _id, false);
        Context.ApplicationInstance.CompleteRequest();
    }

    protected void btnReview_Click(object sender, EventArgs e)
    {
        int stars;
        int.TryParse(rblStars.SelectedValue, out stars);
        var r = CompositionRoot.Reviews.Submit(_id, stars, txtReview.Text);
        if (r.IsSuccess) LoadOrder("Cảm ơn bạn đã đánh giá đơn #" + _id + ".", null);
        else LoadOrder(null, r.Error);
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        string reason = (hfCancelReason.Value ?? "").Trim();
        if (reason.Length == 0)
        {
            LoadOrder(null, "Vui lòng chọn lý do hủy đơn.");
            return;
        }
        var result = CompositionRoot.Orders.CancelMyOrder(_id, reason);
        if (result.IsSuccess) LoadOrder("Đã gửi yêu cầu hủy đơn #" + _id + ". Vui lòng chờ quản trị viên xác nhận.", null);
        else LoadOrder(null, result.Error);
    }

    protected void btnWithdrawCancel_Click(object sender, EventArgs e)
    {
        var result = CompositionRoot.Orders.WithdrawCancelRequest(_id);
        if (result.IsSuccess) LoadOrder("Đã rút lại yêu cầu hủy đơn #" + _id + ". Đơn hàng sẽ tiếp tục được xử lý.", null);
        else LoadOrder(null, result.Error);
    }
}
