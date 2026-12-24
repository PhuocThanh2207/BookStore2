using System.Linq;
using BookStore.Application.Abstractions.Persistence;
using BookStore.Application.Common;
using BookStore.Domain.Entities;

namespace DataAccess.Persistence.Repositories
{
    internal class LinqAuditLogRepository : IAuditLogRepository
    {
        private readonly BookStoreDataContext _db;

        public LinqAuditLogRepository(BookStoreDataContext db)
        {
            _db = db;
        }

        public long NextId() => (_db.AuditLogs.Max(x => (long?)x.ID_AL) ?? 0) + 1;

        public void Add(AuditLog log)
        {
            _db.AuditLogs.InsertOnSubmit(new AuditLogRow
            {
                ID_AL = log.Id,
                Username = log.Username,
                Action = log.Action,
                Target = log.Target,
                Detail = log.Detail,
                CreaDate = log.CreatedAt
            });
        }

        public PagedResult<AuditLog> Search(string keyword, int skip, int take)
        {
            IQueryable<AuditLogRow> rows = _db.AuditLogs;
            var k = (keyword ?? "").Trim();
            if (k.Length > 0)
            {
                rows = rows.Where(x => x.Username.Contains(k) || x.Action.Contains(k)
                                    || (x.Target != null && x.Target.Contains(k))
                                    || (x.Detail != null && x.Detail.Contains(k)));
            }
            int total = rows.Count();
            var items = rows.OrderByDescending(x => x.CreaDate).ThenByDescending(x => x.ID_AL)
                            .Skip(skip).Take(take).AsEnumerable()
                            .Select(x => new AuditLog(x.ID_AL, x.Username, x.Action, x.Target, x.Detail, x.CreaDate))
                            .ToList();
            return new PagedResult<AuditLog>(items, total);
        }
    }
}
