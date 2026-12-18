using System;
using System.Collections.Generic;
using System.Linq;
using BookStore.Domain.Common;
using BookStore.Domain.ValueObjects;

namespace BookStore.Domain.Entities
{
    /// <summary>
    /// Gio hang: ma sach -> so luong. Luat (R5):
    ///  - them trung sach thi cong don;
    ///  - moi dong 1..999 cuon va khong vuot ton kho;
    ///  - gop gio (khi dang nhap) thi cat bot cho vua ton kho thay vi bao loi.
    /// Cung 1 Entity cho gio Session (khach vang lai) va gio CSDL (bang Carts).
    /// </summary>
    public class Cart
    {
        public const int MaxLines = 50;

        private readonly Dictionary<long, int> _lines;

        public Cart() : this(null) { }

        public Cart(IDictionary<long, int> lines)
        {
            _lines = lines == null ? new Dictionary<long, int>() : new Dictionary<long, int>(lines);
        }

        /// <summary>Ban sao chi doc (theo thu tu them vao).</summary>
        public IReadOnlyDictionary<long, int> Lines => _lines;

        public bool IsEmpty => _lines.Count == 0;
        public int TotalQuantity => _lines.Values.Sum();
        public int QuantityOf(long bookId) => _lines.TryGetValue(bookId, out var q) ? q : 0;

        /// <summary>Them sach; da co thi cong don. Nem loi neu vuot ton kho.</summary>
        public void Add(Book book, Quantity quantity)
        {
            EnsureSellable(book);
            int current = QuantityOf(book.Id);
            DomainException.When(current == 0 && _lines.Count >= MaxLines,
                "Giỏ hàng tối đa " + MaxLines + " đầu sách khác nhau.");
            var total = current == 0 ? quantity : new Quantity(current).Add(quantity);
            EnsureStock(book, total.Value, current);
            _lines[book.Id] = total.Value;
        }

        /// <summary>Dat lai so luong cua 1 dong (trang gio hang).</summary>
        public void SetQuantity(Book book, Quantity quantity)
        {
            DomainException.When(!_lines.ContainsKey(book.Id), "Sách này không có trong giỏ.");
            EnsureSellable(book);
            EnsureStock(book, quantity.Value, 0);
            _lines[book.Id] = quantity.Value;
        }

        public void Remove(long bookId) => _lines.Remove(bookId);

        public void Clear() => _lines.Clear();

        /// <summary>
        /// Gop gio khac vao (gio Session -> gio CSDL khi dang nhap).
        /// Cong don, nhung cat bot cho vua ton kho / 999; sach het hang hoac ngung ban thi bo qua.
        /// Tra ve cac sach bi cat bot hoac bo qua de bao cho khach.
        /// </summary>
        public IReadOnlyList<long> MergeFrom(Cart other, Func<long, Book> findBook)
        {
            var adjusted = new List<long>();
            foreach (var line in other._lines)
            {
                var book = findBook(line.Key);
                int wanted = QuantityOf(line.Key) + line.Value;
                if (book == null || book.IsHidden || book.Stock <= 0)
                {
                    adjusted.Add(line.Key);
                    continue;
                }
                int allowed = Math.Min(Math.Min(wanted, book.Stock), Quantity.Max);
                if (allowed < wanted) adjusted.Add(line.Key);
                if (!_lines.ContainsKey(line.Key) && _lines.Count >= MaxLines) { adjusted.Add(line.Key); continue; }
                _lines[line.Key] = allowed;
            }
            return adjusted;
        }

        /// <summary>
        /// Lam sach gio truoc khi hien / dat hang: bo sach da xoa hoac ngung ban,
        /// giam so luong neu kho con it hon. Tra ve true neu gio bi thay doi.
        /// Sach het hang (ton = 0) van giu lai de khach thay, trang dat hang se chan.
        /// </summary>
        public bool Normalize(Func<long, Book> findBook)
        {
            bool changed = false;
            foreach (var id in _lines.Keys.ToList())
            {
                var book = findBook(id);
                if (book == null || book.IsHidden) { _lines.Remove(id); changed = true; continue; }
                if (book.Stock > 0 && _lines[id] > book.Stock) { _lines[id] = book.Stock; changed = true; }
            }
            return changed;
        }

        private static void EnsureSellable(Book book)
        {
            DomainException.When(book == null || book.IsHidden, "Sách này hiện không còn bán.");
        }

        private static void EnsureStock(Book book, int wanted, int alreadyInCart)
        {
            DomainException.When(book.Stock <= 0, "“" + book.Title + "” đã hết hàng.");
            DomainException.When(wanted > book.Stock,
                "“" + book.Title + "” chỉ còn " + book.Stock + " cuốn"
                + (alreadyInCart > 0 ? " (giỏ của bạn đã có " + alreadyInCart + ")." : "."));
        }
    }
}
