using System;
using System.Collections.Generic;
using System.Linq;
using BookStore.Application.Abstractions.Persistence;
using BookStore.Application.Common;
using BookStore.Domain.Entities;
using DataAccess.Persistence.Mappers;

namespace DataAccess.Persistence.Repositories
{
    /// <summary>Hien thuc IBookRepository tren bang PageItems.</summary>
    internal class LinqBookRepository : IBookRepository
    {
        private readonly BookStoreDataContext _db;

        public LinqBookRepository(BookStoreDataContext db)
        {
            _db = db;
        }

        /// <summary>Sach dang ban: khong bi an, lop chua bi an va cap hoc cha chua bi an.</summary>
        private IQueryable<PageItem> OnSale =>
            _db.PageItems.Where(p => !p.Hide && !p.Menu.Hide
                                  && !_db.Menus.Any(parent => parent.ID_MN == p.Menu.Parent && parent.Hide));

        public Book Get(long id)
        {
            var row = _db.PageItems.SingleOrDefault(p => p.ID_P == id);
            return row == null ? null : EntityMapper.ToEntity(row);
        }

        public IReadOnlyList<Book> GetNewest(int take) =>
            OnSale.OrderByDescending(p => p.CreaDate).ThenByDescending(p => p.ID_P)
                  .Take(take).AsEnumerable().Select(EntityMapper.ToEntity).ToList();

        public IReadOnlyList<Book> GetNewestIn(IReadOnlyCollection<long> categoryIds, int take)
        {
            var ids = categoryIds.ToList();   // LINQ to SQL doi List de dich thanh IN (...)
            return OnSale.Where(p => ids.Contains(p.ID_MN))
                         .OrderByDescending(p => p.CreaDate).ThenByDescending(p => p.ID_P)
                         .Take(take).AsEnumerable().Select(EntityMapper.ToEntity).ToList();
        }

        public IReadOnlyList<Book> GetMostViewed(int take) =>
            OnSale.OrderByDescending(p => p.OrderKey).ThenBy(p => p.ID_P)
                  .Take(take).AsEnumerable().Select(EntityMapper.ToEntity).ToList();

        public IReadOnlyList<Book> GetOnSale() =>
            OnSale.OrderBy(p => p.ID_MN).ThenBy(p => p.ID_P)
                  .AsEnumerable().Select(EntityMapper.ToEntity).ToList();

        public PagedResult<Book> FindOnSale(BookQuery query)
        {
            var rows = OnSale;
            if (query.CategoryIds != null)
            {
                var catIds = query.CategoryIds.ToList();
                rows = rows.Where(p => catIds.Contains(p.ID_MN));
            }
            if (query.MinPrice.HasValue) { var min = query.MinPrice.Value; rows = rows.Where(p => p.Price >= min); }
            if (query.MaxPrice.HasValue) { var max = query.MaxPrice.Value; rows = rows.Where(p => p.Price <= max); }
            if (query.InStockOnly) { rows = rows.Where(p => p.Stock > 0); }

            if (!string.IsNullOrWhiteSpace(query.Keyword))
            {
                // Tu khoa khong dau: SQL LIKE phan biet dau nen so khop trong bo nho
                // tren ma + ten sach + ten lop + tac gia (vai tram dong), roi loc lai bang IN (...)
                var candidates = rows.Select(p => new { p.ID_P, p.Title, Grade = p.Menu.Lable, p.Author }).ToList();
                var hitIds = candidates
                    .Where(c => TextSearch.Matches(c.Title + " " + c.Grade + " " + c.Author, query.Keyword))
                    .Select(c => c.ID_P).ToList();
                rows = rows.Where(p => hitIds.Contains(p.ID_P));
            }

            int total = rows.Count();
            var page = Sorted(rows, query.Sort).Skip(query.Skip).Take(query.Take)
                                               .AsEnumerable().Select(EntityMapper.ToEntity).ToList();
            return new PagedResult<Book>(page, total);
        }

        private static IQueryable<PageItem> Sorted(IQueryable<PageItem> rows, BookSort sort)
        {
            switch (sort)
            {
                case BookSort.Newest:    return rows.OrderByDescending(p => p.CreaDate).ThenByDescending(p => p.ID_P);
                case BookSort.PriceAsc:  return rows.OrderBy(p => p.Price).ThenBy(p => p.ID_P);
                case BookSort.PriceDesc: return rows.OrderByDescending(p => p.Price).ThenBy(p => p.ID_P);
                case BookSort.Popular:   return rows.OrderByDescending(p => p.OrderKey).ThenBy(p => p.ID_P);
                default:                 return rows.OrderBy(p => p.ID_MN).ThenBy(p => p.ID_P);
            }
        }

        // ----- Quan tri -----

        public PagedResult<Book> FindForAdmin(AdminBookQuery query)
        {
            IQueryable<PageItem> rows = _db.PageItems;
            if (query.CategoryIds != null)
            {
                var catIds = query.CategoryIds.ToList();
                rows = rows.Where(p => catIds.Contains(p.ID_MN));
            }
            switch (query.Status)
            {
                case AdminBookStatus.Visible: rows = rows.Where(p => !p.Hide); break;
                case AdminBookStatus.Hidden: rows = rows.Where(p => p.Hide); break;
                case AdminBookStatus.LowStock: rows = rows.Where(p => !p.Hide && p.Stock < query.LowStockBelow); break;
            }
            if (!string.IsNullOrWhiteSpace(query.Keyword))
            {
                var hitIds = rows.Select(p => new { p.ID_P, p.Title, Grade = p.Menu.Lable, p.Author }).ToList()
                    .Where(c => TextSearch.Matches(c.ID_P + " " + c.Title + " " + c.Grade + " " + c.Author, query.Keyword))
                    .Select(c => c.ID_P).ToList();
                rows = rows.Where(p => hitIds.Contains(p.ID_P));
            }

            int total = rows.Count();
            var page = (query.Status == AdminBookStatus.LowStock
                            ? rows.OrderBy(p => p.Stock).ThenBy(p => p.ID_P)
                            : rows.OrderByDescending(p => p.ID_P))
                       .Skip(query.Skip).Take(query.Take).AsEnumerable().Select(EntityMapper.ToEntity).ToList();
            return new PagedResult<Book>(page, total);
        }

        public IDictionary<long, int> CountByCategory() =>
            _db.PageItems.GroupBy(p => p.ID_MN).Select(g => new { g.Key, N = g.Count() }).ToDictionary(x => x.Key, x => x.N);

        public int CountLowStock(int below) => OnSale.Count(p => p.Stock < below);

        public bool IsOrdered(long bookId) => _db.OrderDetails.Any(d => d.ID_P == bookId);

        public void Delete(long bookId)
        {
            _db.Carts.DeleteAllOnSubmit(_db.Carts.Where(c => c.ID_P == bookId));
            var row = _db.PageItems.SingleOrDefault(p => p.ID_P == bookId);
            if (row != null) _db.PageItems.DeleteOnSubmit(row);
        }

        public long NextId() => (_db.PageItems.Max(p => (long?)p.ID_P) ?? 0) + 1;

        public void Add(Book book)
        {
            var row = new PageItem();
            EntityMapper.CopyTo(book, row);
            _db.PageItems.InsertOnSubmit(row);
        }

        public void Update(Book book)
        {
            var row = _db.PageItems.SingleOrDefault(p => p.ID_P == book.Id)
                      ?? throw new InvalidOperationException("Không tìm thấy sách " + book.Id);
            EntityMapper.CopyTo(book, row);
        }
    }
}
