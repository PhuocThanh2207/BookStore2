using System;
using BookStore.Domain.Common;
using BookStore.Domain.ValueObjects;

namespace BookStore.Domain.Entities
{
    /// <summary>
    /// Danh gia don hang (bang Reviews, R12): chi don "Giao thanh cong", moi don 1 lan, 1-5 sao.
    /// Ho tro quan tri an/hien nhan xet spam va phan hoi tu cua hang.
    /// </summary>
    public class Review
    {
        public const int MaxContentLength = 1000;
        public const int MaxReplyLength = 500;

        public long Id { get; }
        public long OrderId { get; }
        public string Username { get; }
        public Rating Rating { get; }
        public string Content { get; }
        public DateTime CreatedAt { get; }
        public bool IsHidden { get; private set; }
        public string AdminReply { get; private set; }
        public DateTime? RepliedAt { get; private set; }

        public Review(long id, long orderId, string username, Rating rating, string content, DateTime createdAt,
                      bool isHidden = false, string adminReply = null, DateTime? repliedAt = null)
        {
            Id = id; OrderId = orderId; Username = username; Rating = rating; Content = content; CreatedAt = createdAt;
            IsHidden = isHidden; AdminReply = adminReply; RepliedAt = repliedAt;
        }

        /// <summary>Tao danh gia cho don; nem loi neu don chua giao hoac khong phai cua nguoi danh gia.</summary>
        public static Review Write(long id, Order order, string username, int stars, string content, DateTime now)
        {
            DomainException.When(order == null || order.Username != username, "Không tìm thấy đơn hàng.");
            DomainException.When(!order.IsDelivered, "Chỉ đánh giá được đơn đã giao thành công.");
            content = (content ?? "").Trim();
            DomainException.When(content.Length > MaxContentLength, "Nhận xét tối đa " + MaxContentLength + " ký tự.");
            return new Review(id, order.Id, username, new Rating(stars), content.Length == 0 ? null : content, now);
        }

        public void SetHidden(bool hidden) => IsHidden = hidden;

        public void Reply(string reply, DateTime now)
        {
            reply = (reply ?? "").Trim();
            DomainException.When(reply.Length > MaxReplyLength, "Phản hồi tối đa " + MaxReplyLength + " ký tự.");
            if (reply.Length == 0)
            {
                AdminReply = null;
                RepliedAt = null;
            }
            else
            {
                AdminReply = reply;
                RepliedAt = now;
            }
        }
    }
}
