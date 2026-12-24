using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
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

        /// <summary>Tien da ve nhung don da huy (hoac het hang nen vua bi huy) -> cua hang phai hoan tien.</summary>
        public bool NeedsRefund { get; set; }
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
        private readonly IBankTransactionFeed _bank;
        private readonly IAppLog _log;

        public PaymentUseCases(IUnitOfWorkFactory uowFactory, IPaymentGateway gateway, ICurrentUser user,
                               IClock clock, ISiteLinks links, OrderEmails emails,
                               IBankTransactionFeed bank = null, IAppLog log = null) : base(uowFactory)
        {
            _gateway = gateway; _user = user; _clock = clock; _links = links; _emails = emails; _bank = bank; _log = log;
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

                var held = HoldStock(uow, order);
                if (!held.IsSuccess) return Result.Fail<string>(held.Error);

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

        /// <summary>
        /// Khach chon chuyen khoan bang ma QR: kiem tra don va giu hang (lan VNPay truoc that bai thi tru kho lai).
        /// Cua hang xac nhan da nhan tien o trang quan tri (OrderAdminUseCases.ConfirmTransfer).
        /// </summary>
        public Result StartTransfer(long orderId)
        {
            if (!_user.IsAuthenticated) return Result.Fail("Bạn cần đăng nhập.");
            return RunWithRetry(uow =>
            {
                var order = uow.Orders.Get(orderId);
                if (order == null || order.Username != Account.NormalizeUsername(_user.Username))
                    return Result.NotFound<bool>("Không tìm thấy đơn hàng.");
                return HoldStock(uow, order);
            }).WithoutValue();
        }

        private static Result<bool> HoldStock(IUnitOfWork uow, Order order)
        {
            foreach (var line in order.StartPayment())          // thanh toan lai sau lan that bai: tru kho lai
            {
                var book = uow.Books.Get(line.BookId);
                if (book == null) return Result.Fail<bool>("Có sách trong đơn không còn bán, bạn đặt đơn mới nhé.");
                book.TakeStock(line.Quantity);
                uow.Books.Update(book);
            }
            uow.Orders.Update(order);
            return Result.Ok(true);
        }

        /// <summary>
        /// Tien ve sau khi 1 lan khac da that bai (kho da tra): tru kho lai. Khong du hang -> khong tru gi, tra false.
        /// </summary>
        private static bool TryRetakeStock(IUnitOfWork uow, Order order)
        {
            var items = order.Lines.Select(l => new { Book = uow.Books.Get(l.BookId), l.Quantity }).ToList();
            if (items.Any(i => i.Book == null || i.Book.IsHidden || i.Book.Stock < i.Quantity.Value)) return false;
            foreach (var i in items)
            {
                i.Book.TakeStock(i.Quantity);
                uow.Books.Update(i.Book);
            }
            return true;
        }

        /// <summary>
        /// Da nhan tien. Kho da tra o lan that bai truoc ma nay khong du hang: huy don, van ghi nhan tien de hoan lai.
        /// </summary>
        private static void ReceiveMoney(IUnitOfWork uow, Order order)
        {
            if (order.MustRetakeStock && !TryRetakeStock(uow, order)) order.Cancel();
            order.MarkPaid();
        }

        // ---------- Tu xac nhan chuyen khoan QR ----------

        private static readonly Regex MemoPattern = new Regex(@"DH(\d{6,18})(?!\d)", RegexOptions.IgnoreCase);
        private static readonly TimeSpan SyncEvery = TimeSpan.FromSeconds(4), RetryAfterError = TimeSpan.FromSeconds(30);
        private readonly object _syncGate = new object();
        private DateTime _nextSync = DateTime.MinValue;

        /// <summary>true = da noi dich vu doc giao dich ngan hang, khong can cua hang bam xac nhan.</summary>
        public bool AutoConfirmTransfers => _bank != null;

        /// <summary>
        /// Doc cac giao dich tien vao moi nhat, khop noi dung "DH000062" + DUNG so tien + chuyen sau luc dat don
        /// thi don thanh "Da thanh toan". Nhieu khach cung cho thi van chi hoi ngan hang 1 lan moi 4 giay
        /// (SePay gioi han 3 lan / giay). Loi ket noi chi ghi nhat ky, 30 giay sau thu lai.
        /// </summary>
        public void SyncTransfers()
        {
            if (_bank == null || !Monitor.TryEnter(_syncGate)) return;
            try
            {
                if (_clock.Now < _nextSync) return;
                _nextSync = _clock.Now + SyncEvery;
                foreach (var tx in _bank.RecentIncoming()) ConfirmTransfer(tx);
            }
            catch (Exception ex)
            {
                _nextSync = _clock.Now + RetryAfterError;
                if (_log != null) _log.Error("Đọc giao dịch ngân hàng thất bại", ex);
            }
            finally { Monitor.Exit(_syncGate); }
        }

        private void ConfirmTransfer(BankTransaction tx)
        {
            long orderId;
            var memo = MemoPattern.Match(tx.Content ?? "");
            if (!memo.Success || !long.TryParse(memo.Groups[1].Value, out orderId)) return;
            var result = RunWithRetry(uow =>
            {
                var order = uow.Orders.Get(orderId);
                if (order == null || order.PaymentMethod != Domain.Enums.PaymentMethod.VnPay
                    || order.PaymentStatus == Domain.Enums.PaymentStatus.Paid
                    || tx.Amount != order.Total.Amount                       // sai so tien: de cua hang tu xu ly
                    || tx.Time < order.CreatedAt.AddMinutes(-2))             // giao dich cu, khong phai cua don nay
                    return Result.Ok(false);
                // TxnRef trung voi nut xac nhan tay (OrderAdminUseCases.ConfirmTransfer): moi don chi ghi nhan 1 lan
                uow.Payments.Add(new Payment(uow.Payments.NextId(), order.Id, tx.Amount, "CK-" + order.Id, null, "00",
                                             tx.Time, "SePay " + tx.Id + " | " + tx.BankCode + " | " + tx.Content, _clock.Now));
                ReceiveMoney(uow, order);
                uow.Orders.Update(order);
                return Result.Ok(!order.NeedsRefund);
            });
            if (result.IsSuccess && result.Value && _emails != null) _emails.OrderPlaced(orderId);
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
                    outcome.NeedsRefund = order.NeedsRefund;
                    outcome.Message = outcome.OrderIsPaid ? "Đơn đã được thanh toán." : "Giao dịch này đã được ghi nhận.";
                    return Result.Ok(outcome);
                }

                uow.Payments.Add(new Payment(uow.Payments.NextId(), order.Id, cb.Amount, cb.TxnRef, cb.BankCode,
                                             cb.ResponseCode, cb.PayDate, cb.RawData, _clock.Now));
                if (order.IsCancelled)
                {
                    // Don da bi huy truoc khi callback VNPay ve: van ghi bang Payments; neu tien da ve thi bat NeedsRefund de cua hang hoan tien
                    if (cb.IsSuccess)
                    {
                        order.MarkPaid();
                        uow.Orders.Update(order);
                        outcome.Kind = PaymentOutcomeKind.Paid;
                        outcome.OrderIsPaid = true;
                        outcome.NeedsRefund = order.NeedsRefund;
                        outcome.Message = "Đơn #" + order.Id + " đã bị hủy trước khi thanh toán hoàn tất. Giao dịch đã được ghi nhận, cửa hàng sẽ hoàn tiền cho bạn.";
                    }
                    else
                    {
                        outcome.Kind = PaymentOutcomeKind.Failed;
                        outcome.OrderIsPaid = false;
                        outcome.Message = "Đơn #" + order.Id + " đã bị hủy.";
                    }
                    return Result.Ok(outcome);
                }
                if (cb.IsSuccess)
                {
                    ReceiveMoney(uow, order);
                    outcome.Kind = PaymentOutcomeKind.Paid;
                    outcome.OrderIsPaid = true;
                    outcome.NeedsRefund = order.NeedsRefund;
                    outcome.Message = order.NeedsRefund
                        ? "Đã nhận tiền nhưng đơn đã hủy. Cửa hàng sẽ hoàn tiền cho bạn."
                        : "Thanh toán thành công.";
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
            if (result.Value.Kind == PaymentOutcomeKind.Paid && !result.Value.NeedsRefund && _emails != null)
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
