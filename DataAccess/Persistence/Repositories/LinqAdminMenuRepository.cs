using System;
using System.Collections.Generic;
using System.Linq;
using BookStore.Application.Abstractions.Persistence;
using BookStore.Domain.Entities;

namespace DataAccess.Persistence.Repositories
{
    internal class LinqAdminMenuRepository : IAdminMenuRepository
    {
        private readonly BookStoreDataContext _db;

        public LinqAdminMenuRepository(BookStoreDataContext db)
        {
            _db = db;
        }

        public IReadOnlyList<AdminMenu> GetAll()
        {
            return _db.AdminMenus
                .OrderBy(m => m.SortOrder)
                .ThenBy(m => m.Code)
                .ToList()
                .Select(m => new AdminMenu(m.Code, m.Title, m.Url, m.Icon, m.Description, m.SortOrder))
                .ToList();
        }

        public IReadOnlyList<string> GetAllowedCodes(string username)
        {
            string name = BookStore.Domain.Entities.Account.NormalizeUsername(username);
            return _db.AccountMenuPermissions
                .Where(p => p.Username == name)
                .Select(p => p.MenuCode)
                .ToList()
                .Select(AdminMenuCodes.Normalize)
                .ToList();
        }

        public IDictionary<string, int> CountByUser()
        {
            return _db.AccountMenuPermissions
                .GroupBy(p => p.Username)
                .Select(g => new { Username = g.Key, Count = g.Count() })
                .ToDictionary(x => BookStore.Domain.Entities.Account.NormalizeUsername(x.Username), x => x.Count);
        }

        public void ReplaceForUser(string username, IReadOnlyCollection<string> menuCodes, string grantedBy, DateTime grantedAt)
        {
            string name = BookStore.Domain.Entities.Account.NormalizeUsername(username);
            var existing = _db.AccountMenuPermissions.Where(p => p.Username == name).ToList();
            var wanted = new HashSet<string>((menuCodes ?? Array.Empty<string>()).Select(AdminMenuCodes.Normalize), StringComparer.OrdinalIgnoreCase);

            foreach (var row in existing)
            {
                if (!wanted.Contains(row.MenuCode))
                    _db.AccountMenuPermissions.DeleteOnSubmit(row);
            }

            var existingCodes = new HashSet<string>(existing.Select(r => AdminMenuCodes.Normalize(r.MenuCode)), StringComparer.OrdinalIgnoreCase);
            string actor = string.IsNullOrWhiteSpace(grantedBy) ? null : BookStore.Domain.Entities.Account.NormalizeUsername(grantedBy);
            foreach (var code in wanted)
            {
                if (!existingCodes.Contains(code))
                {
                    _db.AccountMenuPermissions.InsertOnSubmit(new AccountMenuPermissionRow
                    {
                        Username = name,
                        MenuCode = code,
                        GrantedAt = grantedAt,
                        GrantedBy = actor
                    });
                }
            }
        }

        public void ClearForUser(string username)
        {
            string name = BookStore.Domain.Entities.Account.NormalizeUsername(username);
            var existing = _db.AccountMenuPermissions.Where(p => p.Username == name).ToList();
            if (existing.Count > 0)
                _db.AccountMenuPermissions.DeleteAllOnSubmit(existing);
        }
    }
}
