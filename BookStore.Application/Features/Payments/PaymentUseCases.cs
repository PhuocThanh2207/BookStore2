using System;
using System.Collections.Generic;
using BookStore.Application.Abstractions.Persistence;
using BookStore.Application.Abstractions.Services;
using BookStore.Application.Common;
using BookStore.Application.Features.Orders;
using BookStore.Domain.Entities;

namespace BookStore.Application.Features.Payments
{
    public enum PaymentOutcomeKind
    {
        Paid,               // thanh toan thanh cong (lan dau xu ly)
        Failed,             // khach huy / the loi -> da hoan kho
        AlreadyProcessed,   // VNPay goi lai (trang tra ve + IPN) -> khong xu ly lan 2
        InvalidSignature,   // URL bi sua -> tu choi
        OrderNotFound,
        AmountMismatch
    }

    public class PaymentOutcome
    {
        public PaymentOutcomeKind Kind { get; set; }
        public long OrderId { get; set; }

        /// <summary>Trang thai thanh toan cua don sau khi xu ly (de trang tra ve hien dung).</summary>
        public bool OrderIsPaid { get; set; }
        public string ResponseCode { get; set; }
        public string Message { get; set; }
    }

    /// <summary>
    /// Thanh toan online VNPay (R9).
    ///  - StartVnPay: kiem tra don, giu hang (neu lan truoc that bai da tra kho thi tru lai), tao link co chu ky.
    ///  - HandleCallback: dung chung cho trang tra ve (PaymentReturn.aspx) va IPN cua VNPay.
    ///    Kiem chu ky + so tien; TxnRef duy nhat trong bang Payments nen goi lai bao nhieu lan cung chi xu ly 1 lan.
    /// </summary>
    public class PaymentUseCases : UseCaseBase
    {
        private readonly IPaymentGateway _gateway;
        private readonly ICurrentUser _user;
        private readonly IClock _clock;
        private readonly ISiteLinks _links;
        private readonly OrderEmails _emails;

        public PaymentUseCases(IUnitOfWorkFactory uowFactory, IPaymentGateway gateway, ICurrentUser user,
                               IClock clock, ISiteLinks links, OrderEmails emails) : base(uowFactory)
        {
            _gateway = gateway; _user = user; _clock = clock; _links = links; _emails = emails;
        }

        /// <summary>Tra ve link sang trang thanh toan VNPay.</summary>
        public Result<string> StartVnPay(long orderId, string clientIp)
        {
            if (!_user.IsAuthenticated) return Result.Fail<string>("Bạn cần đăng nhập.");
            return RunWithRetry(uow =>
            {
                var order = uow.Orders.Get(orderId);
                if (order == null || order.Username != Account.NormalizeUsername(_user.Username))
                    return Result.NotFound<string>("Không tìm thấy đơn hàng.");

                foreach (var line in order.StartPayment())          // thanh toan lai sau lan that bai: tru kho lai
                {
                    var book = uow.Books.Get(line.BookId);
                    if (book == null) return Result.Fail<string>("Có sách trong đơn không còn bán, bạn đặt đơn mới nhé.");
                    book.TakeStock(line.Quantity);
                    uow.Books.Update(book);
                }
                uow.Orders.Update(order);

                var now = _clock.Now;
                string url = _gateway.CreatePaymentUrl(new PaymentRequest
                {
                    TxnRef = order.Id + "-" + now.ToString("yyyyMMddHHmmss") + "-" + Guid.NewGuid().ToString("N").Substring(0, 4),
                    Amount = order.Total.Amount,
                    OrderInfo = "Thanh toan don hang " + order.Id + " tai Nha Sach SGK",
                    ReturnUrl = _links.Absolute("PaymentReturn.aspx"),
                    ClientIp = clientIp,
                    CreatedAt = now
                });
                return Result.Ok(url);
            });
        }

        public PaymentOutcome HandleCallback(IDictionary<string, string> query)
        {
            var cb = _gateway.ParseCallback(query);
            if (!cb.SignatureValid)
                return new PaymentOutcome { Kind = PaymentOutcomeKind.InvalidSignature, Message = "Chữ ký không hợp lệ. Giao dịch bị từ chối." };

            long orderId;
            var dash = (cb.TxnRef ?? "").IndexOf('-');
            if (dash <= 0 || !long.TryParse(cb.TxnRef.Substring(0, dash), out orderId))
                return new PaymentOutcome { Kind = PaymentOutcomeKind.OrderNotFound, Message = "Không tìm thấy đơn hàng." };

            var result = RunWithRetry(uow =>
            {
                var order = uow.Orders.Get(orderId);
                if (order == null)
                    return Result.Ok(new PaymentOutcome { Kind = PaymentOutcomeKind.OrderNotFound, OrderId = orderId, Message = "Không tìm thấy đơn hàng." });
                var outcome = new PaymentOutcome { OrderId = orderId, ResponseCode = cb.ResponseCode };

                if (cb.Amount != order.Total.Amount)
                {
                    outcome.Kind = PaymentOutcomeKind.AmountMismatch;
                    outcome.Message = "Số tiền thanh toán không khớp với đơn hàng.";
                    return Result.Ok(outcome);
                }

                // Da xu ly TxnRef nay (trang tra ve + IPN, hoac khach bam F5) -> khong lam lai
                if (uow.Payments.GetByTxnRef(cb.TxnRef) != null)
                {
                    outcome.Kind = PaymentOutcomeKind.AlreadyProcessed;
                    outcome.OrderIsPaid = order.PaymentStatus == Domain.Enums.PaymentStatus.Paid;
                    outcome.Message = outcome.OrderIsPaid ? "Đơn đã được thanh toán." : "Giao dịch này đã được ghi nhận.";
                    return Result.Ok(outcome);
                }

                uow.Payments.Add(new Payment(uow.Payments.NextId(), order.Id, cb.Amount, cb.TxnRef, cb.BankCode,
                                             cb.ResponseCode, cb.PayDate, cb.RawData, _clock.Now));
                if (order.IsCancelled)
                {
                    // Don da bi huy truoc khi callback VNPay ve: van ghi bang Payments de doi soat hoan tien, KHONG doi trang thai / kho
                    outcome.Kind = PaymentOutcomeKind.Failed;
                    outcome.OrderIsPaid = false;
                    outcome.Message = cb.IsSuccess
                        ? "Đơn #" + order.Id + " đã bị hủy trước khi thanh toán hoàn tất. Giao dịch đã được ghi nhận, vui lòng liên hệ cửa hàng để hoàn tiền."
                        : "Đơn #" + order.Id + " đã bị hủy.";
                    return Result.Ok(outcome);
                }
                if (cb.IsSuccess)
                {
                    order.MarkPaid();
                    outcome.Kind = PaymentOutcomeKind.Paid;
                    outcome.OrderIsPaid = true;
                    outcome.Message = "Thanh toán thành công.";
                }
                else
                {
                    foreach (var line in order.MarkPaymentFailed())     // hoan kho
                    {
                        var book = uow.Books.Get(line.BookId);
                        if (book == null) continue;
                        book.ReturnStock(line.Quantity);
                        uow.Books.Update(book);
                    }
                    outcome.Kind = PaymentOutcomeKind.Failed;
                    outcome.OrderIsPaid = order.PaymentStatus == Domain.Enums.PaymentStatus.Paid;
                    outcome.Message = ReasonOf(cb.ResponseCode);
                }
                uow.Orders.Update(order);
                return Result.Ok(outcome);
            });

            if (!result.IsSuccess)
                return new PaymentOutcome { Kind = PaymentOutcomeKind.OrderNotFound, OrderId = orderId, Message = result.Error };
            if (result.Value.Kind == PaymentOutcomeKind.Paid && _emails != null)
                _emails.OrderPlaced(orderId);                      // email xac nhan (gui loi chi ghi nhat ky)
            return result.Value;
        }

        /// <summary>Ma loi VNPay thuong gap -> cau tieng Viet de hieu.</summary>
        public static string ReasonOf(string code)
        {
            switch (code)
            {
                case "24": return "Bạn đã hủy giao dịch.";
                case "11": return "Hết thời gian chờ thanh toán.";
                case "51": return "Tài khoản không đủ số dư.";
                case "65": return "Tài khoản vượt hạn mức giao dịch trong ngày.";
                case "12": return "Thẻ / tài khoản bị khóa.";
                case "13": case "79": return "Nhập sai mật khẩu xác thực (OTP) quá số lần quy định.";
                case "75": return "Ngân hàng đang bảo trì.";
                default: return "Giao dịch không thành công (mã " + (code ?? "?") + ").";
            }
        }
    }
}
