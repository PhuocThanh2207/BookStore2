using System.Collections.Generic;

namespace BookStore.Application.Features.Catalog
{
    /// <summary>Sach hien o danh sach / the sach. Trang chi nhan DTO, khong nhan Entity.</summary>
    public class BookCardDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Image { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public long Views { get; set; }
        public long CategoryId { get; set; }
        public string CategoryName { get; set; }

        /// <summary>"th", "thcs" hoac "thpt" - dung cho lop CSS chip--th...</summary>
        public string LevelCode { get; set; }
    }

    /// <summary>Tron bo sach cua 1 lop (trang chu: "Bo sach theo lop").</summary>
    public class GradeSetDto
    {
        public long CategoryId { get; set; }
        public string Name { get; set; }          // "Lop 6"
        public string LevelName { get; set; }     // "Trung hoc co so"
        public string LevelCode { get; set; }     // th / thcs / thpt
        public int BookCount { get; set; }
        public decimal TotalPrice { get; set; }   // mua ca bo
        public List<string> Covers { get; set; } = new List<string>();   // toi da 3 anh bia
    }

    /// <summary>Muc menu 2 cap: cap hoc -> cac lop.</summary>
    public class MenuItemDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public List<MenuItemDto> Children { get; set; } = new List<MenuItemDto>();
    }
}
