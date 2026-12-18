using System;
using System.Collections.Generic;
using System.Linq;
using BookStore.Application.Abstractions.Persistence;
using BookStore.Application.Abstractions.Services;
using BookStore.Application.Common;
using BookStore.Application.Features.Catalog;
using BookStore.Domain.Entities;

namespace BookStore.Application.Features.Admin
{
    public class DashboardKpis
    {
        public decimal RevenueToday { get; set; }
        public decimal RevenueThisMonth { get; set; }
        public decimal RevenueInRange { get; set; }
        public int DeliveredInRange { get; set; }
        public int OrdersInRange { get; set; }
        public int PendingOrders { get; set; }
        public int NewCustomersInRange { get; set; }
        public decimal AverageOrderValue { get; set; }
    }

    public class ChartPoint
    {
        public string Label { get; set; }        // "13/12" hoac "12/2026"
        public decimal Revenue { get; set; }
        public int Orders { get; set; }
    }

    public class TopBookDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Image { get; set; }
        public string CategoryName { get; set; }
        public int Quantity { get; set; }
        public decimal Revenue { get; set; }
    }

    public class LevelRevenueDto
    {
        public string Name { get; set; }
        public string Code { get; set; }          // th / thcs / thpt / tk - de to mau
        public decimal Revenue { get; set; }
        public int Quantity { get; set; }
    }

    public class DashboardDto
    {
        public DateTime From { get; set; }
        public DateTime To { get; set; }          // ngay cuoi (tinh ca ngay nay)
        public DashboardKpis Kpis { get; set; }
        public List<ChartPoint> Daily { get; set; }
        public List<ChartPoint> Monthly { get; set; }     // 12 thang gan nhat (khong phu thuoc khoang loc)
        public List<TopBookDto> TopBooks { get; set; }
        public List<LevelRevenueDto> ByLevel { get; set; }
    }

    /// <summary>
    /// Thong ke cho trang quan tri (R19). Doanh thu CHI tinh don "Giao thanh cong", theo ngay dat don.
    /// Khoang loc toi da 366 ngay; ngay khong co don van co diem 0 tren bieu do.
    /// </summary>
    public class ReportUseCases : UseCaseBase
    {
        public const int MaxDays = 366;
        private readonly ICurrentUser _user;
        private readonly IClock _clock;

        public ReportUseCases(IUnitOfWorkFactory uowFactory, ICurrentUser user, IClock clock) : base(uowFactory)
        {
            _user = user; _clock = clock;
        }

        /// <summary>from / to tinh theo ngay (bo gio). Mac dinh: 30 ngay gan nhat.</summary>
        public Result<DashboardDto> Dashboard(DateTime? from, DateTime? to)
        {
            if (!_user.HasMenu(BookStore.Domain.Entities.AdminMenuCodes.Dashboard)) return Result.Fail<DashboardDto>("Chỉ quản trị viên mới xem được thống kê.");
            var today = _clock.Now.Date;
            var end = (to ?? today).Date;
            var start = (from ?? end.AddDays(-29)).Date;
            if (start > end) return Result.Fail<DashboardDto>("Ngày bắt đầu phải trước ngày kết thúc.");
            if ((end - start).TotalDays + 1 > MaxDays) return Result.Fail<DashboardDto>("Khoảng thống kê tối đa " + MaxDays + " ngày.");
            var endExclusive = end.AddDays(1);

            return Query(uow =>
            {
                var r = uow.Reports;
                var daily = r.RevenueByDay(start, endExclusive).ToDictionary(p => p.Period.Date);
                var monthStart = new DateTime(today.Year, today.Month, 1);
                var months = r.RevenueByMonth(monthStart.AddMonths(-11), monthStart.AddMonths(1)).ToDictionary(p => p.Period);
                var todayRow = r.RevenueByDay(today, today.AddDays(1)).FirstOrDefault();

                decimal inRange = daily.Values.Sum(p => p.Revenue);
                int delivered = daily.Values.Sum(p => p.Orders);
                var categories = uow.Categories.GetAll().ToDictionary(c => c.Id);

                return Result.Ok(new DashboardDto
                {
                    From = start,
                    To = end,
                    Kpis = new DashboardKpis
                    {
                        RevenueToday = todayRow == null ? 0 : todayRow.Revenue,
                        RevenueThisMonth = months.TryGetValue(monthStart, out var m) ? m.Revenue : 0,
                        RevenueInRange = inRange,
                        DeliveredInRange = delivered,
                        OrdersInRange = r.CountOrders(start, endExclusive),
                        PendingOrders = r.CountPending(),
                        NewCustomersInRange = r.CountNewCustomers(start, endExclusive),
                        AverageOrderValue = delivered == 0 ? 0 : Math.Round(inRange / delivered)
                    },
                    Daily = Enumerable.Range(0, (int)(end - start).TotalDays + 1).Select(i =>
                    {
                        var d = start.AddDays(i);
                        return daily.TryGetValue(d, out var p)
                            ? new ChartPoint { Label = d.ToString("dd/MM"), Revenue = p.Revenue, Orders = p.Orders }
                            : new ChartPoint { Label = d.ToString("dd/MM") };
                    }).ToList(),
                    Monthly = Enumerable.Range(0, 12).Select(i =>
                    {
                        var mo = monthStart.AddMonths(i - 11);
                        return months.TryGetValue(mo, out var p)
                            ? new ChartPoint { Label = mo.ToString("MM/yyyy"), Revenue = p.Revenue, Orders = p.Orders }
                            : new ChartPoint { Label = mo.ToString("MM/yyyy") };
                    }).ToList(),
                    TopBooks = r.TopBooks(start, endExclusive, 10).Select(t =>
                    {
                        var b = uow.Books.Get(t.BookId);
                        var card = b == null ? null : CatalogUseCases.ToCard(b, categories);
                        return new TopBookDto
                        {
                            Id = t.BookId, Title = b == null ? "Sách #" + t.BookId : b.Title, Image = b == null ? null : b.Image,
                            CategoryName = card == null ? "" : card.CategoryName, Quantity = t.Quantity, Revenue = t.Revenue
                        };
                    }).ToList(),
                    ByLevel = ByLevel(r.RevenueByCategory(start, endExclusive), categories)
                });
            });
        }

        /// <summary>Gom doanh thu tung lop len cap hoc (Tieu hoc / THCS / THPT / Sach tham khao).</summary>
        private static List<LevelRevenueDto> ByLevel(IEnumerable<CategoryRevenueRow> rows, IDictionary<long, Category> categories)
        {
            var levels = categories.Values.Where(c => c.IsLevel).OrderBy(c => c.Position).ToList();
            return levels.Select(level =>
            {
                var ids = new HashSet<long>(categories.Values.Where(c => c.ParentId == level.Id).Select(c => c.Id));
                var mine = rows.Where(x => ids.Contains(x.CategoryId)).ToList();
                return new LevelRevenueDto
                {
                    Name = level.Name,
                    Code = level.Position == 1 ? "th" : level.Position == 2 ? "thcs" : level.Position == 3 ? "thpt" : "tk",
                    Revenue = mine.Sum(x => x.Revenue),
                    Quantity = mine.Sum(x => x.Quantity)
                };
            }).ToList();
        }
    }
}
