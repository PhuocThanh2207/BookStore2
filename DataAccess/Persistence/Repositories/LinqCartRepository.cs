using System;
using System.Linq;
using BookStore.Application.Abstractions.Persistence;

namespace DataAccess.Persistence.Repositories
{
    using DomainCart = BookStore.Domain.Entities.Cart;
    using DomainAccount = BookStore.Domain.Entities.Account;

    /// <summary>Hien thuc ICartRepository tren bang Carts (khoa chinh Username + ID_P).</summary>
    internal class LinqCartRepository : ICartRepository
    {
        private readonly BookStoreDataContext _db;

        public LinqCartRepository(BookStoreDataContext db)
        {
            _db = db;
        }

        public DomainCart Get(string username)
        {
            var name = DomainAccount.NormalizeUsername(username);
            var lines = _db.Carts.Where(c => c.Username == name)
                                 .OrderBy(c => c.CreaDate).ThenBy(c => c.ID_P)
                                 .ToDictionary(c => c.ID_P, c => c.Quantity);
            return new DomainCart(lines);
        }

        public void Save(string username, DomainCart cart, DateTime now)
        {
            var name = DomainAccount.NormalizeUsername(username);
            var rows = _db.Carts.Where(c => c.Username == name).ToList();

            foreach (var row in rows.Where(r => !cart.Lines.ContainsKey(r.ID_P)))
                _db.Carts.DeleteOnSubmit(row);

            foreach (var line in cart.Lines)
            {
                var row = rows.FirstOrDefault(r => r.ID_P == line.Key);
                if (row == null)
                    _db.Carts.InsertOnSubmit(new Cart { Username = name, ID_P = line.Key, Quantity = line.Value, CreaDate = now });
                else if (row.Quantity != line.Value)
                    row.Quantity = line.Value;
            }
        }
    }
}
