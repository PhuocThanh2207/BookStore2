using System.Linq;
using BookStore.Application.Abstractions.Persistence;

namespace DataAccess.Persistence.Repositories
{
    using DomainPayment = BookStore.Domain.Entities.Payment;

    /// <summary>Hien thuc IPaymentRepository tren bang Payments (TxnRef UNIQUE).</summary>
    internal class LinqPaymentRepository : IPaymentRepository
    {
        private readonly BookStoreDataContext _db;

        public LinqPaymentRepository(BookStoreDataContext db)
        {
            _db = db;
        }

        public DomainPayment GetByTxnRef(string txnRef)
        {
            var r = _db.Payments.SingleOrDefault(p => p.TxnRef == txnRef);
            return r == null ? null
                : new DomainPayment(r.ID_PM, r.ID_OD, r.Amount, r.TxnRef, r.BankCode, r.ResponseCode, r.PayDate, r.RawData, r.CreaDate);
        }

        public long NextId() => (_db.Payments.Max(p => (long?)p.ID_PM) ?? 0) + 1;

        public void Add(DomainPayment p)
        {
            _db.Payments.InsertOnSubmit(new Payment
            {
                ID_PM = p.Id, ID_OD = p.OrderId, Amount = p.Amount, TxnRef = p.TxnRef, BankCode = p.BankCode,
                ResponseCode = p.ResponseCode, PayDate = p.PayDate, RawData = p.RawData, CreaDate = p.CreatedAt
            });
        }
    }
}
