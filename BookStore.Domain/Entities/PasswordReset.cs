using System;
using BookStore.Domain.Common;

namespace BookStore.Domain.Entities
{
    /// <summary>Ket qua kiem tra 1 ma OTP.</summary>
    public enum OtpCheck
    {
        Ok,
        Wrong,       // sai ma, con luot thu
        Expired,     // qua 10 phut
        Used,        // da dung roi
        TooMany      // sai qua nhieu lan -> ma bi huy
    }

    /// <summary>
    /// Ma OTP dat lai mat khau (bang PasswordResets). Luat (R7):
    /// 6 so, het han sau 10 phut, dung 1 lan, sai 5 lan thi huy ma.
    /// Chi luu ban bam cua ma, khong luu ma that.
    /// </summary>
    public class PasswordReset
    {
        public const int ValidMinutes = 10;
        public const int MaxAttempts = 5;

        public long Id { get; private set; }
        public string Username { get; private set; }
        public string OtpHash { get; private set; }
        public DateTime ExpireAt { get; private set; }
        public bool Used { get; private set; }
        public int Attempts { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public int AttemptsLeft => Math.Max(0, MaxAttempts - Attempts);

        public PasswordReset(long id, string username, string otpHash, DateTime expireAt, bool used, int attempts, DateTime createdAt)
        {
            Id = id;
            Username = username;
            OtpHash = otpHash;
            ExpireAt = expireAt;
            Used = used;
            Attempts = attempts;
            CreatedAt = createdAt;
        }

        public static PasswordReset Create(long id, string username, string otpHash, DateTime now)
        {
            DomainException.When(id <= 0, "Mã yêu cầu không hợp lệ.");
            DomainException.When(string.IsNullOrEmpty(otpHash), "Thiếu mã OTP.");
            return new PasswordReset(id, username, otpHash, now.AddMinutes(ValidMinutes), false, 0, now);
        }

        /// <summary>
        /// Kiem tra ma (matches: so ma nguoi dung nhap voi OtpHash).
        /// Sai thi tang so lan; dung thi danh dau da dung (chi dung duoc 1 lan).
        /// </summary>
        public OtpCheck Check(Func<string, bool> matches, DateTime now)
        {
            if (Used) return Attempts >= MaxAttempts ? OtpCheck.TooMany : OtpCheck.Used;
            if (now > ExpireAt) return OtpCheck.Expired;
            if (!matches(OtpHash))
            {
                Attempts++;
                if (Attempts >= MaxAttempts) { Used = true; return OtpCheck.TooMany; }
                return OtpCheck.Wrong;
            }
            Used = true;
            return OtpCheck.Ok;
        }
    }
}
