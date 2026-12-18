using System;
using System.Collections.Generic;

namespace BookStore.Application.Abstractions.Persistence
{
    /// <summary>Doanh thu 1 ngay / 1 thang (chi don "Giao thanh cong").</summary>
    public class RevenuePoint
    {
        public DateTime Period { get; set; }      // ngay (00:00) hoac ngay 1 cua thang
        public decimal Revenue { get; set; }
        public int Orders { get; set; }
    }

    public class BookSalesRow
    {
        public long BookId { get; set; }
        public int Quantity { get; set; }
        public decimal Revenue { get; set; }
    }

    public class CategoryRevenueRow
    {
        public long CategoryId { get; set; }
        public decimal Revenue { get; set; }
        public int Quantity { get; set; }
    }

    /// <summary>
    /// PORT: truy van thong ke cho Dashboard (R19). Moi khoang thoi gian la [from, toExclusive),
    /// tinh theo ngay dat don. Doanh thu CHI tinh don "Giao thanh cong" (Status = 4).
    /// </summary>
    public interface IReportRepository
    {
        IReadOnlyList<RevenuePoint> RevenueByDay(DateTime from, DateTime toExclusive);
        IReadOnlyList<RevenuePoint> RevenueByMonth(DateTime from, DateTime toExclusive);

        /// <summary>So don moi dat (moi trang thai) trong khoang.</summary>
        int CountOrders(DateTime from, DateTime toExclusive);

        /// <summary>So don dang "Cho xac nhan" (hien tai, khong theo khoang).</summary>
        int CountPending();

        /// <summary>So tai khoan khach hang moi tao trong khoang.</summary>
        int CountNewCustomers(DateTime from, DateTime toExclusive);

        IReadOnlyList<BookSalesRow> TopBooks(DateTime from, DateTime toExclusive, int take);
        IReadOnlyList<CategoryRevenueRow> RevenueByCategory(DateTime from, DateTime toExclusive);
    }
}
