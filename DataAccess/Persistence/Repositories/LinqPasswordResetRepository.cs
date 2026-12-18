using System;
using System.Linq;
using BookStore.Application.Abstractions.Persistence;

namespace DataAccess.Persistence.Repositories
{
    using DomainReset = BookStore.Domain.Entities.PasswordReset;
    using DomainAccount = BookStore.Domain.Entities.Account;

    /// <summary>Hien thuc IPasswordResetRepository tren bang PasswordResets.</summary>
    internal class LinqPasswordResetRepository : IPasswordResetRepository
    {
        private readonly BookStoreDataContext _db;

        public LinqPasswordResetRepository(BookStoreDataContext db)
        {
            _db = db;
        }

        public DomainReset GetLatest(string username)
        {
            var name = DomainAccount.NormalizeUsername(username);
            var row = _db.PasswordResets.Where(r => r.Username == name).OrderByDescending(r => r.ID_RS).FirstOrDefault();
            return row == null ? null
                : new DomainReset(row.ID_RS, row.Username, row.OtpHash, row.ExpireAt, row.Used, row.Attempts, row.CreaDate);
        }

        public int CountSince(string username, DateTime since)
        {
            var name = DomainAccount.NormalizeUsername(username);
            return _db.PasswordResets.Count(r => r.Username == name && r.CreaDate >= since);
        }

        public long NextId() => (_db.PasswordResets.Max(r => (long?)r.ID_RS) ?? 0) + 1;

        public void Add(DomainReset reset)
        {
            _db.PasswordResets.InsertOnSubmit(new PasswordReset
            {
                ID_RS = reset.Id,
                Username = reset.Username,
                OtpHash = reset.OtpHash,
                ExpireAt = reset.ExpireAt,
                Used = reset.Used,
                Attempts = (byte)reset.Attempts,
                CreaDate = reset.CreatedAt
            });
        }

        public void Update(DomainReset reset)
        {
            var row = _db.PasswordResets.Single(r => r.ID_RS == reset.Id);
            row.Used = reset.Used;
            row.Attempts = (byte)Math.Min(255, reset.Attempts);
        }
    }
}
