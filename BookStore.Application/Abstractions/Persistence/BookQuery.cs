using System.Collections.Generic;

namespace BookStore.Application.Abstractions.Persistence
{
    /// <summary>Cach sap xep danh sach sach.</summary>
    public enum BookSort
    {
        /// <summary>Theo lop roi ma sach (thu tu trong bo SGK).</summary>
        Default,
        Newest,
        PriceAsc,
        PriceDesc,
        Popular
    }

    /// <summary>Dieu kien loc sach dang ban (tham so cua IBookRepository.FindOnSale).</summary>
    public class BookQuery
    {
        /// <summary>null = moi danh muc.</summary>
        public IReadOnlyCollection<long> CategoryIds { get; set; }

        /// <summary>Tu khoa (khong dau cung duoc); rong = khong loc.</summary>
        public string Keyword { get; set; }

        /// <summary>Khoang gia (VND); null = khong gioi han.</summary>
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public bool InStockOnly { get; set; }

        public BookSort Sort { get; set; }
        public int Skip { get; set; }
        public int Take { get; set; }
    }

    /// <summary>Trang thai loc o trang quan tri sach.</summary>
    public enum AdminBookStatus
    {
        All,
        Visible,
        Hidden,
        LowStock     // dang ban va ton kho duoi muc canh bao
    }

    /// <summary>Dieu kien loc sach o trang quan tri (thay ca sach an).</summary>
    public class AdminBookQuery
    {
        public IReadOnlyCollection<long> CategoryIds { get; set; }
        public string Keyword { get; set; }
        public AdminBookStatus Status { get; set; }
        public int LowStockBelow { get; set; }
        public int Skip { get; set; }
        public int Take { get; set; }
    }
}
