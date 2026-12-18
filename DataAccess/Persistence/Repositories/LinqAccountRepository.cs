using System.Linq;
using BookStore.Application.Abstractions.Persistence;
using BookStore.Application.Common;
using DataAccess.Persistence.Mappers;

namespace DataAccess.Persistence.Repositories
{
    using DomainAccount = BookStore.Domain.Entities.Account;

    /// <summary>Hien thuc IAccountRepository tren bang Accounts.</summary>
    internal class LinqAccountRepository : IAccountRepository
    {
        private readonly BookStoreDataContext _db;

        public LinqAccountRepository(BookStoreDataContext db)
        {
            _db = db;
        }

        public DomainAccount Get(string username)
        {
            var name = DomainAccount.NormalizeUsername(username);
            var row = _db.Accounts.SingleOrDefault(a => a.Username == name);   // collation CI: khong phan biet hoa/thuong
            return row == null ? null : EntityMapper.ToEntity(row);
        }

        public DomainAccount GetByEmail(string email)
        {
            var e = DomainAccount.NormalizeEmail(email);
            if (e.Length == 0) return null;
            var row = _db.Accounts.SingleOrDefault(a => a.Email == e);
            return row == null ? null : EntityMapper.ToEntity(row);
        }

        public PagedResult<DomainAccount> Search(string keyword, int skip, int take)
        {
            IQueryable<Account> rows = _db.Accounts;
            var k = (keyword ?? "").Trim();
            if (k.Length > 0)
                rows = rows.Where(a => a.Username.Contains(k) || a.Fullname.Contains(k) || a.Email.Contains(k) || a.Phone.Contains(k));
            int total = rows.Count();
            var page = rows.OrderByDescending(a => a.Permission).ThenBy(a => a.Username).Skip(skip).Take(take)
                           .AsEnumerable().Select(EntityMapper.ToEntity).ToList();
            return new PagedResult<DomainAccount>(page, total);
        }

        public bool EmailTaken(string email, string exceptUsername)
        {
            var e = DomainAccount.NormalizeEmail(email);
            var except = DomainAccount.NormalizeUsername(exceptUsername);
            return _db.Accounts.Any(a => a.Email == e && a.Username != except);
        }

        public void Add(DomainAccount account)
        {
            var row = new Account();
            EntityMapper.CopyTo(account, row);
            _db.Accounts.InsertOnSubmit(row);
        }

        public void Update(DomainAccount account)
        {
            var row = _db.Accounts.Single(a => a.Username == account.Username);
            EntityMapper.CopyTo(account, row);
        }
    }
}
