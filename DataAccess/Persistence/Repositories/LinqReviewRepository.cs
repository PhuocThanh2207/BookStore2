using System;
using System.Collections.Generic;
using System.Linq;
using BookStore.Application.Abstractions.Persistence;
using BookStore.Application.Common;
using BookStore.Domain.ValueObjects;

namespace DataAccess.Persistence.Repositories
{
    using DomainReview = BookStore.Domain.Entities.Review;

    /// <summary>Hien thuc IReviewRepository tren bang Reviews (ID_OD UNIQUE, ho tro an spam & phan hoi).</summary>
    internal class LinqReviewRepository : IReviewRepository
    {
        private readonly BookStoreDataContext _db;

        public LinqReviewRepository(BookStoreDataContext db)
        {
            _db = db;
        }

        public DomainReview Get(long id)
        {
            var r = _db.Reviews.SingleOrDefault(x => x.ID_DG == id);
            return r == null ? null : ToEntity(r);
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
                Stars = review.Rating.Stars, Contents = review.Content, CreaDate = review.CreatedAt,
                IsHidden = review.IsHidden, AdminReply = review.AdminReply, RepliedAt = review.RepliedAt
            });
        }

        public void Update(DomainReview review)
        {
            var row = _db.Reviews.Single(x => x.ID_DG == review.Id);
            row.IsHidden = review.IsHidden;
            row.AdminReply = review.AdminReply;
            row.RepliedAt = review.RepliedAt;
        }

        public Tuple<double, int> RatingForBook(long bookId)
        {
            var stars = (from r in _db.Reviews
                         where !r.IsHidden && _db.OrderDetails.Any(d => d.ID_OD == r.ID_OD && d.ID_P == bookId)
                         select (int)r.Stars).ToList();
            return Tuple.Create(stars.Count == 0 ? 0 : stars.Average(), stars.Count);
        }

        public IReadOnlyList<DomainReview> RecentForBook(long bookId, int take) =>
            (from r in _db.Reviews
             where !r.IsHidden && r.Contents != null && _db.OrderDetails.Any(d => d.ID_OD == r.ID_OD && d.ID_P == bookId)
             orderby r.CreaDate descending
             select r).Take(take).AsEnumerable().Select(ToEntity).ToList();

        public PagedResult<DomainReview> ListAll(string filter, int skip, int take)
        {
            IQueryable<Review> rows = _db.Reviews;
            switch ((filter ?? "").Trim().ToLowerInvariant())
            {
                case "visible": rows = rows.Where(r => !r.IsHidden); break;
                case "hidden": rows = rows.Where(r => r.IsHidden); break;
                case "unreplied": rows = rows.Where(r => !r.IsHidden && (r.AdminReply == null || r.AdminReply == "")); break;
            }
            int total = rows.Count();
            var items = rows.OrderByDescending(r => r.CreaDate).ThenByDescending(r => r.ID_DG)
                            .Skip(skip).Take(take).AsEnumerable().Select(ToEntity).ToList();
            return new PagedResult<DomainReview>(items, total);
        }

        private static DomainReview ToEntity(Review r) =>
            new DomainReview(r.ID_DG, r.ID_OD, r.Username, new Rating(r.Stars), r.Contents, r.CreaDate,
                             r.IsHidden, r.AdminReply, r.RepliedAt);
    }
}
