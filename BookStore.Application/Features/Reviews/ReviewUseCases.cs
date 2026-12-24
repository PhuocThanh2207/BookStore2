using System;
using System.Collections.Generic;
using System.Linq;
using BookStore.Application.Abstractions.Persistence;
using BookStore.Application.Abstractions.Services;
using BookStore.Application.Common;
using BookStore.Application.Features.Admin;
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

    public class AdminReviewRowDto
    {
        public long Id { get; set; }
        public long OrderId { get; set; }
        public string Username { get; set; }
        public int Stars { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsHidden { get; set; }
        public string AdminReply { get; set; }
        public DateTime? RepliedAt { get; set; }
    }

    public class AdminReviewListDto
    {
        public List<AdminReviewRowDto> Items { get; set; } = new List<AdminReviewRowDto>();
        public int Total { get; set; }
        public int Page { get; set; }
        public int PageCount { get; set; }
        public string Filter { get; set; }
    }

    /// <summary>Danh gia don (R12), diem trung binh hien o trang sach, va quan tri an/phan hoi danh gia.</summary>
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
                var review = Review.Write(uow.Reviews.NextId(), order, me, stars, content, _clock.Now);
                uow.Reviews.Add(review);
                return Result.Ok(true);
            });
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
                        Id = x.Id, Stars = x.Rating.Stars, Content = x.Content, Username = MaskName(x.Username),
                        CreatedAt = x.CreatedAt, IsHidden = x.IsHidden, AdminReply = x.AdminReply, RepliedAt = x.RepliedAt
                    }).ToList()
                };
            });
        }

        // ----- Quan tri danh gia (menu "reviews") -----

        public AdminReviewListDto AdminList(string filter, int page, int pageSize)
        {
            if (!_user.HasMenu(AdminMenuCodes.Reviews)) return new AdminReviewListDto();
            filter = (filter ?? "").Trim().ToLowerInvariant();
            return Query(uow =>
            {
                var req = new PageRequest(page, pageSize);
                var res = uow.Reviews.ListAll(filter, req.Skip, req.PageSize);
                return new AdminReviewListDto
                {
                    Items = res.Items.Select(x => new AdminReviewRowDto
                    {
                        Id = x.Id, OrderId = x.OrderId, Username = x.Username, Stars = x.Rating.Stars,
                        Content = x.Content, CreatedAt = x.CreatedAt, IsHidden = x.IsHidden,
                        AdminReply = x.AdminReply, RepliedAt = x.RepliedAt
                    }).ToList(),
                    Total = res.Total,
                    Page = req.Page,
                    PageCount = req.PageCountOf(res.Total),
                    Filter = filter
                };
            });
        }

        public Result<string> SetHidden(long reviewId, bool hidden)
        {
            if (!_user.HasMenu(AdminMenuCodes.Reviews)) return Result.Fail<string>("Bạn không có quyền quản lý đánh giá.");
            return RunWithRetry(uow =>
            {
                var rv = uow.Reviews.Get(reviewId);
                if (rv == null) return Result.NotFound<string>("Không tìm thấy đánh giá.");
                rv.SetHidden(hidden);
                uow.Reviews.Update(rv);
                AuditLogUseCases.Record(uow, _user.Username, hidden ? "Ẩn đánh giá" : "Hiện đánh giá",
                    "Đánh giá #" + rv.Id + " (Đơn #" + rv.OrderId + ")", "Khách @" + rv.Username, _clock.Now);
                return Result.Ok(hidden ? "Đã ẩn đánh giá #" + rv.Id + "." : "Đã hiện lại đánh giá #" + rv.Id + ".");
            });
        }

        public Result<string> Reply(long reviewId, string replyText)
        {
            if (!_user.HasMenu(AdminMenuCodes.Reviews)) return Result.Fail<string>("Bạn không có quyền quản lý đánh giá.");
            return RunWithRetry(uow =>
            {
                var rv = uow.Reviews.Get(reviewId);
                if (rv == null) return Result.NotFound<string>("Không tìm thấy đánh giá.");
                rv.Reply(replyText, _clock.Now);
                uow.Reviews.Update(rv);
                AuditLogUseCases.Record(uow, _user.Username, "Phản hồi đánh giá",
                    "Đánh giá #" + rv.Id + " (Đơn #" + rv.OrderId + ")", rv.AdminReply ?? "(Xóa phản hồi)", _clock.Now);
                return Result.Ok("Đã lưu phản hồi cho đánh giá #" + rv.Id + ".");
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
