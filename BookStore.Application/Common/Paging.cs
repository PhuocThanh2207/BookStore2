using System;
using System.Collections.Generic;

namespace BookStore.Application.Common
{
    /// <summary>Mot trang ket qua + tong so dong (de ve thanh phan trang).</summary>
    public class PagedResult<T>
    {
        public PagedResult(IReadOnlyList<T> items, int total)
        {
            Items = items ?? new List<T>();
            Total = total;
        }

        public IReadOnlyList<T> Items { get; }
        public int Total { get; }
    }

    /// <summary>So trang hien tai va kich thuoc trang, da kep trong gioi han hop le.</summary>
    public struct PageRequest
    {
        public const int MaxPageSize = 60;

        public PageRequest(int page, int pageSize)
        {
            Page = Math.Max(1, page);
            PageSize = Math.Min(MaxPageSize, Math.Max(1, pageSize));
        }

        public int Page { get; }
        public int PageSize { get; }
        public int Skip => (Page - 1) * PageSize;

        public int PageCountOf(int total) => total == 0 ? 1 : (total + PageSize - 1) / PageSize;
    }
}
