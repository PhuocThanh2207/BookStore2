using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using BookStore.Domain.Common;
using BookStore.Domain.Enums;
using BookStore.Domain.ValueObjects;

namespace BookStore.Domain.Entities
{
    /// <summary>1 dong don hang (bang OrderDetails). Gia chot luc dat, khong doi theo gia sach sau nay.</summary>
    public class OrderLine
    {
        public OrderLine(long bookId, Quantity quantity, Money unitPrice)
        {
            BookId = bookId;
            Quantity = quantity;
            UnitPrice = unitPrice;
        }

        public long BookId { get; }
        public Quantity Quantity { get; }
        public Money UnitPrice { get; }
        public Money LineTotal => UnitPrice.Times(Quantity.Value);
    }

    /// <summary>
    /// Don hang (bang Orders). Luat:
    ///  - dat hang: co it nhat 1 dong, thong tin nguoi nhan hop le, tru kho tung cuon (R8);
    ///  - trang thai chi di toi: 0 Cho xac nhan -> 1 -> 2 -> 3 -> 4 Giao thanh cong; huy (5) khi chua giao;
    ///  - khach chi tu huy khi con "Cho xac nhan" (R11); huy thi hoan kho;
    ///  - don COD duoc tinh "da thanh toan" khi giao thanh cong.
    /// </summary>
    public class Order
    {
        private static readonly Regex PhonePattern = new Regex(@"^0\d{9,10}$");
        private readonly List<OrderLine> _lines;

        public long Id { get; private set; }
        public string Username { get; private set; }
        public string RecipientName { get; private set; }
        public string Phone { get; private set; }
        public string Address { get; private set; }
        public string Note { get; private set; }
        public Money Total { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public OrderStatus Status { get; private set; }
        public PaymentMethod PaymentMethod { get; private set; }
        public PaymentStatus PaymentStatus { get; private set; }
        public string CancelReason { get; private set; }
        public IReadOnlyList<OrderLine> Lines => _lines;

        public bool IsCancelled => Status == OrderStatus.Cancelled;
        public bool IsDelivered => Status == OrderStatus.Delivered;

        /// <summary>Buoc ke tiep (de trang quan tri hien dung 1 nut); null neu don da ket thuc.</summary>
        public OrderStatus? NextStatus => IsCancelled || IsDelivered ? (OrderStatus?)null : (OrderStatus)((byte)Status + 1);

        /// <summary>Khach da gui yeu cau huy don va dang cho quan tri vien xac nhan.</summary>
        public bool IsCancelRequested => !IsCancelled && !IsDelivered && !string.IsNullOrWhiteSpace(CancelReason);

        /// <summary>Cua hang duoc huy khi don chua giao thanh cong / chua huy.</summary>
        public bool CanStoreCancel => !IsCancelled && !IsDelivered;
        /// <summary>Khach gui yeu cau huy khi con "Cho xac nhan", chua tra tien online va chua gui yeu cau huy truoc do.</summary>
        public bool CanCustomerCancel => Status == OrderStatus.Pending && PaymentStatus != PaymentStatus.Paid && !IsCancelRequested;
        public int TotalQuantity => _lines.Sum(l => l.Quantity.Value);

        /// <summary>Dung khi doc tu CSDL.</summary>
        public Order(long id, string username, string recipientName, string phone, string address, string note,
                     Money total, DateTime createdAt, OrderStatus status, PaymentMethod paymentMethod,
                     PaymentStatus paymentStatus, IEnumerable<OrderLine> lines, string cancelReason = null)
        {
            Id = id;
            Username = username;
            RecipientName = recipientName;
            Phone = phone;
            Address = address;
            Note = note;
            Total = total;
            CreatedAt = createdAt;
            Status = status;
            PaymentMethod = paymentMethod;
            PaymentStatus = paymentStatus;
            CancelReason = cancelReason;
            _lines = (lines ?? Enumerable.Empty<OrderLine>()).ToList();
        }

        /// <summary>
        /// Tao don moi tu cac cuon sach trong gio va TRU KHO tung cuon.
        /// Use Case phai luu lai ca don lan cac Book da bi tru kho trong cung 1 giao dich.
        /// </summary>
        public static Order Place(long id, string username, string recipientName, string phone, string address,
                                  string note, PaymentMethod method, DateTime now,
                                  IEnumerable<KeyValuePair<Book, Quantity>> items)
        {
            DomainException.When(id <= 0, "Mã đơn không hợp lệ.");
            var list = (items ?? Enumerable.Empty<KeyValuePair<Book, Quantity>>()).ToList();
            DomainException.When(list.Count == 0, "Giỏ hàng đang trống, chưa đặt được đơn.");

            recipientName = (recipientName ?? "").Trim();
            phone = (phone ?? "").Trim();
            address = (address ?? "").Trim();
            note = (note ?? "").Trim();
            DomainException.When(recipientName.Length == 0, "Vui lòng nhập tên người nhận.");
            DomainException.When(recipientName.Length > 100, "Tên người nhận tối đa 100 ký tự.");
            DomainException.When(!PhonePattern.IsMatch(phone), "Số điện thoại gồm 10–11 số, bắt đầu bằng 0.");
            DomainException.When(address.Length < 5, "Vui lòng nhập địa chỉ giao hàng đầy đủ.");
            DomainException.When(address.Length > 200, "Địa chỉ tối đa 200 ký tự.");
            DomainException.When(note.Length > 500, "Ghi chú tối đa 500 ký tự.");

            var lines = new List<OrderLine>();
            foreach (var item in list)
            {
                item.Key.TakeStock(item.Value);          // het hang / ngung ban -> DomainException
                lines.Add(new OrderLine(item.Key.Id, item.Value, item.Key.Price));
            }

            var total = lines.Aggregate(new Money(0), (sum, l) => sum.Add(l.LineTotal));
            return new Order(id, username, recipientName, phone, address, note.Length == 0 ? null : note,
                             total, now, OrderStatus.Pending, method, PaymentStatus.Unpaid, lines);
        }

        /// <summary>Khach gui yeu cau huy don (chua huy ngay, cho cua hang xac nhan; chua hoan kho).</summary>
        public void RequestCancelByCustomer(string reason)
        {
            DomainException.When(IsCancelRequested, "Đơn này đã gửi yêu cầu hủy và đang chờ cửa hàng xác nhận.");
            DomainException.When(PaymentStatus == PaymentStatus.Paid && Status == OrderStatus.Pending,
                "Đơn đã thanh toán online nên không tự gửi hủy được. Bạn liên hệ cửa hàng để được hoàn tiền nhé.");
            DomainException.When(!CanCustomerCancel, "Đơn đã được cửa hàng xác nhận nên không gửi yêu cầu hủy được. Bạn liên hệ cửa hàng nhé.");
            reason = (reason ?? "").Trim();
            DomainException.When(reason.Length == 0, "Vui lòng chọn lý do hủy đơn.");
            DomainException.When(reason.Length > 300, "Lý do hủy đơn tối đa 300 ký tự.");
            CancelReason = reason;
        }

        /// <summary>Tu choi / rut lai yeu cau huy don (don tiep tuc duoc xu ly binh thuong).</summary>
        public void RejectCancelRequest()
        {
            DomainException.When(!IsCancelRequested, "Đơn này không có yêu cầu hủy đang chờ duyệt.");
            CancelReason = null;
        }

        /// <summary>Khach tu huy: chi khi con "Cho xac nhan". Tra ve cac dong can hoan kho.</summary>
        public IReadOnlyList<OrderLine> CancelByCustomer(string reason = null)
        {
            DomainException.When(PaymentStatus == PaymentStatus.Paid && Status == OrderStatus.Pending,
                "Đơn đã thanh toán online nên không tự hủy được. Bạn liên hệ cửa hàng để được hoàn tiền nhé.");
            DomainException.When(!CanCustomerCancel, "Đơn đã được cửa hàng xác nhận nên không tự hủy được. Bạn liên hệ cửa hàng nhé.");
            return Cancel(reason);
        }

        /// <summary>Cua hang huy: duoc khi chua giao thanh cong. Tra ve cac dong can hoan kho.</summary>
        public IReadOnlyList<OrderLine> Cancel(string reason = null)
        {
            DomainException.When(IsCancelled, "Đơn này đã bị hủy trước đó.");
            DomainException.When(IsDelivered, "Đơn đã giao thành công, không hủy được.");
            reason = (reason ?? "").Trim();
            DomainException.When(reason.Length > 300, "Lý do hủy đơn tối đa 300 ký tự.");
            bool held = HoldsStock;
            Status = OrderStatus.Cancelled;
            if (reason.Length > 0) CancelReason = reason;
            // Don VNPay thanh toan that bai da tra kho roi -> khong hoan lan nua
            return held ? (IReadOnlyList<OrderLine>)_lines : new List<OrderLine>();
        }

        /// <summary>Chuyen sang buoc ke tiep (trang quan tri - ngay 9).</summary>
        public void MoveNext()
        {
            DomainException.When(IsCancelled || IsDelivered, "Đơn đã kết thúc, không chuyển trạng thái được nữa.");
            DomainException.When(IsCancelRequested, "Đơn đang có yêu cầu hủy từ khách hàng. Vui lòng duyệt hủy hoặc từ chối yêu cầu hủy trước khi xử lý tiếp.");
            DomainException.When(PaymentMethod == PaymentMethod.VnPay && PaymentStatus != PaymentStatus.Paid,
                "Đơn thanh toán trực tuyến chưa thanh toán xong nên chưa xử lý được. Chờ khách thanh toán hoặc hủy đơn.");
            Status = (OrderStatus)((byte)Status + 1);
            if (IsDelivered && PaymentMethod == PaymentMethod.Cod) PaymentStatus = PaymentStatus.Paid;
        }

        // ---------- Thanh toan online (VNPay, R9) ----------

        /// <summary>
        /// Don dang giu hang trong kho: moi don chua huy, TRU don VNPay thanh toan that bai
        /// (luc that bai da tra kho; thanh toan lai thi tru kho lai).
        /// </summary>
        public bool HoldsStock => !IsCancelled && !(PaymentMethod == PaymentMethod.VnPay && PaymentStatus == PaymentStatus.Failed);

        /// <summary>Con thanh toan online duoc: don VNPay, chua huy, chua tra tien.</summary>
        public bool CanPayOnline => PaymentMethod == PaymentMethod.VnPay && !IsCancelled && PaymentStatus != PaymentStatus.Paid;

        /// <summary>
        /// Chuan bi thanh toan (lan dau hoac thanh toan lai). Tra ve cac dong can TRU KHO LAI
        /// neu lan truoc that bai (da tra kho); con dang giu hang thi tra ve rong.
        /// </summary>
        public IReadOnlyList<OrderLine> StartPayment()
        {
            DomainException.When(PaymentMethod != PaymentMethod.VnPay, "Đơn này trả tiền khi nhận hàng, không thanh toán online.");
            DomainException.When(IsCancelled, "Đơn đã bị hủy, không thanh toán được.");
            DomainException.When(PaymentStatus == PaymentStatus.Paid, "Đơn này đã được thanh toán.");
            if (PaymentStatus != PaymentStatus.Failed) return new List<OrderLine>();
            PaymentStatus = PaymentStatus.Unpaid;          // lai giu hang
            return _lines;
        }

        /// <summary>
        /// Lan truoc that bai nen kho da duoc tra lai: truoc khi MarkPaid() phai TRU KHO LAI cac dong cua don.
        /// </summary>
        public bool MustRetakeStock => PaymentMethod == PaymentMethod.VnPay && !IsCancelled && PaymentStatus == PaymentStatus.Failed;

        /// <summary>Don da huy nhung tien online da ve: cua hang phai hoan tien cho khach.</summary>
        public bool NeedsRefund => PaymentMethod == PaymentMethod.VnPay && IsCancelled && PaymentStatus == PaymentStatus.Paid;

        /// <summary>Da nhan tien online (so tien da duoc kiem truoc). Don da huy van ghi nhan de hoan tien (NeedsRefund).</summary>
        public void MarkPaid()
        {
            DomainException.When(PaymentMethod != PaymentMethod.VnPay, "Đơn này không thanh toán online.");
            PaymentStatus = PaymentStatus.Paid;
        }

        /// <summary>VNPay bao huy / loi: danh dau that bai va tra ve cac dong can HOAN KHO.</summary>
        public IReadOnlyList<OrderLine> MarkPaymentFailed()
        {
            DomainException.When(PaymentMethod != PaymentMethod.VnPay, "Đơn này không thanh toán online.");
            if (PaymentStatus == PaymentStatus.Paid) return new List<OrderLine>();   // da tra tien roi: bo qua bao loi muon
            bool held = HoldsStock;
            PaymentStatus = PaymentStatus.Failed;
            return held ? (IReadOnlyList<OrderLine>)_lines : new List<OrderLine>();
        }
    }
}
