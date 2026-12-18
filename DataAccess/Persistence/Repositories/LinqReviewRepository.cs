using System;
using System.Collections.Generic;
using System.Linq;
using BookStore.Application.Abstractions.Persistence;
using BookStore.Domain.ValueObjects;

namespace DataAccess.Persistence.Repositories
{
    using DomainReview = BookStore.Domain.Entities.Review;

    /// <summary>Hien thuc IReviewRepository tren bang Reviews (ID_OD UNIQUE).</summary>
    internal class LinqReviewRepository : IReviewRepository
    {
        private readonly BookStoreDataContext _db;

        public LinqReviewRepository(BookStoreDataContext db)
        {
            _db = db;
        }

        public DomainReview GetByOrder(long orderId)
        {
            var r = _db.Reviews.SingleOrDefault(x => x.ID_OD == orderId);
            return r == null ? null : ToEntity(r);
        }

        public long NextId() => (_db.Reviews.Max(r => (long?)r.ID_DG) ?? 0) + 1;

        public void Add(DomainReview review)
        {
            _db.Reviews.InsertOnSubmit(new Review
            {
                ID_DG = review.Id, ID_OD = review.OrderId, Username = review.Username,
                Stars = review.Rating.Stars, Contents = review.Content, CreaDate = review.CreatedAt
            });
        }

        public Tuple<double, int> RatingForBook(long bookId)
        {
            var stars = (from r in _db.Reviews
                         where _db.OrderDetails.Any(d => d.ID_OD == r.ID_OD && d.ID_P == bookId)
                         select (int)r.Stars).ToList();
            return Tuple.Create(stars.Count == 0 ? 0 : stars.Average(), stars.Count);
        }

        public IReadOnlyList<DomainReview> RecentForBook(long bookId, int take) =>
            (from r in _db.Reviews
             where r.Contents != null && _db.OrderDetails.Any(d => d.ID_OD == r.ID_OD && d.ID_P == bookId)
             orderby r.CreaDate descending
             select r).Take(take).AsEnumerable().Select(ToEntity).ToList();

        private static DomainReview ToEntity(Review r) =>
            new DomainReview(r.ID_DG, r.ID_OD, r.Username, new Rating(r.Stars), r.Contents, r.CreaDate);
    }
}
