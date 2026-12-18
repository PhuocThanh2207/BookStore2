using System;
using System.Linq;
using BookStore.Application.Abstractions.Persistence;
using BookStore.Application.Abstractions.Services;
using BookStore.Application.Common;
using BookStore.Application.Features.Notifications;

namespace BookStore.Application.Features.Orders
{
    /// <summary>
    /// Email thong bao don hang (R10): dat don thanh cong, don doi trang thai (ngay 9).
    /// Goi SAU khi don da luu; gui loi thi chi ghi nhat ky, don van giu nguyen.
    /// </summary>
    public class OrderEmails : UseCaseBase
    {
        private readonly IEmailSender _email;
        private readonly IAppLog _log;
        private readonly ISiteLinks _links;

        public OrderEmails(IUnitOfWorkFactory uowFactory, IEmailSender email, IAppLog log, ISiteLinks links) : base(uowFactory)
        {
            _email = email; _log = log; _links = links;
        }

        /// <summary>Tra ve true neu gui duoc.</summary>
        public bool OrderPlaced(long orderId) =>
            Send(orderId, o => "Đã nhận đơn #" + o.Id, o =>
                "<p>Cảm ơn bạn đã đặt sách tại Nhà Sách SGK. Cửa hàng sẽ gọi xác nhận trong giờ làm việc.</p>");

        /// <summary>Dung o trang quan tri khi chuyen trang thai don.</summary>
        public bool StatusChanged(long orderId) =>
            Send(orderId, o => "Đơn #" + o.Id + ": " + OrderTexts.Status(o.Status), o =>
                "<p>Đơn hàng của bạn vừa chuyển sang trạng thái <b>" + EmailTemplates.E(OrderTexts.Status(o.Status)) + "</b>.</p>");

        private bool Send(long orderId, Func<Domain.Entities.Order, string> subject, Func<Domain.Entities.Order, string> intro)
        {
            try
            {
                var msg = Query(uow =>
                {
                    var o = uow.Orders.Get(orderId);
                    var account = o == null ? null : uow.Accounts.Get(o.Username);
                    if (o == null || account == null) return null;

                    var lines = o.Lines.Select(l =>
                    {
                        var b = uow.Books.Get(l.BookId);
                        return Tuple.Create(b == null ? "Sách #" + l.BookId : b.Title, l.Quantity.Value, l.LineTotal.Amount);
                    });
                    string body = "<p>Chào " + EmailTemplates.E(account.FullName) + ",</p>" + intro(o)
                        + "<p><b>Mã đơn:</b> #" + o.Id + "<br/><b>Ngày đặt:</b> " + o.CreatedAt.ToString("HH:mm dd/MM/yyyy")
                        + "<br/><b>Thanh toán:</b> " + EmailTemplates.E(OrderTexts.Method(o.PaymentMethod))
                        + "<br/><b>Giao tới:</b> " + EmailTemplates.E(o.RecipientName) + " – " + EmailTemplates.E(o.Phone)
                        + ", " + EmailTemplates.E(o.Address) + "</p>"
                        + EmailTemplates.OrderTable(lines.ToList(), o.Total.Amount)
                        + EmailTemplates.Button(_links.Absolute("OrderDetail.aspx?id=" + o.Id), "Xem đơn hàng");
                    return new EmailMessage { To = account.Email, Subject = subject(o), HtmlBody = EmailTemplates.Layout(subject(o), body) };
                });
                if (msg == null) return false;
                _email.Send(msg);
                return true;
            }
            catch (Exception ex)
            {
                _log.Error("Gửi email đơn #" + orderId + " thất bại", ex);
                return false;
            }
        }
    }
}
