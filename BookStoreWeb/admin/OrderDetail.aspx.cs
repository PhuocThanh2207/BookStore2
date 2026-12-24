using System;
using System.Text;
using System.Web;
using BookStore.Application.Features.Orders;

public partial class AdminOrderDetailPage : AdminPage
{
    protected override string RequiredMenuCode { get { return "orders"; } }
    protected OrderDetailDto O;
    private long _id;

    protected void Page_Load(object sender, EventArgs e)
    {
        long.TryParse(Request.QueryString["id"], out _id);
        litId.Text = _id.ToString();
        if (!IsPostBack) CompositionRoot.Payments.SyncTransfers();   // khach da dong trang QR: van cap nhat duoc
        Bind();
    }

    private void Bind()
    {
        O = _id > 0 ? CompositionRoot.Orders.GetOrder(_id) : null;   // quan tri vien xem duoc moi don
        if (O == null)
        {
            phFound.Visible = false;
            Msg("danger", "Không tìm thấy đơn #" + _id + ".");
            Response.StatusCode = 404;
            return;
        }
        Title = "Đơn #" + O.Id + " – Quản trị";
        btnNext.Visible = O.NextStatusName != null;
        btnNext.Enabled = O.CanAdvance;
        btnNext.Text = "→ Chuyển sang “" + O.NextStatusName + "”";
        phCancelRequest.Visible = O.IsCancelRequested;
        phCancelBtn.Visible = O.CanStoreCancel && !O.IsCancelRequested;
        phCancelModal.Visible = O.CanStoreCancel && !O.IsCancelRequested;
        btnPaid.Visible = O.CanPayOnline;
        btnPaid.OnClientClick = "return confirm('Bạn đã thấy " + Format.Money(O.Total) + " với nội dung " + BankTransfer.Memo(O.Id) + " trong tài khoản ngân hàng?');";
        litWait.Text = O.IsCancelRequested
            ? ""
            : O.NextStatusName != null && !O.CanAdvance
            ? "<div class=\"alert alert--warning\">Đơn thanh toán trực tuyến <b>chưa nhận được tiền</b> nên chưa xử lý được. Kiểm tra tài khoản ngân hàng: "
              + Format.Money(O.Total) + ", nội dung <b>" + BankTransfer.Memo(O.Id) + "</b>. Thấy tiền thì bấm “Đã nhận tiền chuyển khoản”.</div>"
            : O.NeedsRefund
            ? "<div class=\"alert alert--danger\"><b>Cần hoàn tiền:</b> đơn đã hủy nhưng khách đã thanh toán trực tuyến " + Format.Money(O.Total) + ".</div>"
            : "";
        rptLines.DataSource = O.Lines;
        rptLines.DataBind();
        litSteps.Text = Steps(O.Status);
    }

    private static string Steps(int status)
    {
        if (status == 5) return "<p class=\"order-cancelled\">✕ Đơn đã hủy.</p>";
        var sb = new StringBuilder("<ol class=\"steps\">");
        for (int i = 0; i <= 4; i++)
            sb.Append("<li class=\"").Append(i < status || status == 4 ? "done" : i == status ? "current" : "").Append("\">")
              .Append(OrderTexts.StatusNames[i]).Append("</li>");
        return sb.Append("</ol>").ToString();
    }

    protected void btnNext_Click(object sender, EventArgs e)
    {
        var r = CompositionRoot.OrderAdmin.Advance(_id);
        Bind();
        if (r.IsSuccess) Msg("success", "Đơn #" + _id + " đã chuyển sang “" + r.Value + "”. Khách đã được gửi email.");
        else Msg("danger", r.Error);
    }

    protected void btnPaid_Click(object sender, EventArgs e)
    {
        var r = CompositionRoot.OrderAdmin.ConfirmTransfer(_id);
        Bind();
        Msg(r.IsSuccess ? "success" : "danger", r.IsSuccess ? r.Value : r.Error);
    }

    protected void btnApproveCancel_Click(object sender, EventArgs e)
    {
        var r = CompositionRoot.OrderAdmin.ApproveCancel(_id);
        Bind();
        Msg(r.IsSuccess ? "success" : "danger", r.IsSuccess ? r.Value : r.Error);
    }

    protected void btnRejectCancel_Click(object sender, EventArgs e)
    {
        var r = CompositionRoot.OrderAdmin.RejectCancel(_id);
        Bind();
        Msg(r.IsSuccess ? "success" : "danger", r.IsSuccess ? r.Value : r.Error);
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        string reason = (hfCancelReason.Value ?? "").Trim();
        if (reason.Length == 0)
        {
            Bind();
            Msg("danger", "Vui lòng chọn lý do hủy đơn.");
            return;
        }
        var r = CompositionRoot.OrderAdmin.Cancel(_id, reason);
        Bind();
        Msg(r.IsSuccess ? "success" : "danger", r.IsSuccess ? r.Value : r.Error);
    }

    private void Msg(string kind, string text)
    {
        litMsg.Text = "<div class=\"alert alert--" + kind + "\" role=\"status\">" + HttpUtility.HtmlEncode(text) + "</div>";
    }
}
