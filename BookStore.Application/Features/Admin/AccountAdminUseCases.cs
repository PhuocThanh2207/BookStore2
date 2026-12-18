using System;
using System.Collections.Generic;
using System.Linq;
using BookStore.Application.Abstractions.Persistence;
using BookStore.Application.Abstractions.Services;
using BookStore.Application.Common;
using BookStore.Domain.Entities;
using BookStore.Domain.Enums;

namespace BookStore.Application.Features.Admin
{
    public class AdminAccountRowDto
    {
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsLocked { get; set; }
        public bool IsMe { get; set; }
        public int OrderCount { get; set; }
        public int MenuCount { get; set; }
        public int TotalMenus { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class AdminAccountListDto
    {
        public List<AdminAccountRowDto> Items { get; set; } = new List<AdminAccountRowDto>();
        public int Total { get; set; }
        public int Page { get; set; }
        public int PageCount { get; set; }
    }

    public class AdminMenuDto
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public string Url { get; set; }
        public string Icon { get; set; }
        public string Description { get; set; }
        public int SortOrder { get; set; }
        public bool Granted { get; set; }
    }

    public class AccountPermissionsDto
    {
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsMe { get; set; }
        public List<AdminMenuDto> Menus { get; set; } = new List<AdminMenuDto>();
    }

    /// <summary>
    /// Quan tri tai khoan (R17): khoa / mo khoa, doi quyen khach <-> quan tri,
    /// va phan quyen truy cap den tung menu quan tri.
    /// Khong duoc tu khoa, tu ha quyen, hoac tu bo quyen menu Tai khoan cua chinh minh.
    /// </summary>
    public class AccountAdminUseCases : UseCaseBase
    {
        private const string NotAllowed = "Bạn không có quyền quản lý tài khoản.";
        private readonly ICurrentUser _user;
        private readonly IClock _clock;

        public AccountAdminUseCases(IUnitOfWorkFactory uowFactory, ICurrentUser user, IClock clock) : base(uowFactory)
        {
            _user = user;
            _clock = clock;
        }

        private bool CanManageAccounts => _user.HasMenu(AdminMenuCodes.Accounts);

        /// <summary>Danh sach tat ca menu quan tri (sap theo SortOrder). Dung cho thanh ben Admin.master.</summary>
        public List<AdminMenuDto> GetAllMenus()
        {
            return Query(uow => uow.AdminMenus.GetAll().Select(m => new AdminMenuDto
            {
                Code = m.Code,
                Title = m.Title,
                Url = m.Url,
                Icon = m.Icon,
                Description = m.Description,
                SortOrder = m.SortOrder
            }).ToList());
        }

        /// <summary>Danh sach menu ma nguoi dang nhap hien tai duoc phep vao.</summary>
        public List<AdminMenuDto> GetMyMenus()
        {
            if (!_user.IsAdmin) return new List<AdminMenuDto>();
            return GetAllMenus().Where(m => _user.HasMenu(m.Code)).ToList();
        }

        public AdminAccountListDto List(string keyword, int page, int pageSize)
        {
            if (!CanManageAccounts) return new AdminAccountListDto();
            return Query(uow =>
            {
                var req = new PageRequest(page, pageSize);
                var result = uow.Accounts.Search(TextSearch.Clean(keyword), req.Skip, req.PageSize);
                var orders = uow.Orders.CountByUser();
                var menuCounts = uow.AdminMenus.CountByUser();
                int totalMenus = uow.AdminMenus.GetAll().Count;
                string me = Account.NormalizeUsername(_user.Username);
                return new AdminAccountListDto
                {
                    Items = result.Items.Select(a => new AdminAccountRowDto
                    {
                        Username = a.Username, FullName = a.FullName, Email = a.Email, Phone = a.Phone, IsAdmin = a.IsAdmin,
                        IsLocked = a.IsLocked, IsMe = a.Username == me, CreatedAt = a.CreatedAt,
                        OrderCount = orders.TryGetValue(a.Username, out var n) ? n : 0,
                        MenuCount = a.IsAdmin && menuCounts.TryGetValue(a.Username, out var mc) ? mc : 0,
                        TotalMenus = totalMenus
                    }).ToList(),
                    Total = result.Total,
                    Page = req.Page,
                    PageCount = req.PageCountOf(result.Total)
                };
            });
        }

        public Result<string> SetLocked(string username, bool locked)
        {
            return Change(username, (uow, a) =>
            {
                if (locked) a.Lock(); else a.Unlock();
                return (locked ? "Đã khóa " : "Đã mở khóa ") + a.Username + ".";
            }, locked ? "Bạn không thể tự khóa tài khoản của mình." : null);
        }

        public Result<string> SetAdmin(string username, bool isAdmin)
        {
            return Change(username, (uow, a) =>
            {
                a.ChangeRole(isAdmin ? Role.Admin : Role.Customer);
                if (isAdmin)
                {
                    var allCodes = uow.AdminMenus.GetAll().Select(m => m.Code).ToList();
                    uow.AdminMenus.ReplaceForUser(a.Username, allCodes, _user.Username, _clock.Now);
                }
                else
                {
                    uow.AdminMenus.ClearForUser(a.Username);
                }
                return a.Username + (isAdmin ? " giờ là quản trị viên (đã cấp đủ menu, bạn có thể bấm Phân quyền để tùy chỉnh)." : " giờ là khách hàng.");
            }, isAdmin ? null : "Bạn không thể tự bỏ quyền quản trị của mình.");
        }

        public Result<AccountPermissionsDto> GetPermissions(string username)
        {
            if (!CanManageAccounts) return Result.Fail<AccountPermissionsDto>(NotAllowed);
            return Query(uow =>
            {
                var a = uow.Accounts.Get(username);
                if (a == null) return Result.NotFound<AccountPermissionsDto>("Không tìm thấy tài khoản.");
                if (!a.IsAdmin) return Result.Fail<AccountPermissionsDto>("Chỉ tài khoản quản trị mới có quyền menu. Hãy cấp quyền QT trước.");

                var granted = new HashSet<string>(uow.AdminMenus.GetAllowedCodes(a.Username), StringComparer.OrdinalIgnoreCase);
                string me = Account.NormalizeUsername(_user.Username);
                var dto = new AccountPermissionsDto
                {
                    Username = a.Username,
                    FullName = a.FullName,
                    Email = a.Email,
                    IsAdmin = a.IsAdmin,
                    IsMe = a.Username == me,
                    Menus = uow.AdminMenus.GetAll().Select(m => new AdminMenuDto
                    {
                        Code = m.Code,
                        Title = m.Title,
                        Url = m.Url,
                        Icon = m.Icon,
                        Description = m.Description,
                        SortOrder = m.SortOrder,
                        Granted = granted.Contains(m.Code)
                    }).ToList()
                };
                return Result.Ok(dto);
            });
        }

        public Result<string> SavePermissions(string username, IEnumerable<string> menuCodes)
        {
            if (!CanManageAccounts) return Result.Fail<string>(NotAllowed);
            return Run(uow =>
            {
                var a = uow.Accounts.Get(username);
                if (a == null) return Result.NotFound<string>("Không tìm thấy tài khoản.");
                if (!a.IsAdmin) return Result.Fail<string>("Chỉ tài khoản quản trị mới được phân quyền menu.");

                var valid = new HashSet<string>(uow.AdminMenus.GetAll().Select(m => m.Code), StringComparer.OrdinalIgnoreCase);
                var selected = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                if (menuCodes != null)
                {
                    foreach (var raw in menuCodes)
                    {
                        string code = AdminMenuCodes.Normalize(raw);
                        if (valid.Contains(code)) selected.Add(code);
                    }
                }

                string me = Account.NormalizeUsername(_user.Username);
                if (a.Username == me && !selected.Contains(AdminMenuCodes.Accounts))
                    return Result.Fail<string>("Bạn không thể tự bỏ quyền menu Tài khoản của chính mình.");

                uow.AdminMenus.ReplaceForUser(a.Username, selected.ToList(), _user.Username, _clock.Now);
                return Result.Ok("Đã lưu phân quyền cho " + a.Username + " (" + selected.Count + "/" + valid.Count + " menu).");
            });
        }

        private Result<string> Change(string username, Func<IUnitOfWork, Account, string> action, string selfError)
        {
            if (!CanManageAccounts) return Result.Fail<string>(NotAllowed);
            if (selfError != null && Account.NormalizeUsername(username) == Account.NormalizeUsername(_user.Username))
                return Result.Fail<string>(selfError);
            return Run(uow =>
            {
                var a = uow.Accounts.Get(username);
                if (a == null) return Result.Fail<string>("Không tìm thấy tài khoản.");
                string msg = action(uow, a);
                uow.Accounts.Update(a);
                return Result.Ok(msg);
            });
        }
    }
}
