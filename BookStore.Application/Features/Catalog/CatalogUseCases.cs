using System.Collections.Generic;
using System.Linq;
using BookStore.Application.Abstractions.Persistence;
using BookStore.Application.Common;
using BookStore.Domain.Entities;

namespace BookStore.Application.Features.Catalog
{
    /// <summary>
    /// Use Case phia khach: xem sach, menu. (Ngay 1: trang chu + menu; ngay 2 them danh sach, chi tiet, tim kiem.)
    /// </summary>
    public class CatalogUseCases : UseCaseBase
    {
        public CatalogUseCases(IUnitOfWorkFactory uowFactory) : base(uowFactory) { }

        /// <summary>Menu 2 cap, bo danh muc bi an.</summary>
        public IReadOnlyList<MenuItemDto> GetMenu()
        {
            return Query(uow =>
            {
                var all = uow.Categories.GetAll().Where(c => !c.IsHidden).ToList();
                return all.Where(c => c.IsLevel)
                          .Select(level => new MenuItemDto
                          {
                              Id = level.Id,
                              Name = level.Name,
                              Children = all.Where(c => c.ParentId == level.Id)
                                            .Select(c => new MenuItemDto { Id = c.Id, Name = c.Name })
                                            .ToList()
                          })
                          .ToList();
            });
        }

        public IReadOnlyList<BookCardDto> GetNewBooks(int take)
        {
            return Query(uow => ToCards(uow, uow.Books.GetNewest(take)));
        }

        /// <summary>
        /// Sach moi trong nhom "Sach tham khao" (truyen tranh, co tich, giai bai tap)
        /// - muc "Sach moi" o trang chu.
        /// </summary>
        public IReadOnlyList<BookCardDto> GetNewReferenceBooks(int take)
        {
            return Query(uow =>
            {
                var all = uow.Categories.GetAll();
                var referenceLevelIds = all.Where(c => c.IsLevel && !c.IsHidden && !IsTextbookLevel(c)).Select(c => c.Id).ToList();
                var ids = all.Where(c => referenceLevelIds.Contains(c.ParentId) && !c.IsHidden).Select(c => c.Id).ToList();
                return ToCards(uow, uow.Books.GetNewestIn(ids, take));
            });
        }

        public IReadOnlyList<BookCardDto> GetMostViewedBooks(int take)
        {
            return Query(uow => ToCards(uow, uow.Books.GetMostViewed(take)));
        }

        /// <summary>Moi lop 1 bo: so cuon, tong tien, 3 bia dau. Lop khong co sach thi bo qua.</summary>
        public IReadOnlyList<GradeSetDto> GetGradeSets()
        {
            return Query(uow =>
            {
                var categories = uow.Categories.GetAll().ToDictionary(c => c.Id);
                var byGrade = uow.Books.GetOnSale().GroupBy(b => b.CategoryId).ToDictionary(g => g.Key, g => g.ToList());

                return categories.Values
                    .Where(c => !c.IsLevel && !c.IsHidden && byGrade.ContainsKey(c.Id)
                                && categories.TryGetValue(c.ParentId, out var lv) && !lv.IsHidden && IsTextbookLevel(lv))
                    .Select(grade =>
                    {
                        categories.TryGetValue(grade.ParentId, out var level);
                        var books = byGrade[grade.Id];
                        return new GradeSetDto
                        {
                            CategoryId = grade.Id,
                            Name = grade.Name,
                            LevelName = level?.Name,
                            LevelCode = LevelCodeOf(level),
                            BookCount = books.Count,
                            TotalPrice = books.Sum(b => b.Price.Amount),
                            Covers = books.Where(b => !string.IsNullOrEmpty(b.Image)).Take(3).Select(b => b.Image).ToList()
                        };
                    })
                    .OrderBy(s => LevelPositionOf(categories, s.CategoryId)).ThenBy(s => categories[s.CategoryId].Position)
                    .ToList();
            });
        }

        // ---------- Ngay 2: danh sach, chi tiet, tim kiem ----------

        /// <summary>
        /// Danh sach sach cua 1 cap hoc (gom moi lop ben duoi) hoac 1 lop, co sap xep va phan trang.
        /// Tra null neu danh muc khong ton tai hoac dang an.
        /// </summary>
        public CategoryPageDto GetCategoryPage(long categoryId, string sort, int page, int pageSize)
        {
            return Query(uow =>
            {
                var categories = uow.Categories.GetAll().ToDictionary(c => c.Id);
                if (!categories.TryGetValue(categoryId, out var current) || current.IsHidden) return null;

                Category level = current.IsLevel ? current
                               : categories.TryGetValue(current.ParentId, out var p) ? p : null;
                if (level == null || level.IsHidden) return null;

                var grades = categories.Values.Where(c => c.ParentId == level.Id && !c.IsHidden)
                                              .OrderBy(c => c.Position).ToList();
                var ids = current.IsLevel ? grades.Select(g => g.Id).ToList() : new List<long> { current.Id };

                var dto = new CategoryPageDto
                {
                    Id = current.Id,
                    Name = current.Name,
                    IsLevel = current.IsLevel,
                    LevelId = level.Id,
                    LevelName = level.Name,
                    LevelCode = LevelCodeOf(level),
                    Siblings = grades.Select(g => new MenuItemDto { Id = g.Id, Name = g.Name }).ToList(),
                    Books = LoadPage(uow, categories, new BookQuery { CategoryIds = ids }, sort, page, pageSize)
                };

                if (!current.IsLevel && IsTextbookLevel(level))
                {
                    var set = uow.Books.FindOnSale(new BookQuery { CategoryIds = ids, Take = int.MaxValue });
                    dto.SetCount = set.Total;
                    dto.SetPrice = set.Items.Sum(b => b.Price.Amount);
                }
                return dto;
            });
        }

        /// <summary>
        /// Chi tiet sach. countView = true thi tang luot xem 1 lan (trang tu quyet: moi phien 1 lan).
        /// Sach an / lop an coi nhu khong ton tai.
        /// </summary>
        public Result<BookDetailDto> GetBookDetail(long bookId, bool countView, int relatedCount = 5)
        {
            return Run(uow =>
            {
                var book = uow.Books.Get(bookId);
                var categories = uow.Categories.GetAll().ToDictionary(c => c.Id);
                if (book == null || book.IsHidden
                    || !categories.TryGetValue(book.CategoryId, out var grade) || grade.IsHidden)
                    return Result.NotFound<BookDetailDto>("Không tìm thấy cuốn sách này hoặc sách đã ngừng bán.");

                categories.TryGetValue(grade.ParentId, out var level);
                if (level == null || level.IsHidden)
                    return Result.NotFound<BookDetailDto>("Không tìm thấy cuốn sách này hoặc sách đã ngừng bán.");

                if (countView)
                {
                    book.AddView();
                    uow.Books.Update(book);
                }

                var related = uow.Books.FindOnSale(new BookQuery
                {
                    CategoryIds = new[] { book.CategoryId },
                    Sort = BookSort.Popular,
                    Take = relatedCount + 1
                }).Items.Where(b => b.Id != book.Id).Take(relatedCount);

                return Result.Ok(new BookDetailDto
                {
                    Id = book.Id,
                    Title = book.Title,
                    Summary = book.Summary,
                    ContentHtml = book.Content,
                    Image = book.Image,
                    Author = book.Author,
                    Publisher = book.Publisher,
                    Price = book.Price.Amount,
                    Stock = book.Stock,
                    IsInStock = book.IsInStock,
                    IsLowStock = book.IsLowStock,
                    Views = book.Views,
                    CreatedAt = book.CreatedAt,
                    CategoryId = grade.Id,
                    CategoryName = grade.Name,
                    LevelId = level?.Id ?? 0,
                    LevelName = level?.Name,
                    LevelCode = LevelCodeOf(level),
                    Related = related.Select(b => ToCard(b, categories)).ToList()
                });
            });
        }

        /// <summary>
        /// Tim sach (R4): theo ten sach / ten lop / tac gia (khong phan biet dau), loc them lop (gradeId, hoac cap hoc
        /// = moi lop ben duoi) va khoang gia. Khong co tu khoa lan bo loc nao -> 0 ket qua.
        /// </summary>
        public SearchResultDto Search(string keyword, long gradeId, decimal? minPrice, decimal? maxPrice, string sort, int page, int pageSize, bool inStockOnly = false)
        {
            var k = TextSearch.Clean(keyword);
            if (minPrice < 0) minPrice = null;
            if (maxPrice < 0) maxPrice = null;
            if (minPrice.HasValue && maxPrice.HasValue && minPrice > maxPrice) { var t = minPrice; minPrice = maxPrice; maxPrice = t; }
            bool hasFilter = gradeId > 0 || minPrice.HasValue || maxPrice.HasValue || inStockOnly;

            if (TextSearch.Normalize(k).Length == 0 && !hasFilter)
                return new SearchResultDto { Keyword = k, Books = new BookPageDto { Page = 1, PageCount = 1, Sort = SortCodeOf(ParseSort(sort)) } };

            return Query(uow =>
            {
                var categories = uow.Categories.GetAll().ToDictionary(c => c.Id);
                IReadOnlyCollection<long> ids = null;
                if (gradeId > 0 && categories.TryGetValue(gradeId, out var cat))
                    ids = cat.IsLevel ? categories.Values.Where(c => c.ParentId == cat.Id && !c.IsHidden).Select(c => c.Id).ToList()
                                      : (IReadOnlyCollection<long>)new List<long> { cat.Id };
                return new SearchResultDto
                {
                    Keyword = k,
                    Books = LoadPage(uow, categories, new BookQuery { Keyword = k, CategoryIds = ids, MinPrice = minPrice, MaxPrice = maxPrice, InStockOnly = inStockOnly },
                                     sort, page, pageSize)
                };
            });
        }

        /// <summary>Moi sach dang ban (API GET books).</summary>
        public BookPageDto ListAll(string sort, int page, int pageSize)
        {
            return Query(uow => LoadPage(uow, uow.Categories.GetAll().ToDictionary(c => c.Id), new BookQuery(), sort, page, pageSize));
        }

        /// <summary>Ma sap xep tren URL: moi, gia-tang, gia-giam, xem-nhieu; con lai = mac dinh.</summary>
        public static BookSort ParseSort(string code)
        {
            switch ((code ?? "").Trim().ToLowerInvariant())
            {
                case "moi": return BookSort.Newest;
                case "gia-tang": return BookSort.PriceAsc;
                case "gia-giam": return BookSort.PriceDesc;
                case "xem-nhieu": return BookSort.Popular;
                default: return BookSort.Default;
            }
        }

        public static string SortCodeOf(BookSort sort)
        {
            switch (sort)
            {
                case BookSort.Newest: return "moi";
                case BookSort.PriceAsc: return "gia-tang";
                case BookSort.PriceDesc: return "gia-giam";
                case BookSort.Popular: return "xem-nhieu";
                default: return "";
            }
        }

        // ---------- ho tro ----------

        /// <summary>Lay 1 trang; trang vuot qua trang cuoi thi tra ve trang cuoi.</summary>
        private static BookPageDto LoadPage(IUnitOfWork uow, IDictionary<long, Category> categories,
                                            BookQuery query, string sort, int page, int pageSize)
        {
            var sortValue = ParseSort(sort);
            var req = new PageRequest(page, pageSize);
            query.Sort = sortValue;
            query.Skip = req.Skip;
            query.Take = req.PageSize;
            var result = uow.Books.FindOnSale(query);

            int pageCount = req.PageCountOf(result.Total);
            if (req.Page > pageCount)
            {
                req = new PageRequest(pageCount, pageSize);
                query.Skip = req.Skip;
                result = uow.Books.FindOnSale(query);
            }

            return new BookPageDto
            {
                Items = result.Items.Select(b => ToCard(b, categories)).ToList(),
                Total = result.Total,
                Page = req.Page,
                PageCount = pageCount,
                Sort = SortCodeOf(sortValue)
            };
        }

        private static int LevelPositionOf(IDictionary<long, Category> categories, long gradeId)
        {
            var grade = categories[gradeId];
            return categories.TryGetValue(grade.ParentId, out var lv) ? lv.Position : 0;
        }

        private static List<BookCardDto> ToCards(IUnitOfWork uow, IEnumerable<Book> books)
        {
            var categories = uow.Categories.GetAll().ToDictionary(c => c.Id);
            return books.Select(b => ToCard(b, categories)).ToList();
        }

        internal static BookCardDto ToCard(Book b, IDictionary<long, Category> categories)
        {
            categories.TryGetValue(b.CategoryId, out var grade);
            Category level = null;
            if (grade != null) categories.TryGetValue(grade.ParentId, out level);

            return new BookCardDto
            {
                Id = b.Id,
                Title = b.Title,
                Image = b.Image,
                Price = b.Price.Amount,
                Stock = b.Stock,
                Views = b.Views,
                CategoryId = b.CategoryId,
                CategoryName = grade?.Name,
                LevelCode = LevelCodeOf(level)
            };
        }

        /// <summary>Cap hoc -> ma mau CSS. Uu tien theo ten cap hoc (khong bi lech khi doi thu tu Pos).</summary>
        public static string LevelCodeOf(Category level)
        {
            if (level == null) return "";
            var n = TextSearch.Normalize(level.Name);
            if (n.Contains("tham khao") || n.Contains("truyen")) return ReferenceCode;
            if (n.Contains("tieu hoc")) return "th";
            if (n.Contains("thcs") || n.Contains("co so")) return "thcs";
            if (n.Contains("thpt") || n.Contains("pho thong")) return "thpt";
            switch (level.Position)
            {
                case 1: return "th";
                case 2: return "thcs";
                case 3: return "thpt";
                default: return ReferenceCode;
            }
        }

        /// <summary>Ma cua cap "Sach tham khao" (truyen tranh, co tich, giai bai tap).</summary>
        public const string ReferenceCode = "tk";

        private static bool IsTextbookLevel(Category level) =>
            level != null && LevelCodeOf(level) != ReferenceCode;
    }
}
