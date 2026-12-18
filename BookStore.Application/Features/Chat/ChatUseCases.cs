using System;
using System.Collections.Generic;
using System.Linq;
using BookStore.Application.Abstractions.Persistence;
using BookStore.Application.Abstractions.Services;
using BookStore.Application.Common;
using BookStore.Domain.Entities;

namespace BookStore.Application.Features.Chat
{
    public class ChatMessageDto
    {
        public long Id { get; set; }
        public string Content { get; set; }
        public bool FromStaff { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ChatThreadDto
    {
        public string Username { get; set; }
        public string FullName { get; set; }
        public List<ChatMessageDto> Messages { get; set; } = new List<ChatMessageDto>();
        public long LastId { get; set; }
    }

    public class ChatThreadSummaryDto
    {
        public string Username { get; set; }
        public string FullName { get; set; }
        public string LastContent { get; set; }
        public bool LastFromStaff { get; set; }
        public DateTime LastAt { get; set; }
        public int Unread { get; set; }
    }

    /// <summary>
    /// Chat voi nhan vien (R20). Khach (da dang nhap) co 1 cuoc tro chuyen; quan tri vien xem danh sach
    /// cuoc tro chuyen kem so tin chua doc va tra loi. Trang hoi lai bang Ajax moi 3 giay (afterId = tin cuoi da co).
    /// </summary>
    public class ChatUseCases : UseCaseBase
    {
        public const int PageSize = 50;
        private const int MaxPerMinute = 10;
        private readonly ICurrentUser _user;
        private readonly IClock _clock;

        public ChatUseCases(IUnitOfWorkFactory uowFactory, ICurrentUser user, IClock clock) : base(uowFactory)
        {
            _user = user; _clock = clock;
        }

        private string Me => Account.NormalizeUsername(_user.Username);

        // ---------- phia khach ----------

        /// <summary>Tin moi (Id &gt; afterId) cua khach dang dang nhap; danh dau tin nhan vien la da doc.</summary>
        public Result<ChatThreadDto> MyMessages(long afterId)
        {
            if (!_user.IsAuthenticated) return Result.Fail<ChatThreadDto>("Bạn cần đăng nhập để chat với nhân viên.");
            if (_user.IsAdmin) return Result.Fail<ChatThreadDto>("Quản trị viên trả lời khách ở trang quản trị.");
            return Run(uow =>
            {
                var dto = Thread(uow, Me, afterId);
                if (dto.Messages.Any(m => m.FromStaff)) uow.Chats.MarkRead(Me, true);
                return Result.Ok(dto);
            });
        }

        /// <summary>So tin nhan vien gui ma khach chua xem (cham do tren nut Cu Bong).</summary>
        public int MyUnread()
        {
            if (!_user.IsAuthenticated || _user.IsAdmin) return 0;
            return Query(uow => uow.Chats.CountUnread(Me, true));
        }

        public Result<ChatMessageDto> Send(string content)
        {
            if (!_user.IsAuthenticated) return Result.Fail<ChatMessageDto>("Bạn cần đăng nhập để chat với nhân viên.");
            if (_user.IsAdmin) return Result.Fail<ChatMessageDto>("Quản trị viên trả lời khách ở trang quản trị.");
            return RunWithRetry(uow =>
            {
                // Chong spam: toi da 10 tin / phut
                var recent = uow.Chats.GetThread(Me, 0, MaxPerMinute);
                if (recent.Count(m => !m.FromAdmin && m.CreatedAt > _clock.Now.AddMinutes(-1)) >= MaxPerMinute)
                    return Result.Fail<ChatMessageDto>("Bạn gửi nhanh quá, chờ một chút rồi gửi tiếp nhé.");
                var msg = ChatMessage.FromCustomer(uow.Chats.NextId(), Me, content, _clock.Now);
                uow.Chats.Add(msg);
                return Result.Ok(ToDto(msg));
            });
        }

        // ---------- phia quan tri ----------

        public Result<List<ChatThreadSummaryDto>> Threads()
        {
            if (!_user.HasMenu(AdminMenuCodes.Chat)) return Result.Fail<List<ChatThreadSummaryDto>>("Chỉ quản trị viên.");
            return Result.Ok(Query(uow => uow.Chats.Threads(100).Select(t =>
            {
                var a = uow.Accounts.Get(t.Username);
                return new ChatThreadSummaryDto
                {
                    Username = t.Username, FullName = a == null ? t.Username : a.FullName, LastContent = t.LastContent,
                    LastFromStaff = t.LastFromAdmin, LastAt = t.LastAt, Unread = t.Unread
                };
            }).ToList()));
        }

        /// <summary>Tin cua 1 khach; danh dau tin cua khach la nhan vien da doc.</summary>
        public Result<ChatThreadDto> CustomerThread(string username, long afterId)
        {
            if (!_user.HasMenu(AdminMenuCodes.Chat)) return Result.Fail<ChatThreadDto>("Chỉ quản trị viên.");
            var name = Account.NormalizeUsername(username);
            return Run(uow =>
            {
                if (uow.Accounts.Get(name) == null) return Result.NotFound<ChatThreadDto>("Không tìm thấy khách hàng.");
                var dto = Thread(uow, name, afterId);
                if (dto.Messages.Any(m => !m.FromStaff)) uow.Chats.MarkRead(name, false);
                return Result.Ok(dto);
            });
        }

        public Result<ChatMessageDto> Reply(string username, string content)
        {
            if (!_user.HasMenu(AdminMenuCodes.Chat)) return Result.Fail<ChatMessageDto>("Chỉ quản trị viên.");
            var name = Account.NormalizeUsername(username);
            return RunWithRetry(uow =>
            {
                var customer = uow.Accounts.Get(name);
                if (customer == null || customer.IsAdmin) return Result.NotFound<ChatMessageDto>("Không tìm thấy khách hàng.");
                var msg = ChatMessage.FromStaff(uow.Chats.NextId(), name, Me, content, _clock.Now);
                uow.Chats.Add(msg);
                return Result.Ok(ToDto(msg));
            });
        }

        // ---------- ho tro ----------

        private static ChatThreadDto Thread(IUnitOfWork uow, string username, long afterId)
        {
            var msgs = uow.Chats.GetThread(username, Math.Max(0, afterId), PageSize);
            var a = uow.Accounts.Get(username);
            return new ChatThreadDto
            {
                Username = username,
                FullName = a == null ? username : a.FullName,
                Messages = msgs.Select(ToDto).ToList(),
                LastId = msgs.Count == 0 ? afterId : msgs.Max(m => m.Id)
            };
        }

        private static ChatMessageDto ToDto(ChatMessage m) =>
            new ChatMessageDto { Id = m.Id, Content = m.Content, FromStaff = m.FromAdmin, CreatedAt = m.CreatedAt };
    }
}
