using System;
using System.Collections.Generic;
using System.Linq;
using BookStore.Application.Abstractions.Persistence;
using BookStore.Application.Abstractions.Services;
using BookStore.Application.Common;
using BookStore.Application.Features.Orders;
using BookStore.Domain.Entities;

namespace BookStore.Application.Features.Reviews
{
    public class BookRatingDto
    {
        public double Average { get; set; }
        public int Count { get; set; }
        public List<ReviewDto> Recent { get; set; } = new List<ReviewDto>();
    }

    /// <summary>Danh gia don (R12) va diem trung binh hien o trang sach (R4).</summary>
    public class ReviewUseCases : UseCaseBase
    {
        private readonly ICurrentUser _user;
        private readonly IClock _clock;

        public ReviewUseCases(IUnitOfWorkFactory uowFactory, ICurrentUser user, IClock clock) : base(uowFactory)
        {
            _user = user; _clock = clock;
        }

        /// <summary>Khach danh gia don cua minh: chi don giao thanh cong, moi don 1 lan.</summary>
        public Result Submit(long orderId, int stars, string content)
        {
            if (!_user.IsAuthenticated) return Result.Fail("Bạn cần đăng nhập.");
            var r = RunWithRetry(uow =>
            {
                var order = uow.Orders.Get(orderId);
                string me = Account.NormalizeUsername(_user.Username);
                if (order == null || order.Username != me) return Result.NotFound<bool>("Không tìm thấy đơn hàng.");
                if (uow.Reviews.GetByOrder(orderId) != null) return Result.Fail<bool>("Đơn này đã được đánh giá rồi.");
                var review = Review.Write(uow.Reviews.NextId(), order, me,
                                          stars, content, _clock.Now);
                uow.Reviews.Add(review);
                return Result.Ok(true);
            });
            // Bam gui 2 lan cung luc: lan sau trung UNIQUE(ID_OD) -> RunWithRetry doc lai -> "da danh gia"
            return r.WithoutValue();
        }

        public BookRatingDto ForBook(long bookId, int recent)
        {
            return Query(uow =>
            {
                var rating = uow.Reviews.RatingForBook(bookId);
                return new BookRatingDto
                {
                    Average = Math.Round(rating.Item1, 1),
                    Count = rating.Item2,
                    Recent = uow.Reviews.RecentForBook(bookId, recent).Select(x => new ReviewDto
                    {
                        Stars = x.Rating.Stars, Content = x.Content, Username = MaskName(x.Username), CreatedAt = x.CreatedAt
                    }).ToList()
                };
            });
        }

        /// <summary>"lanhuong" -> "la***ng" (khong lo ten dang nhap day du o trang cong khai).</summary>
        private static string MaskName(string u)
        {
            if (string.IsNullOrEmpty(u) || u.Length <= 3) return "***";
            return u.Substring(0, 2) + "***" + u.Substring(u.Length - 2);
        }
    }
}
