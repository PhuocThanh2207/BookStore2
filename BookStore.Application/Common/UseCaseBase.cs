using System;
using BookStore.Application.Abstractions.Persistence;
using BookStore.Domain.Common;

namespace BookStore.Application.Common
{
    /// <summary>
    /// Lop cha cua moi nhom Use Case. Gom 3 cach lam viec voi CSDL:
    ///   Query(...)        : chi doc
    ///   Run(...)          : ghi trong 1 giao dich, loi nghiep vu -> Result.Fail
    ///   RunWithRetry(...) : nhu Run, thu lai neu trung khoa Max + 1 (2 nguoi dat hang cung luc)
    /// </summary>
    public abstract class UseCaseBase
    {
        private const int MaxRetry = 3;
        private readonly IUnitOfWorkFactory _uowFactory;

        protected UseCaseBase(IUnitOfWorkFactory uowFactory)
        {
            _uowFactory = uowFactory ?? throw new ArgumentNullException(nameof(uowFactory));
        }

        protected T Query<T>(Func<IUnitOfWork, T> work)
        {
            using (var uow = _uowFactory.Create())
            {
                return work(uow);
            }
        }

        protected Result Run(Func<IUnitOfWork, Result> work)
        {
            return Execute(work);
        }

        protected Result<T> Run<T>(Func<IUnitOfWork, Result<T>> work)
        {
            var result = Execute(work);
            return result as Result<T> ?? (result.IsNotFound ? Result.NotFound<T>(result.Error) : Result.Fail<T>(result.Error));
        }

        protected Result<T> RunWithRetry<T>(Func<IUnitOfWork, Result<T>> work)
        {
            for (int attempt = 1; ; attempt++)
            {
                try
                {
                    return Run(work);
                }
                catch (Exception ex) when (IsRetryable(ex) && attempt < MaxRetry)
                {
                    // Thu lai: lan sau Max + 1 ra ma moi, ton kho duoc doc lai
                }
                catch (Exception ex) when (IsRetryable(ex))
                {
                    return Result.Fail<T>("Hệ thống đang bận, bạn vui lòng thử lại.");
                }
            }
        }

        private static bool IsRetryable(Exception ex) =>
            ex is DuplicateKeyException || ex is ConcurrencyConflictException;

        private Result Execute(Func<IUnitOfWork, Result> work)
        {
            using (var uow = _uowFactory.Create())
            {
                try
                {
                    var result = work(uow);
                    if (result.IsSuccess) uow.Commit();
                    return result;
                }
                catch (DomainException ex)
                {
                    return Result.Fail(ex.Message);
                }
            }
        }
    }
}
