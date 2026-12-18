using System;
using System.Text.RegularExpressions;
using BookStore.Domain.Common;
using BookStore.Domain.Enums;

namespace BookStore.Domain.Entities
{
    /// <summary>
    /// Tai khoan (bang Accounts). Giu luat: ten dang nhap hop le, email hop le,
    /// mat khau chi luu dang da bam (Entity khong biet thuat toan bam).
    /// </summary>
    public class Account
    {
        public const int PasswordMinLength = 6;
        public const int PasswordMaxLength = 50;

        private static readonly Regex UsernamePattern = new Regex(@"^[a-z0-9_.]{3,50}$");
        private static readonly Regex EmailPattern = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        private static readonly Regex PhonePattern = new Regex(@"^0\d{9,10}$");

        public string Username { get; private set; }
        public string PasswordHash { get; private set; }
        public string FullName { get; private set; }
        public Role Role { get; private set; }
        public string Email { get; private set; }
        public bool IsLocked { get; private set; }
        public string Phone { get; private set; }
        public string Address { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public bool IsAdmin => Role == Role.Admin;

        /// <summary>Dung khi doc tu CSDL.</summary>
        public Account(string username, string passwordHash, string fullName, Role role, string email,
                       bool isLocked, string phone, string address, DateTime createdAt)
        {
            Username = username;
            PasswordHash = passwordHash;
            FullName = fullName;
            Role = role;
            Email = email;
            IsLocked = isLocked;
            Phone = phone;
            Address = address;
            CreatedAt = createdAt;
        }

        /// <summary>Khach tu dang ky: luon la Customer, chua bi khoa.</summary>
        public static Account Register(string username, string passwordHash, string fullName, string email,
                                       string phone, string address, DateTime now)
        {
            var name = NormalizeUsername(username);
            DomainException.When(!UsernamePattern.IsMatch(name),
                "Tên đăng nhập 3–50 ký tự, chỉ gồm chữ không dấu, số, dấu chấm hoặc gạch dưới.");
            DomainException.When(string.IsNullOrEmpty(passwordHash), "Thiếu mật khẩu.");

            var account = new Account(name, passwordHash, null, Role.Customer, null, false, null, null, now);
            account.UpdateProfile(fullName, email, phone, address);
            return account;
        }

        public void UpdateProfile(string fullName, string email, string phone, string address)
        {
            fullName = (fullName ?? "").Trim();
            email = NormalizeEmail(email);
            phone = (phone ?? "").Trim();
            address = (address ?? "").Trim();

            DomainException.When(fullName.Length == 0, "Vui lòng nhập họ tên.");
            DomainException.When(fullName.Length > 100, "Họ tên tối đa 100 ký tự.");
            DomainException.When(email.Length > 100 || !EmailPattern.IsMatch(email), "Email không hợp lệ.");
            DomainException.When(phone.Length > 0 && !PhonePattern.IsMatch(phone), "Số điện thoại gồm 10–11 số, bắt đầu bằng 0.");
            DomainException.When(address.Length > 200, "Địa chỉ tối đa 200 ký tự.");

            FullName = fullName;
            Email = email;
            Phone = phone.Length == 0 ? null : phone;
            Address = address.Length == 0 ? null : address;
        }

        public void ChangePasswordHash(string passwordHash)
        {
            DomainException.When(string.IsNullOrEmpty(passwordHash), "Thiếu mật khẩu.");
            PasswordHash = passwordHash;
        }

        public void Lock() => IsLocked = true;
        public void Unlock() => IsLocked = false;
        public void ChangeRole(Role role) => Role = role;

        /// <summary>Kiem tra do dai mat khau truoc khi bam (Entity chi giu ban da bam).</summary>
        public static void EnsureValidPassword(string password)
        {
            DomainException.When(string.IsNullOrEmpty(password) || password.Length < PasswordMinLength,
                "Mật khẩu phải có ít nhất " + PasswordMinLength + " ký tự.");
            DomainException.When(password.Length > PasswordMaxLength,
                "Mật khẩu tối đa " + PasswordMaxLength + " ký tự.");
        }

        public static string NormalizeUsername(string username) => (username ?? "").Trim().ToLowerInvariant();
        public static string NormalizeEmail(string email) => (email ?? "").Trim().ToLowerInvariant();
    }
}
