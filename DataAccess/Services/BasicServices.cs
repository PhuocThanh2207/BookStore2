using System;
using System.Security.Cryptography;
using System.Text;
using BookStore.Application.Abstractions.Services;

namespace DataAccess.Services
{
    /// <summary>IClock that: gio cua may chu.</summary>
    public class SystemClock : IClock
    {
        public DateTime Now => DateTime.Now;
    }

    /// <summary>
    /// Bam MD5 theo giao trinh (Chuong 7): 32 ky tu hex chu hoa,
    /// trung voi HASHBYTES('MD5', ...) trong BOOKSTORE.sql.
    /// </summary>
    public class Md5PasswordHasher : IPasswordHasher
    {
        public string Hash(string password)
        {
            using (var md5 = MD5.Create())
            {
                var bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(password ?? ""));
                var sb = new StringBuilder(32);
                foreach (var b in bytes) sb.Append(b.ToString("X2"));
                return sb.ToString();
            }
        }

        public bool Verify(string password, string hash) =>
            string.Equals(Hash(password), hash, StringComparison.OrdinalIgnoreCase);
    }
}
