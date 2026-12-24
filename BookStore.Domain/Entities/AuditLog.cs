using System;

namespace BookStore.Domain.Entities
{
    /// <summary>Mot ban ghi nhat ky thao tac quan tri (bang AuditLogs).</summary>
    public class AuditLog
    {
        public long Id { get; }
        public string Username { get; }
        public string Action { get; }
        public string Target { get; }
        public string Detail { get; }
        public DateTime CreatedAt { get; }

        public AuditLog(long id, string username, string action, string target, string detail, DateTime createdAt)
        {
            Id = id;
            Username = Account.NormalizeUsername(username);
            Action = (action ?? "").Trim();
            Target = string.IsNullOrWhiteSpace(target) ? null : target.Trim();
            Detail = string.IsNullOrWhiteSpace(detail) ? null : detail.Trim();
            CreatedAt = createdAt;
        }
    }
}
