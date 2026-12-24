using System;
using BookStore.Domain.Entities;
using System.Collections.Generic;
using System.Linq;
using BookStore.Application.Abstractions.Persistence;
using BookStore.Application.Abstractions.Services;
using BookStore.Application.Common;
using BookStore.Application.Features.Orders;
using BookStore.Domain.Enums;

namespace BookStore.Application.Features.Admin
{
    public class AdminOrderRowDto
    {
        public long Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Username { get; set; }
        public string RecipientName { get; set; }
        public string Phone { get; set; }
        public decimal Total { get; set; }
        public int TotalQuantity { get; set; }
        public int Status { get; set; }
        public string StatusName { get; set; }
        public bool IsOnline { get; set; }
        public int PaymentStatus { get; set; }
        public string PaymentStatusName { get; set; }
        public bool IsCancelRequested { get; set; }
    }

    public class AdminOrderListDto
    {
        public List<AdminOrderRowDto> Items { get; set; } = new List<AdminOrderRowDto>();
        public int Total { get; set; }
        public int Page { get; set; }
        public int PageCount { get; set; }
        public string Filter { get; set; }
        public Dictionary<string, int> Counts { get; set; } = new Dictionary<string, int>();
    }

    /// <summary>
    /// Quan tri don hang (R16): 0 Cho xac nhan -> 1 Da xac nhan -> 2 Dang dong goi -> 3 Dang giao -> 4 Giao thanh cong; 5 Da huy.
    /// Moi lan chi di 1 buoc; huy duoc khi chua giao xong (hoan kho). Doi trang thai thi gui email cho khach (R10).
    /// </summary>
    public class OrderAdminUseCases : UseCaseBase
    {
        private const string NotAdmin = "Chỉ quản trị viên mới được làm việc này.";
        private readonly ICurrentUser _user;
        private readonly OrderEmails _emails;
        private readonly IClock _clock;

        public OrderAdminUseCases(IUnitOfWorkFactory uowFactory, ICurrentUser user, OrderEmails emails, IClock clock) : base(uowFactory)
        {
            _user = user; _emails = emails; _clock = clock;
        }

        /// <summary>Tab loc: "" tat ca, "0".."5" tung trang thai.</summary>
        public AdminOrderListDto List(string filter, string keyword, int page, int pageSize)
        {
            if (!_user.HasMenu(AdminMenuCodes.Orders)) return new AdminOrderListDto();
            int code;
            IReadOnlyCollection<OrderStatus> statuses = int.TryParse(filter, out code) && code >= 0 && code <= 5
                ? new[] { (OrderStatus)code } : null;
            filter = statuses == null ? "" : code.ToString();

            return Query(uow =>
            {
                var req = new PageRequest(page, pageSize);
                var result = uow.Orders.Search(statuses, TextSearch.Clean(keyword), req.Skip, req.PageSize);
                int pageCount = req.PageCountOf(result.Total);
                if (req.Page > pageCount)
                {
                    req = new PageRequest(pageCount, pageSize);
                    result = uow.Orders.Search(statuses, TextSearch.Clean(keyword), req.Skip, req.PageSize);
                }
                var counts = uow.Orders.CountAllByStatus();
                var dto = new AdminOrderListDto
                {
                    Items = result.Items.Select(o => new AdminOrderRowDto
                    {
                        Id = o.Id, CreatedAt = o.CreatedAt, Username = o.Username, RecipientName = o.RecipientName, Phone = o.Phone,
                        Total = o.Total.Amount, TotalQuantity = o.TotalQuantity, Status = (int)o.Status, StatusName = OrderTexts.Status(o.Status),
                        IsOnline = o.PaymentMethod == PaymentMethod.VnPay, PaymentStatus = (int)o.PaymentStatus,
                        PaymentStatusName = OrderTexts.Payment(o.PaymentStatus, o.PaymentMethod),
                        IsCancelRequested = o.IsCancelRequested
                    }).ToList(),
                    Total = result.Total, Page = req.Page, PageCount = pageCount, Filter = filter
                };
                dto.Counts[""] = counts.Values.Sum();
                for (int s = 0; s <= 5; s++) dto.Counts[s.ToString()] = counts.TryGetValue((OrderStatus)s, out var n) ? n : 0;
                return dto;
            });
        }

        /// <summary>Chuyen don sang buoc ke tiep, ghi nhat ky, roi email cho khach.</summary>
        public Result<string> Advance(long orderId)
        {
            if (!_user.HasMenu(AdminMenuCodes.Orders)) return Result.Fail<string>(NotAdmin);
            var r = RunWithRetry(uow =>
            {
                var o = uow.Orders.Get(orderId);
                if (o == null) return Result.NotFound<string>("Không tìm thấy đơn hàng.");
                o.MoveNext();
                uow.Orders.Update(o);
                string statusText = OrderTexts.Status(o.Status);
                AuditLogUseCases.Record(uow, _user.Username, "Chuyển trạng thái đơn", "Đơn #" + o.Id, "→ " + statusText, _clock.Now);
                return Result.Ok(statusText);
            });
            if (r.IsSuccess && _emails != null) _emails.StatusChanged(orderId);
            return r;
        }

        /// <summary>
        /// Cua hang doi chieu tai khoan ngan hang, thay tien chuyen khoan cua don roi moi bam: ghi Payments, don "Da thanh toan".
        /// Bam 2 lan: lan sau bao "da duoc thanh toan" (StartPayment).
        /// </summary>
        public Result<string> ConfirmTransfer(long orderId)
        {
            if (!_user.HasMenu(AdminMenuCodes.Orders)) return Result.Fail<string>(NotAdmin);
            var r = RunWithRetry(uow =>
            {
                var o = uow.Orders.Get(orderId);
                if (o == null) return Result.NotFound<string>("Không tìm thấy đơn hàng.");
                foreach (var line in o.StartPayment())       // lan VNPay truoc that bai da tra kho: tru lai
                {
                    var b = uow.Books.Get(line.BookId);
                    if (b == null) return Result.Fail<string>("Có sách trong đơn không còn bán. Hãy hủy đơn và hoàn tiền cho khách.");
                    b.TakeStock(line.Quantity);
                    uow.Books.Update(b);
                }
                o.MarkPaid();
                uow.Payments.Add(new Payment(uow.Payments.NextId(), o.Id, o.Total.Amount, "CK-" + o.Id, null, "00",
                                             _clock.Now, "Chuyen khoan, xac nhan boi " + _user.Username, _clock.Now));
                uow.Orders.Update(o);
                AuditLogUseCases.Record(uow, _user.Username, "Xác nhận chuyển khoản", "Đơn #" + o.Id,
                    "Số tiền " + o.Total.Amount.ToString("N0") + "đ", _clock.Now);
                return Result.Ok("Đã xác nhận nhận tiền cho đơn #" + o.Id + ". Khách đã được gửi email.");
            });
            if (r.IsSuccess && _emails != null) _emails.OrderPlaced(orderId);
            return r;
        }

        /// <summary>Quan tri vien duyet yeu cau huy don cua khach: huy don, hoan kho, ghi nhat ky va gui email.</summary>
        public Result<string> ApproveCancel(long orderId)
        {
            if (!_user.HasMenu(AdminMenuCodes.Orders)) return Result.Fail<string>(NotAdmin);
            var r = RunWithRetry(uow =>
            {
                var o = uow.Orders.Get(orderId);
                if (o == null) return Result.NotFound<string>("Không tìm thấy đơn hàng.");
                if (!o.IsCancelRequested) return Result.Fail<string>("Đơn này không có yêu cầu hủy đang chờ duyệt.");
                bool paidOnline = o.PaymentStatus == PaymentStatus.Paid && o.PaymentMethod == PaymentMethod.VnPay;
                foreach (var line in o.Cancel(o.CancelReason))
                {
                    var b = uow.Books.Get(line.BookId);
                    if (b == null) continue;
                    b.ReturnStock(line.Quantity);
                    uow.Books.Update(b);
                }
                uow.Orders.Update(o);
                AuditLogUseCases.Record(uow, _user.Username, "Duyệt yêu cầu hủy đơn", "Đơn #" + o.Id,
                    "Lý do khách chọn: " + o.CancelReason, _clock.Now);
                return Result.Ok(paidOnline
                    ? "Đã xác nhận hủy đơn #" + o.Id + ". Đơn đã thanh toán trực tuyến: nhớ hoàn tiền cho khách."
                    : "Đã xác nhận hủy đơn #" + o.Id + " và trả sách lại kho.");
            });
            if (r.IsSuccess && _emails != null) _emails.StatusChanged(orderId);
            return r;
        }

        /// <summary>Quan tri vien tu choi yeu cau huy don cua khach (giu don de tiep tuc xu ly).</summary>
        public Result<string> RejectCancel(long orderId)
        {
            if (!_user.HasMenu(AdminMenuCodes.Orders)) return Result.Fail<string>(NotAdmin);
            return RunWithRetry(uow =>
            {
                var o = uow.Orders.Get(orderId);
                if (o == null) return Result.NotFound<string>("Không tìm thấy đơn hàng.");
                string prevReason = o.CancelReason;
                o.RejectCancelRequest();
                uow.Orders.Update(o);
                AuditLogUseCases.Record(uow, _user.Username, "Từ chối yêu cầu hủy đơn", "Đơn #" + o.Id,
                    "Giữ đơn (lý do khách gửi: " + prevReason + ")", _clock.Now);
                return Result.Ok("Đã từ chối yêu cầu hủy đơn #" + o.Id + ". Bạn có thể tiếp tục xử lý đơn.");
            });
        }

        /// <summary>Cua hang huy don (chua giao xong): hoan kho neu don dang giu hang, luu ly do, ghi nhat ky, email cho khach.</summary>
        public Result<string> Cancel(long orderId, string reason = null)
        {
            if (!_user.HasMenu(AdminMenuCodes.Orders)) return Result.Fail<string>(NotAdmin);
            var r = RunWithRetry(uow =>
            {
                var o = uow.Orders.Get(orderId);
                if (o == null) return Result.NotFound<string>("Không tìm thấy đơn hàng.");
                bool paidOnline = o.PaymentStatus == PaymentStatus.Paid && o.PaymentMethod == PaymentMethod.VnPay;
                foreach (var line in o.Cancel(reason))
                {
                    var b = uow.Books.Get(line.BookId);
                    if (b == null) continue;
                    b.ReturnStock(line.Quantity);
                    uow.Books.Update(b);
                }
                uow.Orders.Update(o);
                AuditLogUseCases.Record(uow, _user.Username, "Hủy đơn hàng", "Đơn #" + o.Id,
                    string.IsNullOrWhiteSpace(o.CancelReason) ? "Cửa hàng hủy đơn" : "Lý do: " + o.CancelReason, _clock.Now);
                return Result.Ok(paidOnline
                    ? "Đã hủy đơn #" + o.Id + ". Đơn đã thanh toán trực tuyến: nhớ hoàn tiền cho khách."
                    : "Đã hủy đơn #" + o.Id + " và trả sách lại kho.");
            });
            if (r.IsSuccess && _emails != null) _emails.StatusChanged(orderId);
            return r;
        }
    }
}
