using System;
using System.Collections.Generic;
using System.Linq;
using BookStore.Application.Abstractions.Persistence;

namespace DataAccess.Persistence.Repositories
{
    using DomainAccount = BookStore.Domain.Entities.Account;

    internal class LinqWishlistRepository : IWishlistRepository
    {
        private readonly BookStoreDataContext _db;

        public LinqWishlistRepository(BookStoreDataContext db)
        {
            _db = db;
        }

        public IReadOnlyList<long> GetBookIds(string username)
        {
            string name = DomainAccount.NormalizeUsername(username);
            return _db.Wishlists.Where(w => w.Username == name)
                                .OrderByDescending(w => w.CreaDate)
                                .Select(w => w.ID_P).ToList();
        }

        public bool Contains(string username, long bookId)
        {
            string name = DomainAccount.NormalizeUsername(username);
            return _db.Wishlists.Any(w => w.Username == name && w.ID_P == bookId);
        }

        public int Count(string username)
        {
            string name = DomainAccount.NormalizeUsername(username);
            return _db.Wishlists.Count(w => w.Username == name);
        }

        public void Add(string username, long bookId, DateTime now)
        {
            string name = DomainAccount.NormalizeUsername(username);
            if (_db.Wishlists.Any(w => w.Username == name && w.ID_P == bookId)) return;
            _db.Wishlists.InsertOnSubmit(new WishlistRow { Username = name, ID_P = bookId, CreaDate = now });
        }

        public void Remove(string username, long bookId)
        {
            string name = DomainAccount.NormalizeUsername(username);
            var row = _db.Wishlists.SingleOrDefault(w => w.Username == name && w.ID_P == bookId);
            if (row != null) _db.Wishlists.DeleteOnSubmit(row);
        }
    }
}
