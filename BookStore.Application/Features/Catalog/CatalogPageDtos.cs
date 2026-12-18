using System;
using System.Collections.Generic;

namespace BookStore.Application.Features.Catalog
{
    /// <summary>Mot trang the sach + thong tin phan trang.</summary>
    public class BookPageDto
    {
        public List<BookCardDto> Items { get; set; } = new List<BookCardDto>();
        public int Total { get; set; }
        public int Page { get; set; }
        public int PageCount { get; set; }
        public string Sort { get; set; }          // ma sap xep dang dung (de giu tren link phan trang)
    }

    /// <summary>Trang danh sach theo cap hoc hoac theo lop (BookLists.aspx?id=).</summary>
    public class CategoryPageDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public bool IsLevel { get; set; }

        /// <summary>Cap hoc chua lop nay (neu Id la cap hoc thi = chinh no).</summary>
        public long LevelId { get; set; }
        public string LevelName { get; set; }
        public string LevelCode { get; set; }

        /// <summary>Cac lop cung cap hoc - hien thanh hang chip de chuyen nhanh.</summary>
        public List<MenuItemDto> Siblings { get; set; } = new List<MenuItemDto>();

        /// <summary>Chi co khi la 1 lop SGK: so cuon va gia mua ca bo.</summary>
        public int SetCount { get; set; }
        public decimal SetPrice { get; set; }

        public BookPageDto Books { get; set; }
    }

    /// <summary>Chi tiet 1 cuon sach (ViewBook.aspx?id=).</summary>
    public class BookDetailDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Summary { get; set; }

        /// <summary>HTML do quan tri vien soan bang trinh soan thao.</summary>
        public string ContentHtml { get; set; }
        public string Image { get; set; }
        public string Author { get; set; }
        public string Publisher { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public bool IsInStock { get; set; }
        public bool IsLowStock { get; set; }
        public long Views { get; set; }
        public DateTime CreatedAt { get; set; }

        public long CategoryId { get; set; }
        public string CategoryName { get; set; }
        public long LevelId { get; set; }
        public string LevelName { get; set; }
        public string LevelCode { get; set; }

        /// <summary>Sach cung lop / cung nhom.</summary>
        public List<BookCardDto> Related { get; set; } = new List<BookCardDto>();
    }

    /// <summary>Ket qua tim kiem (Search.aspx?q=).</summary>
    public class SearchResultDto
    {
        public string Keyword { get; set; }
        public BookPageDto Books { get; set; }
    }
}
