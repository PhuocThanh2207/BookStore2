using System;
using System.Collections.Generic;
using System.Linq;
using BookStore.Application.Abstractions.Persistence;
using BookStore.Application.Abstractions.Services;
using BookStore.Application.Common;
using BookStore.Application.Features.Catalog;
using BookStore.Domain.Entities;
using BookStore.Domain.ValueObjects;

namespace BookStore.Application.Features.Admin
{
    public class AdminBookRowDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Image { get; set; }
        public string CategoryName { get; set; }
        public string LevelCode { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public bool IsLowStock { get; set; }
        public bool IsHidden { get; set; }
        public long Views { get; set; }
    }

    public class AdminBookListDto
    {
        public List<AdminBookRowDto> Items { get; set; } = new List<AdminBookRowDto>();
        public int Total { get; set; }
        public int Page { get; set; }
        public int PageCount { get; set; }
        public int LowStockCount { get; set; }
    }

    public class AdminBookFilter
    {
        public long CategoryId { get; set; }          // 0 = tat ca; cap hoc = moi lop ben duoi
        public string Keyword { get; set; }
        public AdminBookStatus Status { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }

    public class BookEditDto
    {
        public long Id { get; set; }
        public long CategoryId { get; set; }
        public string Title { get; set; }
        public string Summary { get; set; }
        public string ContentHtml { get; set; }
        public string Image { get; set; }
        public string Author { get; set; }
        public string Publisher { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public bool IsHidden { get; set; }
        public long Views { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }
    }

    public class BookSaveRequest
    {
        public long Id { get; set; }                  // 0 = them moi
        public long CategoryId { get; set; }
        public string Title { get; set; }
        public string Summary { get; set; }

        /// <summary>HTML da duoc tang web loc (chi giu the an toan).</summary>
        public string ContentHtml { get; set; }
        public string Author { get; set; }
        public string Publisher { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }

        /// <summary>
        /// Ton kho luc mo form. Khi luu chi cong / tru phan chenh lech (Stock - OriginalStock) vao kho hien tai,
        /// nen don dat trong luc dang sua khong bi ghi de. Bo trong = dat thang bang Stock.
        /// </summary>
        public int? OriginalStock { get; set; }
        public bool IsHidden { get; set; }

        /// <summary>Anh bia moi (null = giu anh cu).</summary>
        public ImageUpload NewImage { get; set; }
    }

    /// <summary>
    /// Quan tri sach (R15): loc, an / hien, xoa, them / sua kem anh bia; canh bao ton kho thap (&lt; 10).
    /// Sach da co trong don hang thi khong xoa duoc (giu lich su don) - chi an.
    /// </summary>
    public class BookAdminUseCases : UseCaseBase
    {
        private const string NotAdmin = "Chỉ quản trị viên mới được làm việc này.";
        private readonly ICurrentUser _user;
        private readonly IImageStorage _images;
        private readonly IClock _clock;

        public BookAdminUseCases(IUnitOfWorkFactory uowFactory, ICurrentUser user, IImageStorage images, IClock clock) : base(uowFactory)
        {
            _user = user; _images = images; _clock = clock;
        }

        public AdminBookListDto List(AdminBookFilter f)
        {
            if (!_user.HasMenu(AdminMenuCodes.Books)) return new AdminBookListDto();
            return Query(uow =>
            {
                var categories = uow.Categories.GetAll().ToDictionary(c => c.Id);
                IReadOnlyCollection<long> ids = null;
                if (f.CategoryId > 0 && categories.TryGetValue(f.CategoryId, out var cat))
                    ids = cat.IsLevel ? categories.Values.Where(c => c.ParentId == cat.Id).Select(c => c.Id).ToList()
                                      : new List<long> { cat.Id };

                var req = new PageRequest(f.Page, f.PageSize);
                var q = new AdminBookQuery
                {
                    CategoryIds = ids, Keyword = TextSearch.Clean(f.Keyword), Status = f.Status,
                    LowStockBelow = Book.LowStockLevel, Skip = req.Skip, Take = req.PageSize
                };
                var result = uow.Books.FindForAdmin(q);
                int pageCount = req.PageCountOf(result.Total);
                if (req.Page > pageCount)
                {
                    req = new PageRequest(pageCount, f.PageSize);
                    q.Skip = req.Skip;
                    result = uow.Books.FindForAdmin(q);
                }

                return new AdminBookListDto
                {
                    Items = result.Items.Select(b =>
                    {
                        var card = CatalogUseCases.ToCard(b, categories);
                        return new AdminBookRowDto
                        {
                            Id = b.Id, Title = b.Title, Image = b.Image, CategoryName = card.CategoryName, LevelCode = card.LevelCode,
                            Price = b.Price.Amount, Stock = b.Stock, IsLowStock = b.IsLowStock, IsHidden = b.IsHidden, Views = b.Views
                        };
                    }).ToList(),
                    Total = result.Total,
                    Page = req.Page,
                    PageCount = pageCount,
                    LowStockCount = uow.Books.CountLowStock(Book.LowStockLevel)
                };
            });
        }

        /// <summary>
        /// Danh muc cho o chon lop cua trang sach (0 = cac cap hoc). Chi can quyen "Sach", khong can quyen "Danh muc".
        /// </summary>
        public List<CategoryRowDto> Categories(long parentId)
        {
            if (!_user.HasMenu(AdminMenuCodes.Books)) return new List<CategoryRowDto>();
            return Query(uow => uow.Categories.GetAll().Where(c => c.ParentId == parentId)
                .OrderBy(c => c.Position).ThenBy(c => c.Id)
                .Select(c => new CategoryRowDto { Id = c.Id, ParentId = c.ParentId, Name = c.Name, Position = c.Position, IsHidden = c.IsHidden })
                .ToList());
        }

        public BookEditDto Get(long id)
        {
            if (!_user.HasMenu(AdminMenuCodes.Books)) return null;
            return Query(uow =>
            {
                var b = uow.Books.Get(id);
                return b == null ? null : new BookEditDto
                {
                    Id = b.Id, CategoryId = b.CategoryId, Title = b.Title, Summary = b.Summary, ContentHtml = b.Content,
                    Image = b.Image, Author = b.Author, Publisher = b.Publisher, Price = b.Price.Amount, Stock = b.Stock,
                    IsHidden = b.IsHidden, Views = b.Views, CreatedAt = b.CreatedAt, ModifiedAt = b.ModifiedAt
                };
            });
        }

        /// <summary>Them / sua sach. Anh moi duoc luu truoc; luu CSDL loi thi xoa anh vua luu.</summary>
        public Result<long> Save(BookSaveRequest r)
        {
            if (!_user.HasMenu(AdminMenuCodes.Books)) return Result.Fail<long>(NotAdmin);
            if (r.Price < 0 || r.Price > 100000000) return Result.Fail<long>("Giá bán từ 0 đến 100.000.000đ.");
            if (r.Price != Math.Floor(r.Price)) return Result.Fail<long>("Giá bán là số nguyên (đồng).");
            if (r.Stock < 0 || r.Stock > 1000000) return Result.Fail<long>("Tồn kho từ 0 đến 1.000.000.");

            string newImage = null;
            if (r.NewImage != null)
            {
                var saved = _images.Save(r.NewImage);
                if (!saved.IsSuccess) return Result.Fail<long>(saved.Error);
                newImage = saved.Value;
            }

            Result<long> result;
            try
            {
                result = RunWithRetry(uow =>
                {
                    var grade = uow.Categories.Get(r.CategoryId);
                    if (grade == null || grade.IsLevel) return Result.Fail<long>("Hãy chọn lớp / nhóm sách (không chọn cấp học).");

                    Book b;
                    var summary = string.IsNullOrWhiteSpace(r.Summary) ? null : r.Summary.Trim();
                    var author = string.IsNullOrWhiteSpace(r.Author) ? null : r.Author.Trim();
                    var publisher = string.IsNullOrWhiteSpace(r.Publisher) ? null : r.Publisher.Trim();
                    if (r.Id == 0)
                    {
                        b = new Book(uow.Books.NextId(), r.CategoryId, r.Title, summary, r.ContentHtml, newImage,
                                     author, publisher, new Money(r.Price), r.Stock, 0, _clock.Now, null, r.IsHidden);
                        uow.Books.Add(b);
                        AuditLogUseCases.Record(uow, _user.Username, "Thêm sách", "Sách #" + b.Id, b.Title + " (Giá " + r.Price.ToString("N0") + "đ, kho " + r.Stock + ")", _clock.Now);
                    }
                    else
                    {
                        b = uow.Books.Get(r.Id);
                        if (b == null) return Result.Fail<long>("Không tìm thấy sách.");
                        b.UpdateDetails(r.CategoryId, r.Title, summary, r.ContentHtml, author, publisher);
                        b.ChangePrice(new Money(r.Price));
                        int stock = r.OriginalStock.HasValue ? b.Stock + (r.Stock - r.OriginalStock.Value) : r.Stock;
                        if (stock < 0)
                            return Result.Fail<long>("Vừa có khách mua nên kho chỉ còn " + b.Stock + " cuốn. Bạn mở lại trang để xem số mới nhé.");
                        b.SetStock(stock);
                        if (newImage != null) b.ChangeImage(newImage);
                        if (r.IsHidden) b.Hide(); else b.Show();
                        b.Touch(_clock.Now);
                        uow.Books.Update(b);
                        AuditLogUseCases.Record(uow, _user.Username, "Cập nhật sách", "Sách #" + b.Id, b.Title + " (Giá " + r.Price.ToString("N0") + "đ, kho " + r.Stock + ")", _clock.Now);
                    }
                    return Result.Ok(b.Id);
                });
            }
            catch
            {
                if (newImage != null) _images.Delete(newImage);
                throw;
            }
            if (!result.IsSuccess && newImage != null) _images.Delete(newImage);
            return result;
        }

        public Result<int> SetHidden(IEnumerable<long> ids, bool hidden)
        {
            if (!_user.HasMenu(AdminMenuCodes.Books)) return Result.Fail<int>(NotAdmin);
            return Run(uow =>
            {
                int n = 0;
                foreach (var id in ids.Distinct())
                {
                    var b = uow.Books.Get(id);
                    if (b == null || b.IsHidden == hidden) continue;
                    if (hidden) b.Hide(); else b.Show();
                    b.Touch(_clock.Now);
                    uow.Books.Update(b);
                    n++;
                }
                return Result.Ok(n);
            });
        }

        /// <summary>Xoa sach chua tung ban; sach da co trong don thi bo qua (goi y an).</summary>
        public Result<BulkResult> Delete(IEnumerable<long> ids)
        {
            if (!_user.HasMenu(AdminMenuCodes.Books)) return Result.Fail<BulkResult>(NotAdmin);
            return Run(uow =>
            {
                var report = new BulkResult();
                foreach (var id in ids.Distinct())
                {
                    var b = uow.Books.Get(id);
                    if (b == null) continue;
                    if (uow.Books.IsOrdered(id)) { report.Skipped.Add("“" + b.Title + "” đã có trong đơn hàng (hãy ẩn thay vì xóa)"); continue; }
                    uow.Books.Delete(id);
                    AuditLogUseCases.Record(uow, _user.Username, "Xóa sách", "Sách #" + id, b.Title, _clock.Now);
                    report.Done++;
                }
                return Result.Ok(report);
            });
        }
    }
}
