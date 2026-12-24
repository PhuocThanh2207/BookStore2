using System.Data.SqlClient;
using BookStore.Application.Abstractions.Persistence;
using BookStore.Application.Common;
using DataAccess.Persistence.Repositories;

namespace DataAccess.Persistence
{
    /// <summary>
    /// Hien thuc IUnitOfWork: 1 BookStoreDataContext dung chung cho cac repository,
    /// Commit() = SubmitChanges() (LINQ to SQL tu boc trong 1 giao dich).
    /// </summary>
    public class LinqUnitOfWork : IUnitOfWork
    {
        private readonly BookStoreDataContext _db;
        private IBookRepository _books;
        private ICategoryRepository _categories;
        private IAccountRepository _accounts;
        private ICartRepository _carts;
        private IOrderRepository _orders;
        private IPasswordResetRepository _passwordResets;
        private IPaymentRepository _payments;
        private IReviewRepository _reviews;
        private IReportRepository _reports;
        private IChatRepository _chats;
        private IAdminMenuRepository _adminMenus;
        private IWishlistRepository _wishlists;
        private IAuditLogRepository _auditLogs;

        public LinqUnitOfWork(string connectionString)
        {
            _db = new BookStoreDataContext(connectionString);
        }

        public IBookRepository Books => _books ?? (_books = new LinqBookRepository(_db));
        public ICategoryRepository Categories => _categories ?? (_categories = new LinqCategoryRepository(_db));
        public IAccountRepository Accounts => _accounts ?? (_accounts = new LinqAccountRepository(_db));
        public ICartRepository Carts => _carts ?? (_carts = new LinqCartRepository(_db));
        public IOrderRepository Orders => _orders ?? (_orders = new LinqOrderRepository(_db));
        public IPasswordResetRepository PasswordResets => _passwordResets ?? (_passwordResets = new LinqPasswordResetRepository(_db));
        public IPaymentRepository Payments => _payments ?? (_payments = new LinqPaymentRepository(_db));
        public IReviewRepository Reviews => _reviews ?? (_reviews = new LinqReviewRepository(_db));
        public IReportRepository Reports => _reports ?? (_reports = new LinqReportRepository(_db));
        public IChatRepository Chats => _chats ?? (_chats = new LinqChatRepository(_db));
        public IAdminMenuRepository AdminMenus => _adminMenus ?? (_adminMenus = new LinqAdminMenuRepository(_db));
        public IWishlistRepository Wishlists => _wishlists ?? (_wishlists = new LinqWishlistRepository(_db));
        public IAuditLogRepository AuditLogs => _auditLogs ?? (_auditLogs = new LinqAuditLogRepository(_db));

        public void Commit()
        {
            try
            {
                _db.SubmitChanges();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                // 2627 / 2601: trung khoa chinh / chi muc UNIQUE -> de UseCaseBase thu lai
                throw new DuplicateKeyException(ex);
            }
            catch (System.Data.Linq.ChangeConflictException ex)
            {
                // Dong da bi nguoi khac sua (vd. Stock) giua luc doc va luc luu -> de RunWithRetry doc lai
                throw new ConcurrencyConflictException(ex);
            }
        }

        public void Dispose() => _db.Dispose();
    }

    public class LinqUnitOfWorkFactory : IUnitOfWorkFactory
    {
        private readonly string _connectionString;

        public LinqUnitOfWorkFactory(string connectionString)
        {
            _connectionString = connectionString;
        }

        public IUnitOfWork Create() => new LinqUnitOfWork(_connectionString);
    }
}
