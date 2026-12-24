using System;

namespace BookStore.Application.Abstractions.Persistence
{
    /// <summary>
    /// PORT: mot phien lam viec voi CSDL. Moi thay doi qua cac repository
    /// chi duoc luu khi goi Commit() (1 giao dich).
    /// Hien thuc: DataAccess.Persistence.LinqUnitOfWork
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        IBookRepository Books { get; }
        ICategoryRepository Categories { get; }
        IAccountRepository Accounts { get; }
        ICartRepository Carts { get; }
        IOrderRepository Orders { get; }
        IPasswordResetRepository PasswordResets { get; }
        IPaymentRepository Payments { get; }
        IReviewRepository Reviews { get; }
        IReportRepository Reports { get; }
        IChatRepository Chats { get; }
        IAdminMenuRepository AdminMenus { get; }
        IWishlistRepository Wishlists { get; }
        IAuditLogRepository AuditLogs { get; }

        /// <summary>Luu tat ca thay doi. Nem DuplicateKeyException neu trung khoa chinh.</summary>
        void Commit();
    }

    /// <summary>PORT: tao IUnitOfWork moi cho moi Use Case.</summary>
    public interface IUnitOfWorkFactory
    {
        IUnitOfWork Create();
    }
}
