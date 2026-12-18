using System;
using System.Collections.Generic;
using System.Linq;
using BookStore.Application.Abstractions.Persistence;

namespace DataAccess.Persistence.Repositories
{
    /// <summary>Truy van thong ke: gom nhom ngay trong SQL Server (LINQ to SQL dich .Date / .Year / .Month).</summary>
    internal class LinqReportRepository : IReportRepository
    {
        private const byte Delivered = 4, Pending = 0;
        private readonly BookStoreDataContext _db;

        public LinqReportRepository(BookStoreDataContext db)
        {
            _db = db;
        }

        private IQueryable<Order> DeliveredIn(DateTime start, DateTime end) =>
            _db.Orders.Where(o => o.Status == Delivered && o.CreaDate >= start && o.CreaDate < end);

        public IReadOnlyList<RevenuePoint> RevenueByDay(DateTime start, DateTime end) =>
            DeliveredIn(start, end)
                .GroupBy(o => o.CreaDate.Date)
                .Select(g => new { Day = g.Key, Revenue = g.Sum(o => o.Total), Orders = g.Count() })
                .ToList()
                .Select(x => new RevenuePoint { Period = x.Day, Revenue = x.Revenue, Orders = x.Orders })
                .OrderBy(x => x.Period).ToList();

        public IReadOnlyList<RevenuePoint> RevenueByMonth(DateTime start, DateTime end) =>
            DeliveredIn(start, end)
                .GroupBy(o => new { o.CreaDate.Year, o.CreaDate.Month })
                .Select(g => new { g.Key.Year, g.Key.Month, Revenue = g.Sum(o => o.Total), Orders = g.Count() })
                .ToList()
                .Select(x => new RevenuePoint { Period = new DateTime(x.Year, x.Month, 1), Revenue = x.Revenue, Orders = x.Orders })
                .OrderBy(x => x.Period).ToList();

        public int CountOrders(DateTime start, DateTime end) =>
            _db.Orders.Count(o => o.CreaDate >= start && o.CreaDate < end);

        public int CountPending() => _db.Orders.Count(o => o.Status == Pending);

        public int CountNewCustomers(DateTime start, DateTime end) =>
            _db.Accounts.Count(a => a.Permission == 0 && a.CreaDate >= start && a.CreaDate < end);

        public IReadOnlyList<BookSalesRow> TopBooks(DateTime start, DateTime end, int take) =>
            (from d in _db.OrderDetails
             join o in DeliveredIn(start, end) on d.ID_OD equals o.ID_OD
             group d by d.ID_P into g
             select new { BookId = g.Key, Quantity = g.Sum(x => x.Quantity), Revenue = g.Sum(x => x.Quantity * x.Price) })
            .OrderByDescending(x => x.Quantity).ThenByDescending(x => x.Revenue).Take(take).ToList()
            .Select(x => new BookSalesRow { BookId = x.BookId, Quantity = x.Quantity, Revenue = x.Revenue }).ToList();

        public IReadOnlyList<CategoryRevenueRow> RevenueByCategory(DateTime start, DateTime end) =>
            (from d in _db.OrderDetails
             join o in DeliveredIn(start, end) on d.ID_OD equals o.ID_OD
             join p in _db.PageItems on d.ID_P equals p.ID_P
             group d by p.ID_MN into g
             select new { CategoryId = g.Key, Revenue = g.Sum(x => x.Quantity * x.Price), Quantity = g.Sum(x => x.Quantity) })
            .ToList()
            .Select(x => new CategoryRevenueRow { CategoryId = x.CategoryId, Revenue = x.Revenue, Quantity = x.Quantity }).ToList();
    }
}
