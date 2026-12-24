using System.Collections.Generic;
using System.Linq;
using BookStore.Application.Abstractions.Persistence;
using BookStore.Application.Abstractions.Services;
using BookStore.Application.Common;
using BookStore.Application.Features.Catalog;
using BookStore.Domain.Entities;
using BookStore.Domain.ValueObjects;

namespace BookStore.Application.Features.Carts
{
    public class CartLineDto
    {
        public long BookId { get; set; }
        public string Title { get; set; }
        public string Image { get; set; }
        public string CategoryName { get; set; }
        public string LevelCode { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int Stock { get; set; }
        public decimal LineTotal { get; set; }
        public bool IsAvailable { get; set; }       // con hang
        public int MaxQuantity { get; set; }        // min(ton kho, 999)
    }

    public class CartDto
    {
        public List<CartLineDto> Lines { get; set; } = new List<CartLineDto>();
        public int TotalQuantity { get; set; }
        public decimal Subtotal { get; set; }

        /// <summary>Co dong het hang -> chua dat hang duoc.</summary>
        public bool HasUnavailable { get; set; }

        /// <summary>Thong bao khi gio bi dieu chinh (sach ngung ban, kho giam...).</summary>
        public List<string> Notices { get; set; } = new List<string>();
    }

    /// <summary>Tom tat sau khi them sach (dung cho Ajax: cap nhat so tren nut gio).</summary>
    public class CartSummaryDto
    {
        public int TotalQuantity { get; set; }
        public decimal Subtotal { get; set; }
        public string Message { get; set; }
    }

    /// <summary>
    /// Use Case gio hang (R5). Khach vang lai: gio trong Session (ICartStore).
    /// Khach da dang nhap: gio trong bang Carts. Dang nhap thi gop gio Session vao CSDL.
    /// </summary>
    public class CartUseCases : UseCaseBase
    {
        private const string AdminNoCart = "Tài khoản quản trị không dùng giỏ hàng.";

        private readonly ICartStore _guestCart;
        private readonly ICurrentUser _user;
        private readonly IClock _clock;

        public CartUseCases(IUnitOfWorkFactory uowFactory, ICartStore guestCart, ICurrentUser user, IClock clock)
            : base(uowFactory)
        {
            _guestCart = guestCart;
            _user = user;
            _clock = clock;
        }

        /// <summary>Tong so cuon trong gio (so tren nut gio hang).</summary>
        public int Count()
        {
            if (_user.IsAdmin) return 0;
            if (!_user.IsAuthenticated) return _guestCart.Load().TotalQuantity;
            return Query(uow => uow.Carts.Get(_user.Username).TotalQuantity);
        }

        /// <summary>Gio day du de hien trang gio hang; tu bo sach ngung ban, giam so luong vuot kho.</summary>
        public Result<CartDto> GetCart()
        {
            if (_user.IsAdmin) return Result.Fail<CartDto>(AdminNoCart);
            return Run(uow =>
            {
                var cart = Load(uow);
                var notices = Normalize(uow, cart);
                return Result.Ok(ToDto(uow, cart, notices));
            });
        }

        public Result<CartSummaryDto> Add(long bookId, int quantity)
        {
            if (_user.IsAdmin) return Result.Fail<CartSummaryDto>(AdminNoCart);
            return Run(uow =>
            {
                var book = uow.Books.Get(bookId);
                if (book == null || !IsCategoryVisible(uow, book.CategoryId))
                    return Result.NotFound<CartSummaryDto>("Không tìm thấy sách hoặc sách đã ngừng bán.");
                var cart = Load(uow);
                cart.Add(book, new Quantity(quantity));
                Store(uow, cart);
                return Result.Ok(Summary(uow, cart, "Đã thêm " + quantity + " cuốn “" + book.Title + "” vào giỏ."));
            });
        }

        /// <summary>Them nhieu cuon duoc chon (dung khi mua tron bo co tick chon/bo tung mon).</summary>
        public Result<CartSummaryDto> AddMany(IEnumerable<long> bookIds)
        {
            if (_user.IsAdmin) return Result.Fail<CartSummaryDto>(AdminNoCart);
            var ids = (bookIds ?? Enumerable.Empty<long>()).Distinct().ToList();
            if (ids.Count == 0) return Result.Fail<CartSummaryDto>("Vui lòng chọn ít nhất 1 cuốn sách.");
            return Run(uow =>
            {
                var categories = uow.Categories.GetAll().ToDictionary(c => c.Id);
                var cart = Load(uow);
                int added = 0, skipped = 0;
                foreach (var id in ids)
                {
                    var book = uow.Books.Get(id);
                    if (book == null || book.IsHidden || !IsCategoryVisible(categories, book.CategoryId)
                        || book.Stock <= 0 || cart.QuantityOf(book.Id) > 0 || cart.Lines.Count >= Cart.MaxLines)
                    {
                        skipped++;
                        continue;
                    }
                    cart.Add(book, new Quantity(1));
                    added++;
                }
                if (added == 0) return Result.Fail<CartSummaryDto>("Các sách đã chọn đã có trong giỏ hoặc đã hết hàng.");
                Store(uow, cart);
                return Result.Ok(Summary(uow, cart, "Đã thêm " + added + " cuốn đã chọn vào giỏ"
                    + (skipped > 0 ? " (bỏ qua " + skipped + " cuốn đã có hoặc hết hàng)." : ".")));
            });
        }

        /// <summary>
        /// "Mua tron bo": them moi cuon dang ban cua 1 lop (moi cuon 1 quyen).
        /// Cuon da co trong gio hoac het hang thi bo qua.
        /// </summary>
        public Result<CartSummaryDto> AddSet(long gradeId)
        {
            if (_user.IsAdmin) return Result.Fail<CartSummaryDto>(AdminNoCart);
            return Run(uow =>
            {
                var grade = uow.Categories.Get(gradeId);
                if (grade == null || grade.IsHidden || grade.IsLevel || !IsCategoryVisible(uow, gradeId))
                    return Result.Fail<CartSummaryDto>("Không tìm thấy bộ sách này.");

                var books = uow.Books.FindOnSale(new BookQuery { CategoryIds = new[] { gradeId }, Take = int.MaxValue }).Items;
                var cart = Load(uow);
                int added = 0, skipped = 0;
                foreach (var book in books)
                {
                    if (cart.QuantityOf(book.Id) > 0 || book.Stock <= 0 || cart.Lines.Count >= Cart.MaxLines) { skipped++; continue; }
                    cart.Add(book, new Quantity(1));
                    added++;
                }
                if (added == 0)
                    return Result.Fail<CartSummaryDto>("Bộ sách " + grade.Name + " đã có đủ trong giỏ (hoặc đã hết hàng).");

                Store(uow, cart);
                return Result.Ok(Summary(uow, cart, "Đã thêm " + added + " cuốn của bộ " + grade.Name + " vào giỏ"
                    + (skipped > 0 ? " (bỏ qua " + skipped + " cuốn đã có hoặc hết hàng)." : ".")));
            });
        }

        public Result<CartDto> SetQuantity(long bookId, int quantity)
        {
            if (_user.IsAdmin) return Result.Fail<CartDto>(AdminNoCart);
            return Run(uow =>
            {
                var cart = Load(uow);
                var book = uow.Books.Get(bookId);
                if (book == null) cart.Remove(bookId);
                else cart.SetQuantity(book, new Quantity(quantity));
                Store(uow, cart);
                return Result.Ok(ToDto(uow, cart, new List<string>()));
            });
        }

        public Result<CartDto> Remove(long bookId)
        {
            if (_user.IsAdmin) return Result.Fail<CartDto>(AdminNoCart);
            return Run(uow =>
            {
                var cart = Load(uow);
                cart.Remove(bookId);
                Store(uow, cart);
                return Result.Ok(ToDto(uow, cart, new List<string>()));
            });
        }

        public Result Clear()
        {
            if (_user.IsAdmin) return Result.Fail(AdminNoCart);
            return Run(uow =>
            {
                var cart = Load(uow);
                cart.Clear();
                Store(uow, cart);
                return Result.Ok();
            });
        }

        /// <summary>
        /// Goi ngay sau khi dang nhap / dang ky: gop gio Session vao gio CSDL roi xoa gio Session.
        /// Tra ve thong bao neu co sach bi cat bot vi ton kho.
        /// </summary>
        public Result<List<string>> MergeGuestCart()
        {
            var guest = _guestCart.Load();
            if (!_user.IsAuthenticated || _user.IsAdmin || guest.IsEmpty)
            {
                _guestCart.Clear();
                return Result.Ok(new List<string>());
            }

            var result = Run(uow =>
            {
                var cart = uow.Carts.Get(_user.Username);
                var adjusted = cart.MergeFrom(guest, uow.Books.Get);
                uow.Carts.Save(_user.Username, cart, _clock.Now);

                var notices = new List<string>();
                if (adjusted.Count > 0)
                    notices.Add("Một số sách trong giỏ đã được giảm số lượng hoặc bỏ ra vì kho không đủ.");
                return Result.Ok(notices);
            });
            if (result.IsSuccess) _guestCart.Clear();
            return result;
        }

        // ---------- ho tro ----------

        private static bool IsCategoryVisible(IUnitOfWork uow, long categoryId) =>
            IsCategoryVisible(uow.Categories.GetAll().ToDictionary(c => c.Id), categoryId);

        private static bool IsCategoryVisible(IDictionary<long, Category> categories, long categoryId)
        {
            if (!categories.TryGetValue(categoryId, out var cat) || cat.IsHidden) return false;
            if (cat.ParentId != 0 && (!categories.TryGetValue(cat.ParentId, out var parent) || parent.IsHidden)) return false;
            return true;
        }

        private Cart Load(IUnitOfWork uow) =>
            _user.IsAuthenticated ? uow.Carts.Get(_user.Username) : _guestCart.Load();

        /// <summary>Gio CSDL ghi khi Run() Commit; gio Session ghi ngay.</summary>
        private void Store(IUnitOfWork uow, Cart cart)
        {
            if (_user.IsAuthenticated) uow.Carts.Save(_user.Username, cart, _clock.Now);
            else _guestCart.Save(cart);
        }

        private List<string> Normalize(IUnitOfWork uow, Cart cart)
        {
            var before = cart.Lines.ToDictionary(l => l.Key, l => l.Value);
            var notices = new List<string>();
            var categories = uow.Categories.GetAll().ToDictionary(c => c.Id);
            Book LookupVisible(long id)
            {
                var b = uow.Books.Get(id);
                return (b == null || !IsCategoryVisible(categories, b.CategoryId)) ? null : b;
            }
            if (!cart.Normalize(LookupVisible)) return notices;

            if (before.Keys.Any(id => !cart.Lines.ContainsKey(id)))
                notices.Add("Một số sách đã ngừng bán nên được bỏ khỏi giỏ.");
            foreach (var line in cart.Lines.Where(l => before[l.Key] != l.Value))
            {
                var book = uow.Books.Get(line.Key);
                notices.Add("“" + book.Title + "” chỉ còn " + line.Value + " cuốn nên số lượng đã được giảm.");
            }
            Store(uow, cart);
            return notices;
        }

        private CartSummaryDto Summary(IUnitOfWork uow, Cart cart, string message)
        {
            return new CartSummaryDto
            {
                TotalQuantity = cart.TotalQuantity,
                Subtotal = cart.Lines.Sum(l => { var b = uow.Books.Get(l.Key); return b == null ? 0 : b.Price.Amount * l.Value; }),
                Message = message
            };
        }

        private static CartDto ToDto(IUnitOfWork uow, Cart cart, List<string> notices)
        {
            var categories = uow.Categories.GetAll().ToDictionary(c => c.Id);
            var dto = new CartDto { Notices = notices };
            foreach (var line in cart.Lines)
            {
                var book = uow.Books.Get(line.Key);
                if (book == null) continue;
                var card = CatalogUseCases.ToCard(book, categories);
                dto.Lines.Add(new CartLineDto
                {
                    BookId = book.Id,
                    Title = book.Title,
                    Image = book.Image,
                    CategoryName = card.CategoryName,
                    LevelCode = card.LevelCode,
                    Price = book.Price.Amount,
                    Quantity = line.Value,
                    Stock = book.Stock,
                    LineTotal = book.Price.Amount * line.Value,
                    IsAvailable = book.Stock > 0,
                    MaxQuantity = System.Math.Min(book.Stock, Quantity.Max)
                });
            }
            dto.TotalQuantity = dto.Lines.Sum(l => l.Quantity);
            dto.Subtotal = dto.Lines.Sum(l => l.LineTotal);
            dto.HasUnavailable = dto.Lines.Any(l => !l.IsAvailable);
            return dto;
        }
    }
}
