using System.Collections.Generic;
using System.Linq;
using BookStore.Application.Abstractions.Persistence;

namespace DataAccess.Persistence.Repositories
{
    using DomainChat = BookStore.Domain.Entities.ChatMessage;

    /// <summary>Hien thuc IChatRepository tren bang ChatMessages.</summary>
    internal class LinqChatRepository : IChatRepository
    {
        private readonly BookStoreDataContext _db;

        public LinqChatRepository(BookStoreDataContext db)
        {
            _db = db;
        }

        public long NextId() => (_db.ChatMessages.Max(m => (long?)m.ID_TN) ?? 0) + 1;

        public void Add(DomainChat m)
        {
            _db.ChatMessages.InsertOnSubmit(new ChatMessage
            {
                ID_TN = m.Id, Username = m.Username, AdminUser = m.AdminUser, Contents = m.Content,
                FromAdmin = m.FromAdmin, IsRead = m.IsRead, CreaDate = m.CreatedAt
            });
        }

        public IReadOnlyList<DomainChat> GetThread(string username, long afterId, int take) =>
            _db.ChatMessages.Where(m => m.Username == username && m.ID_TN > afterId)
               .OrderByDescending(m => m.ID_TN).Take(take).AsEnumerable().Reverse()
               .Select(m => new DomainChat(m.ID_TN, m.Username, m.AdminUser, m.Contents, m.FromAdmin, m.IsRead, m.CreaDate)).ToList();

        public void MarkRead(string username, bool fromAdmin)
        {
            foreach (var m in _db.ChatMessages.Where(x => x.Username == username && x.FromAdmin == fromAdmin && !x.IsRead))
                m.IsRead = true;
        }

        public int CountUnread(string username, bool fromAdmin) =>
            _db.ChatMessages.Count(m => m.Username == username && m.FromAdmin == fromAdmin && !m.IsRead);

        public IReadOnlyList<ChatThreadRow> Threads(int take)
        {
            var last = _db.ChatMessages.GroupBy(m => m.Username)
                          .Select(g => new
                          {
                              Username = g.Key,
                              LastId = g.Max(m => m.ID_TN),
                              Unread = g.Count(m => !m.FromAdmin && !m.IsRead)
                          })
                          .OrderByDescending(x => x.LastId).Take(take).ToList();
            var ids = last.Select(x => x.LastId).ToList();
            var msgs = _db.ChatMessages.Where(m => ids.Contains(m.ID_TN)).ToDictionary(m => m.ID_TN);
            return last.Select(x => new ChatThreadRow
            {
                Username = x.Username, Unread = x.Unread, LastContent = msgs[x.LastId].Contents,
                LastFromAdmin = msgs[x.LastId].FromAdmin, LastAt = msgs[x.LastId].CreaDate
            }).ToList();
        }
    }
}
