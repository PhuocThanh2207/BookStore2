using System;
using BookStore.Domain.Common;
using BookStore.Domain.ValueObjects;

namespace BookStore.Domain.Entities
{
    /// <summary>
    /// Cuon sach (bang PageItems). Moi thay doi phai qua phuong thuc de giu dung luat:
    /// gia khong am, ton kho khong am, khong ban qua so dang co.
    /// </summary>
    public class Book
    {
        public const int LowStockLevel = 10;

        public long Id { get; private set; }
        public long CategoryId { get; private set; }
        public string Title { get; private set; }
        public string Summary { get; private set; }
        public string Content { get; private set; }
        public string Image { get; private set; }
        public string Author { get; private set; }
        public string Publisher { get; private set; }
        public Money Price { get; private set; }
        public int Stock { get; private set; }
        public long Views { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? ModifiedAt { get; private set; }
        public bool IsHidden { get; private set; }

        public bool IsLowStock => Stock < LowStockLevel;
        public bool IsInStock => Stock > 0;

        /// <summary>Dung khi doc tu CSDL (repository) hoac tao moi (BooksAdmin).</summary>
        public Book(long id, long categoryId, string title, string summary, string content, string image,
                    string author, string publisher, Money price, int stock, long views,
                    DateTime createdAt, DateTime? modifiedAt, bool isHidden)
        {
            DomainException.When(id <= 0, "Mã sách không hợp lệ.");
            Id = id;
            UpdateDetails(categoryId, title, summary, content, author, publisher);
            Image = image;
            Price = price;
            SetStock(stock);
            Views = Math.Max(0, views);
            CreatedAt = createdAt;
            ModifiedAt = modifiedAt;
            IsHidden = isHidden;
        }

        public void UpdateDetails(long categoryId, string title, string summary, string content, string author, string publisher)
        {
            title = (title ?? "").Trim();
            DomainException.When(categoryId <= 0, "Chưa chọn lớp cho sách.");
            DomainException.When(title.Length == 0, "Tên sách không được trống.");
            DomainException.When(title.Length > 200, "Tên sách tối đa 200 ký tự.");
            DomainException.When(summary != null && summary.Length > 500, "Trích yếu tối đa 500 ký tự.");
            CategoryId = categoryId;
            Title = title;
            Summary = summary;
            Content = content;
            Author = author;
            Publisher = publisher;
        }

        public void ChangePrice(Money price) => Price = price;

        public void ChangeImage(string image) => Image = image;

        public void SetStock(int stock)
        {
            DomainException.When(stock < 0, "Tồn kho không được âm.");
            Stock = stock;
        }

        /// <summary>Tru kho khi dat hang.</summary>
        public void TakeStock(Quantity quantity)
        {
            DomainException.When(IsHidden, "Sách “" + Title + "” đã ngừng bán.");
            DomainException.When(quantity.Value > Stock,
                "Sách “" + Title + "” chỉ còn " + Stock + " cuốn.");
            Stock -= quantity.Value;
        }

        /// <summary>Hoan kho khi huy don / thanh toan that bai.</summary>
        public void ReturnStock(Quantity quantity) => Stock += quantity.Value;

        public void AddView() => Views++;

        public void Touch(DateTime now) => ModifiedAt = now;

        public void Hide() => IsHidden = true;
        public void Show() => IsHidden = false;
    }
}
