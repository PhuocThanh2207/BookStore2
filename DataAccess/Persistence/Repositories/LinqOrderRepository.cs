using System.Collections.Generic;
using System.Linq;
using BookStore.Application.Abstractions.Persistence;
using BookStore.Application.Common;
using BookStore.Domain.Enums;
using BookStore.Domain.ValueObjects;

namespace DataAccess.Persistence.Repositories
{
    using DomainOrder = BookStore.Domain.Entities.Order;
    using DomainOrderLine = BookStore.Domain.Entities.OrderLine;
    using DomainAccount = BookStore.Domain.Entities.Account;

    /// <summary>Hien thuc IOrderRepository tren Orders + OrderDetails.</summary>
    internal class LinqOrderRepository : IOrderRepository
    {
        private readonly BookStoreDataContext _db;

        public LinqOrderRepository(BookStoreDataContext db)
        {
            _db = db;
        }

        public DomainOrder Get(long id)
        {
            var row = _db.Orders.SingleOrDefault(o => o.ID_OD == id);
            return row == null ? null : ToEntity(row, _db.OrderDetails.Where(d => d.ID_OD == id).ToList());
        }

        public PagedResult<DomainOrder> GetByUser(string username, IReadOnlyCollection<OrderStatus> statuses, int skip, int take)
        {
            var name = DomainAccount.NormalizeUsername(username);
            var rows = _db.Orders.Where(o => o.Username == name);
            if (statuses != null)
            {
                var codes = statuses.Select(s => (byte)s).ToList();
                rows = rows.Where(o => codes.Contains(o.Status));
            }

            int total = rows.Count();
            var page = rows.OrderByDescending(o => o.CreaDate).ThenByDescending(o => o.ID_OD)
                           .Skip(skip).Take(take).ToList();

            // Lay het dong cua ca trang trong 1 truy van (tranh N+1)
            var ids = page.Select(o => o.ID_OD).ToList();
            var details = _db.OrderDetails.Where(d => ids.Contains(d.ID_OD)).ToList().ToLookup(d => d.ID_OD);
            return new PagedResult<DomainOrder>(page.Select(o => ToEntity(o, details[o.ID_OD])).ToList(), total);
        }

        public IDictionary<OrderStatus, int> CountByStatus(string username)
        {
            var name = DomainAccount.NormalizeUsername(username);
            return _db.Orders.Where(o => o.Username == name)
                      .GroupBy(o => o.Status)
                      .Select(g => new { g.Key, Count = g.Count() })
                      .ToList()
                      .ToDictionary(x => (OrderStatus)x.Key, x => x.Count);
        }

        public PagedResult<DomainOrder> Search(IReadOnlyCollection<OrderStatus> statuses, string keyword, int skip, int take)
        {
            IQueryable<Order> rows = _db.Orders;
            if (statuses != null)
            {
                var codes = statuses.Select(s => (byte)s).ToList();
                rows = rows.Where(o => codes.Contains(o.Status));
            }
            var k = (keyword ?? "").Trim().TrimStart('#');
            if (k.Length > 0)
            {
                long id;
                rows = long.TryParse(k, out id)
                    ? rows.Where(o => o.ID_OD == id || o.Phone.Contains(k))
                    : rows.Where(o => o.Fullname.Contains(k) || o.Username.Contains(k) || o.Address.Contains(k));
            }
            int total = rows.Count();
            var page = rows.OrderByDescending(o => o.CreaDate).ThenByDescending(o => o.ID_OD).Skip(skip).Take(take).ToList();
            var ids = page.Select(o => o.ID_OD).ToList();
            var details = _db.OrderDetails.Where(d => ids.Contains(d.ID_OD)).ToList().ToLookup(d => d.ID_OD);
            return new PagedResult<DomainOrder>(page.Select(o => ToEntity(o, details[o.ID_OD])).ToList(), total);
        }

        public IDictionary<OrderStatus, int> CountAllByStatus() =>
            _db.Orders.GroupBy(o => o.Status).Select(g => new { g.Key, N = g.Count() }).ToList()
               .ToDictionary(x => (OrderStatus)x.Key, x => x.N);

        public IDictionary<string, int> CountByUser() =>
            _db.Orders.GroupBy(o => o.Username).Select(g => new { g.Key, N = g.Count() }).ToList()
               .ToDictionary(x => x.Key, x => x.N);

        public long NextId() => (_db.Orders.Max(o => (long?)o.ID_OD) ?? 0) + 1;

        public void Add(DomainOrder order)
        {
            _db.Orders.InsertOnSubmit(new Order
            {
                ID_OD = order.Id,
                Username = order.Username,
                Fullname = order.RecipientName,
                Phone = order.Phone,
                Address = order.Address,
                Note = order.Note,
                Total = order.Total.Amount,
                CreaDate = order.CreatedAt,
                Status = (byte)order.Status,
                PaymentMethod = (byte)order.PaymentMethod,
                PaymentStatus = (byte)order.PaymentStatus
            });
            foreach (var line in order.Lines)
                _db.OrderDetails.InsertOnSubmit(new OrderDetail
                {
                    ID_OD = order.Id,
                    ID_P = line.BookId,
                    Quantity = line.Quantity.Value,
                    Price = line.UnitPrice.Amount
                });
        }

        public void Update(DomainOrder order)
        {
            var row = _db.Orders.Single(o => o.ID_OD == order.Id);
            row.Status = (byte)order.Status;
            row.PaymentStatus = (byte)order.PaymentStatus;
            row.CancelReason = order.CancelReason;
        }

        private static DomainOrder ToEntity(Order row, IEnumerable<OrderDetail> details)
        {
            var lines = details.OrderBy(d => d.ID_P)
                .Select(d => new DomainOrderLine(d.ID_P, new Quantity(d.Quantity), new Money(d.Price)));
            return new DomainOrder(row.ID_OD, row.Username, row.Fullname, row.Phone, row.Address, row.Note,
                                   new Money(row.Total), row.CreaDate, (OrderStatus)row.Status,
                                   (PaymentMethod)row.PaymentMethod, (PaymentStatus)row.PaymentStatus, lines, row.CancelReason);
        }
    }
}
