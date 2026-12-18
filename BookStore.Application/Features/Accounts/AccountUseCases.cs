using System;
using BookStore.Application.Abstractions.Persistence;
using BookStore.Application.Abstractions.Services;
using BookStore.Application.Common;
using BookStore.Domain.Common;
using BookStore.Domain.Entities;

namespace BookStore.Application.Features.Accounts
{
    /// <summary>Nguoi vua dang nhap - tang web luu vao Session.</summary>
    public class SignedInUser
    {
        public string Username { get; set; }
        public string FullName { get; set; }
        public bool IsAdmin { get; set; }
        public System.Collections.Generic.List<string> AllowedMenus { get; set; } = new System.Collections.Generic.List<string>();

        public bool HasMenu(string menuCode)
        {
            if (!IsAdmin) return false;
            if (string.IsNullOrWhiteSpace(menuCode)) return true;
            if (AllowedMenus == null || AllowedMenus.Count == 0) return false;
            string code = AdminMenuCodes.Normalize(menuCode);
            return AllowedMenus.Exists(m => string.Equals(m, code, StringComparison.OrdinalIgnoreCase));
        }
    }

    public class RegisterRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
    }

    public class ProfileDto
    {
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public bool IsAdmin { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>Use Case tai khoan: dang ky, dang nhap, ho so, doi mat khau (R6).</summary>
    public class AccountUseCases : UseCaseBase
    {
        public const string WrongLogin = "Sai tên đăng nhập hoặc mật khẩu.";

        private readonly IPasswordHasher _hasher;
        private readonly IClock _clock;

        public AccountUseCases(IUnitOfWorkFactory uowFactory, IPasswordHasher hasher, IClock clock) : base(uowFactory)
        {
            _hasher = hasher;
            _clock = clock;
        }

        /// <summary>Tao tai khoan khach hang moi va dang nhap luon.</summary>
        public Result<SignedInUser> Register(RegisterRequest r)
        {
            try
            {
                return Run(uow =>
                {
                    Account.EnsureValidPassword(r.Password);
                    var account = Account.Register(r.Username, _hasher.Hash(r.Password), r.FullName, r.Email,
                                                   r.Phone, r.Address, _clock.Now);

                    if (uow.Accounts.Get(account.Username) != null)
                        return Result.Fail<SignedInUser>("Tên đăng nhập “" + account.Username + "” đã có người dùng.");
                    if (uow.Accounts.EmailTaken(account.Email, account.Username))
                        return Result.Fail<SignedInUser>("Email này đã được đăng ký. Bạn thử đăng nhập hoặc dùng “Quên mật khẩu”.");

                    uow.Accounts.Add(account);
                    return Result.Ok(ToSignedIn(account, uow));
                });
            }
            catch (DuplicateKeyException)
            {
                // Hai nguoi bam dang ky cung luc voi cung ten / email
                return Result.Fail<SignedInUser>("Tên đăng nhập hoặc email vừa được người khác đăng ký, bạn chọn tên khác nhé.");
            }
        }

        /// <summary>
        /// Sai ten hoac sai mat khau deu bao chung 1 cau (khong lo ten nao co that).
        /// Tai khoan bi khoa chi bao khi da nhap dung mat khau.
        /// </summary>
        public Result<SignedInUser> Login(string username, string password)
        {
            return Query(uow =>
            {
                var account = uow.Accounts.Get(username);
                if (account == null || !_hasher.Verify(password ?? "", account.PasswordHash))
                    return Result.Fail<SignedInUser>(WrongLogin);
                if (account.IsLocked)
                    return Result.Fail<SignedInUser>("Tài khoản của bạn đang bị khóa. Vui lòng liên hệ cửa hàng.");
                return Result.Ok(ToSignedIn(account, uow));
            });
        }

        /// <summary>Kiem tra lai moi lan tai trang: tai khoan con ton tai va chua bi khoa.</summary>
        public SignedInUser Refresh(string username)
        {
            return Query(uow =>
            {
                var account = uow.Accounts.Get(username);
                return account == null || account.IsLocked ? null : ToSignedIn(account, uow);
            });
        }

        public ProfileDto GetProfile(string username)
        {
            return Query(uow =>
            {
                var a = uow.Accounts.Get(username);
                return a == null ? null : new ProfileDto
                {
                    Username = a.Username, FullName = a.FullName, Email = a.Email, Phone = a.Phone,
                    Address = a.Address, IsAdmin = a.IsAdmin, CreatedAt = a.CreatedAt
                };
            });
        }

        public Result<SignedInUser> UpdateProfile(string username, string fullName, string email, string phone, string address)
        {
            try
            {
                return Run(uow =>
                {
                    var account = uow.Accounts.Get(username);
                    if (account == null) return Result.Fail<SignedInUser>("Không tìm thấy tài khoản.");

                    account.UpdateProfile(fullName, email, phone, address);
                    if (uow.Accounts.EmailTaken(account.Email, account.Username))
                        return Result.Fail<SignedInUser>("Email này đã thuộc tài khoản khác.");

                    uow.Accounts.Update(account);
                    return Result.Ok(ToSignedIn(account, uow));
                });
            }
            catch (DuplicateKeyException)
            {
                return Result.Fail<SignedInUser>("Email này đã thuộc tài khoản khác.");
            }
        }

        public Result ChangePassword(string username, string currentPassword, string newPassword)
        {
            return Run(uow =>
            {
                var account = uow.Accounts.Get(username);
                if (account == null) return Result.Fail("Không tìm thấy tài khoản.");
                if (!_hasher.Verify(currentPassword ?? "", account.PasswordHash))
                    return Result.Fail("Mật khẩu hiện tại không đúng.");
                Account.EnsureValidPassword(newPassword);
                DomainException.When(newPassword == currentPassword, "Mật khẩu mới phải khác mật khẩu hiện tại.");

                account.ChangePasswordHash(_hasher.Hash(newPassword));
                uow.Accounts.Update(account);
                return Result.Ok();
            });
        }

        private static SignedInUser ToSignedIn(Account a, IUnitOfWork uow)
        {
            var menus = a.IsAdmin
                ? new System.Collections.Generic.List<string>(uow.AdminMenus.GetAllowedCodes(a.Username))
                : new System.Collections.Generic.List<string>();
            return new SignedInUser { Username = a.Username, FullName = a.FullName, IsAdmin = a.IsAdmin, AllowedMenus = menus };
        }
    }
}
