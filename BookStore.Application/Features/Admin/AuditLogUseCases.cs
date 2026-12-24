using System;
using System.Collections.Generic;
using System.Linq;
using BookStore.Application.Abstractions.Persistence;
using BookStore.Application.Abstractions.Services;
using BookStore.Application.Common;
using BookStore.Domain.Entities;

namespace BookStore.Application.Features.Admin
{
    public class AuditLogRowDto
    {
        public long Id { get; set; }
        public string Username { get; set; }
        public string Action { get; set; }
        public string Target { get; set; }
        public string Detail { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class AuditLogListDto
    {
        public List<AuditLogRowDto> Items { get; set; } = new List<AuditLogRowDto>();
        public int Total { get; set; }
        public int Page { get; set; }
        public int PageCount { get; set; }
    }

    /// <summary>Nhat ky thao tac quan tri (bang AuditLogs).</summary>
    public class AuditLogUseCases : UseCaseBase
    {
        private readonly ICurrentUser _user;

        public AuditLogUseCases(IUnitOfWorkFactory uowFactory, ICurrentUser user) : base(uowFactory)
        {
            _user = user;
        }

        public AuditLogListDto List(string keyword, int page, int pageSize)
        {
            if (!_user.HasMenu(AdminMenuCodes.Audit)) return new AuditLogListDto();
            return Query(uow =>
            {
                var req = new PageRequest(page, pageSize);
                var result = uow.AuditLogs.Search(keyword, req.Skip, req.PageSize);
                return new AuditLogListDto
                {
                    Items = result.Items.Select(x => new AuditLogRowDto
                    {
                        Id = x.Id, Username = x.Username, Action = x.Action,
                        Target = x.Target, Detail = x.Detail, CreatedAt = x.CreatedAt
                    }).ToList(),
                    Total = result.Total,
                    Page = req.Page,
                    PageCount = req.PageCountOf(result.Total)
                };
            });
        }

        /// <summary>Ghi 1 dong nhat ky trong cung giao dich voi thao tac nghiep vu.</summary>
        internal static void Record(IUnitOfWork uow, string username, string action, string target, string detail, DateTime now)
        {
            if (string.IsNullOrWhiteSpace(username)) return;
            uow.AuditLogs.Add(new AuditLog(uow.AuditLogs.NextId(), username, action, target, detail, now));
        }
    }
}
