using System;
using System.Collections.Generic;
using System.Linq;
using BookStore.Application.Abstractions.Persistence;
using BookStore.Application.Abstractions.Services;
using BookStore.Application.Common;
using BookStore.Domain.Entities;
using BookStore.Domain.Enums;
using BookStore.Domain.ValueObjects;

namespace BookStore.Application.Features.Orders
{
    public class PlaceOrderRequest
    {
        public string RecipientName { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Note { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
    }

    public class OrderLineDto
    {
        public long BookId { get; set; }
        public string Title { get; set; }
        public string Image { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
    }

    public class OrderSummaryDto
    {
        public long Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public int Status { get; set; }
        public string StatusName { get; set; }
        public string PaymentMethodName { get; set; }
        public int PaymentStatus { get; set; }
        public string PaymentStatusName { get; set; }
        public decimal Total { get; set; }
        public int TotalQuantity { get; set; }
        public int LineCount { get; set; }
        public bool CanCancel { get; set; }
        /// <summary>Khach da gui yeu cau huy va dang cho quan tri vien xac nhan.</summary>
        public bool IsCancelRequested { get; set; }

        /// <summary>Don VNPay chua tra tien (hoac lan truoc that bai) -> hien nut "Thanh toan VNPay".</summary>
        public bool CanPayOnline { get; set; }
        public bool IsOnlinePayment { get; set; }
        public List<string> Covers { get; set; } = new List<string>();
    }

    public class ReviewDto
    {
        public long Id { get; set; }
        public int Stars { get; set; }
        public string Content { get; set; }
        public string Username { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsHidden { get; set; }
        public string AdminReply { get; set; }
        public DateTime? RepliedAt { get; set; }
    }

    public class OrderDetailDto : OrderSummaryDto
    {
        /// <summary>Ten buoc ke tiep (nut cua trang quan tri); null neu don da ket thuc.</summary>
        public string NextStatusName { get; set; }

        /// <summary>Quan tri: chuyen buoc duoc (don VNPay phai thanh toan xong).</summary>
        public bool CanAdvance { get; set; }
        public bool CanStoreCancel { get; set; }

        /// <summary>Don da huy nhung khach da tra tien online: phai hoan tien.</summary>
        public bool NeedsRefund { get; set; }

        public ReviewDto Review { get; set; }

        /// <summary>Khach: don giao thanh cong, chua danh gia.</summary>
        public bool CanReview { get; set; }

        public string Username { get; set; }
        public string RecipientName { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Note { get; set; }
        public string CancelReason { get; set; }
        public List<OrderLineDto> Lines { get; set; } = new List<OrderLineDto>();
    }

    public class MyOrdersDto
    {
        public List<OrderSummaryDto> Orders { get; set; } = new List<OrderSummaryDto>();
        public int Total { get; set; }
        public int Page { get; set; }
        public int PageCount { get; set; }
        public string Filter { get; set; }

        /// <summary>So don cua tung tab loc: "", cho-xac-nhan, dang-xu-ly, da-giao, da-huy.</summary>
        public Dictionary<string, int> Counts { get; set; } = new Dictionary<string, int>();
    }

    /// <summary>Ten hien thi cua trang thai don / thanh toan (dung chung cho trang va email).</summary>
    public static class OrderTexts
    {
        public static readonly string[] StatusNames =
            { "Chờ xác nhận", "Đã xác nhận", "Đang đóng gói", "Đang giao hàng", "Giao thành công", "Đã hủy" };

        public static string Status(OrderStatus s) => StatusNames[(int)s];

        public static string Method(PaymentMethod m) =>
            m == PaymentMethod.VnPay ? "Thanh toán trực tuyến (chuyển khoản)" : "Trả tiền khi nhận hàng (COD)";

        public static string Payment(PaymentStatus p, PaymentMethod m)
        {
            switch (p)
            {
                case PaymentStatus.Paid: return "Đã thanh toán";
                case PaymentStatus.Failed: return "Thanh toán thất bại";
                default: return m == PaymentMethod.Cod ? "Thu tiền khi giao" : "Chờ thanh toán";
            }
        }
    }

    /// <summary>Use Case don hang phia khach (R8, R11): dat COD, xem don cua toi, huy don.</summary>
    public class OrderUseCases : UseCaseBase
    {
        /// <summary>Cac tab loc tren trang "Don cua toi".</summary>
        public static readonly IReadOnlyDictionary<string, OrderStatus[]> Filters = new Dictionary<string, OrderStatus[]>
        {
            { "", null },
            { "cho-xac-nhan", new[] { OrderStatus.Pending } },
            { "dang-xu-ly", new[] { OrderStatus.Confirmed, OrderStatus.Packing, OrderStatus.Shipping } },
            { "da-giao", new[] { OrderStatus.Delivered } },
            { "da-huy", new[] { OrderStatus.Cancelled } }
        };

        private readonly ICurrentUser _user;
        private readonly IClock _clock;
        private readonly OrderEmails _emails;

        public OrderUseCases(IUnitOfWorkFactory uowFactory, ICurrentUser user, IClock clock, OrderEmails emails) : base(uowFactory)
        {
            _user = user;
            _clock = clock;
            _emails = emails;
        }

        /// <summary>
        /// Dat hang tu gio CSDL: tao Orders + OrderDetails, tru kho, xoa gio - TAT CA trong 1 giao dich (R8).
        /// Hai nguoi cung mua cuon cuoi: nguoi sau bi xung dot khi luu -> thu lai, doc kho moi -> bao het hang.
        /// </summary>
        public Result<long> PlaceOrder(PlaceOrderRequest r)
        {
            if (!_user.IsAuthenticated) return Result.Fail<long>("Bạn cần đăng nhập để đặt hàng.");
            if (_user.IsAdmin) return Result.Fail<long>("Tài khoản quản trị không đặt hàng.");

            var placed = RunWithRetry(uow =>
            {
                var cart = uow.Carts.Get(_user.Username);
                if (cart.IsEmpty) return Result.Fail<long>("Giỏ hàng đang trống, chưa đặt được đơn.");

                var categories = uow.Categories.GetAll().ToDictionary(c => c.Id);
                var items = new List<KeyValuePair<Book, Quantity>>();
                foreach (var line in cart.Lines)
                {
                    var book = uow.Books.Get(line.Key);
                    bool catOk = book != null
                        && categories.TryGetValue(book.CategoryId, out var gr) && !gr.IsHidden
                        && (gr.ParentId == 0 || (categories.TryGetValue(gr.ParentId, out var lv) && !lv.IsHidden));
                    if (book == null || !catOk) return Result.Fail<long>("Có sách trong giỏ không còn bán. Bạn mở lại giỏ hàng để kiểm tra nhé.");
                    items.Add(new KeyValuePair<Book, Quantity>(book, new Quantity(line.Value)));
                }

                var order = Order.Place(uow.Orders.NextId(), _user.Username, r.RecipientName, r.Phone, r.Address,
                                        r.Note, r.PaymentMethod, _clock.Now, items);
                foreach (var item in items) uow.Books.Update(item.Key);   // da tru kho
                uow.Orders.Add(order);
                cart.Clear();
                uow.Carts.Save(_user.Username, cart, _clock.Now);
                return Result.Ok(order.Id);
            });

            // R10: email xac nhan gui SAU khi don da luu; gui loi chi ghi nhat ky, don van thanh cong
            // Don VNPay: gui email khi thanh toan thanh cong (PaymentUseCases), khong gui luc moi tao
            if (placed.IsSuccess && _emails != null && r.PaymentMethod == PaymentMethod.Cod) _emails.OrderPlaced(placed.Value);
            return placed;
        }

        public MyOrdersDto GetMyOrders(string filter, int page, int pageSize)
        {
            if (!_user.IsAuthenticated) return new MyOrdersDto();
            filter = filter != null && Filters.ContainsKey(filter) ? filter : "";

            return Query(uow =>
            {
                var req = new PageRequest(page, pageSize);
                var result = uow.Orders.GetByUser(_user.Username, Filters[filter], req.Skip, req.PageSize);
                int pageCount = req.PageCountOf(result.Total);
                if (req.Page > pageCount)
                {
                    req = new PageRequest(pageCount, pageSize);
                    result = uow.Orders.GetByUser(_user.Username, Filters[filter], req.Skip, req.PageSize);
                }

                var counts = uow.Orders.CountByStatus(_user.Username);
                var images = new Dictionary<long, Book>();
                return new MyOrdersDto
                {
                    Orders = result.Items.Select(o => Fill(new OrderSummaryDto(), o, uow, images)).ToList(),
                    Total = result.Total,
                    Page = req.Page,
                    PageCount = pageCount,
                    Filter = filter,
                    Counts = Filters.ToDictionary(f => f.Key,
                        f => f.Value == null ? counts.Values.Sum() : f.Value.Sum(s => counts.TryGetValue(s, out var n) ? n : 0))
                };
            });
        }

        /// <summary>Chi tiet don: chu don hoac quan tri vien moi xem duoc; nguoi khac -> null (nhu khong ton tai).</summary>
        public OrderDetailDto GetOrder(long id)
        {
            if (!_user.IsAuthenticated) return null;
            return Query(uow =>
            {
                var order = uow.Orders.Get(id);
                if (order == null || !CanSee(order)) return null;

                var books = new Dictionary<long, Book>();
                var dto = Fill(new OrderDetailDto
                {
                    Username = order.Username,
                    RecipientName = order.RecipientName,
                    Phone = order.Phone,
                    Address = order.Address,
                    Note = order.Note,
                    CancelReason = order.CancelReason
                }, order, uow, books);
                var next = order.NextStatus;
                dto.NextStatusName = next.HasValue ? OrderTexts.Status(next.Value) : null;
                dto.CanAdvance = next.HasValue && !order.IsCancelRequested && !(order.PaymentMethod == PaymentMethod.VnPay && order.PaymentStatus != PaymentStatus.Paid);
                dto.CanStoreCancel = order.CanStoreCancel;
                dto.NeedsRefund = order.NeedsRefund;
                var review = uow.Reviews.GetByOrder(order.Id);
                if (review != null)
                    dto.Review = new ReviewDto
                    {
                        Id = review.Id, Stars = review.Rating.Stars, Content = review.Content, Username = review.Username,
                        CreatedAt = review.CreatedAt, IsHidden = review.IsHidden, AdminReply = review.AdminReply, RepliedAt = review.RepliedAt
                    };
                dto.CanReview = review == null && order.IsDelivered && order.Username == Account.NormalizeUsername(_user.Username);
                dto.Lines = order.Lines.Select(l =>
                {
                    var b = BookOf(uow, books, l.BookId);
                    return new OrderLineDto
                    {
                        BookId = l.BookId,
                        Title = b == null ? "Sách #" + l.BookId : b.Title,
                        Image = b == null ? null : b.Image,
                        Quantity = l.Quantity.Value,
                        UnitPrice = l.UnitPrice.Amount,
                        LineTotal = l.LineTotal.Amount
                    };
                }).ToList();
                return dto;
            });
        }

        /// <summary>Khach gui yeu cau huy don (kem ly do bat buoc), cho quan tri vien xac nhan truoc khi huy that su.</summary>
        public Result CancelMyOrder(long id, string reason = null)
        {
            if (!_user.IsAuthenticated) return Result.Fail("Bạn cần đăng nhập.");
            var result = RunWithRetry(uow =>
            {
                var order = uow.Orders.Get(id);
                if (order == null || order.Username != Account.NormalizeUsername(_user.Username))
                    return Result.NotFound<bool>("Không tìm thấy đơn hàng.");

                order.RequestCancelByCustomer(reason);
                uow.Orders.Update(order);
                return Result.Ok(true);
            });
            return result.WithoutValue();
        }

        /// <summary>Khach rut lai yeu cau huy don truoc khi quan tri vien duyet.</summary>
        public Result WithdrawCancelRequest(long id)
        {
            if (!_user.IsAuthenticated) return Result.Fail("Bạn cần đăng nhập.");
            var result = RunWithRetry(uow =>
            {
                var order = uow.Orders.Get(id);
                if (order == null || order.Username != Account.NormalizeUsername(_user.Username))
                    return Result.NotFound<bool>("Không tìm thấy đơn hàng.");

                order.RejectCancelRequest();
                uow.Orders.Update(order);
                return Result.Ok(true);
            });
            return result.WithoutValue();
        }

        // ---------- ho tro ----------

        private bool CanSee(Order order) =>
            _user.HasMenu(AdminMenuCodes.Orders) || order.Username == Account.NormalizeUsername(_user.Username);

        private static Book BookOf(IUnitOfWork uow, IDictionary<long, Book> cache, long id)
        {
            if (!cache.TryGetValue(id, out var b)) cache[id] = b = uow.Books.Get(id);
            return b;
        }

        private static T Fill<T>(T dto, Order o, IUnitOfWork uow, IDictionary<long, Book> books) where T : OrderSummaryDto
        {
            dto.Id = o.Id;
            dto.CreatedAt = o.CreatedAt;
            dto.Status = (int)o.Status;
            dto.StatusName = OrderTexts.Status(o.Status);
            dto.PaymentMethodName = OrderTexts.Method(o.PaymentMethod);
            dto.PaymentStatus = (int)o.PaymentStatus;
            dto.PaymentStatusName = OrderTexts.Payment(o.PaymentStatus, o.PaymentMethod);
            dto.Total = o.Total.Amount;
            dto.TotalQuantity = o.TotalQuantity;
            dto.LineCount = o.Lines.Count;
            dto.CanCancel = o.CanCustomerCancel;
            dto.IsCancelRequested = o.IsCancelRequested;
            dto.CanPayOnline = o.CanPayOnline;
            dto.IsOnlinePayment = o.PaymentMethod == PaymentMethod.VnPay;
            dto.Covers = o.Lines.Take(3).Select(l => BookOf(uow, books, l.BookId)).Where(b => b != null).Select(b => b.Image).ToList();
            return dto;
        }
    }
}
