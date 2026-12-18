using System;
using BookStore.Domain.Common;

namespace BookStore.Domain.Entities
{
    /// <summary>
    /// 1 tin nhan giua khach va cua hang (bang ChatMessages, R20). Moi khach co 1 cuoc tro chuyen
    /// (Username = khach); tin cua nhan vien co FromAdmin = true va AdminUser = nguoi tra loi.
    /// </summary>
    public class ChatMessage
    {
        public const int MaxLength = 1000;

        public long Id { get; }
        public string Username { get; }
        public string AdminUser { get; }
        public string Content { get; }
        public bool FromAdmin { get; }
        public bool IsRead { get; }
        public DateTime CreatedAt { get; }

        public ChatMessage(long id, string username, string adminUser, string content, bool fromAdmin, bool isRead, DateTime createdAt)
        {
            Id = id; Username = username; AdminUser = adminUser; Content = content; FromAdmin = fromAdmin; IsRead = isRead; CreatedAt = createdAt;
        }

        public static ChatMessage FromCustomer(long id, string username, string content, DateTime now) =>
            new ChatMessage(id, username, null, Clean(content), false, false, now);

        public static ChatMessage FromStaff(long id, string customer, string staff, string content, DateTime now) =>
            new ChatMessage(id, customer, staff, Clean(content), true, false, now);

        private static string Clean(string content)
        {
            content = (content ?? "").Trim();
            DomainException.When(content.Length == 0, "Bạn chưa nhập tin nhắn.");
            DomainException.When(content.Length > MaxLength, "Tin nhắn tối đa " + MaxLength + " ký tự.");
            return content;
        }
    }
}
