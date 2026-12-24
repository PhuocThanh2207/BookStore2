using System;
using BookStore.Application.Abstractions.Persistence;
using BookStore.Application.Abstractions.Services;
using BookStore.Application.Common;
using BookStore.Application.Features.Notifications;
using BookStore.Domain.Entities;

namespace BookStore.Application.Features.Accounts
{
    /// <summary>
    /// Quen mat khau qua email (R7):
    ///  1. RequestCode(email): email co that -> tao OTP 6 so, luu ban bam, gui mail. Email khong co -> KHONG gui
    ///     nhung van tra cung 1 thong bao (khong lo tai khoan nao co that).
    ///  2. Reset(email, otp, mat khau moi): OTP dung + con han 10 phut + chua dung -> doi mat khau.
    ///     Sai 5 lan thi ma bi huy.
    /// </summary>
    public class PasswordResetUseCases : UseCaseBase
    {
        public const string SentMessage =
            "Nếu email này đã đăng ký, mã xác nhận 6 số vừa được gửi tới hộp thư. Mã có hiệu lực 10 phút.";
        private const string BadCode = "Mã xác nhận không đúng hoặc đã hết hạn.";
        private const int MaxRequestsPerHour = 5;

        private readonly IEmailSender _email;
        private readonly IOtpService _otp;
        private readonly IPasswordHasher _hasher;
        private readonly IClock _clock;
        private readonly IAppLog _log;
        private readonly ISiteLinks _links;

        public PasswordResetUseCases(IUnitOfWorkFactory uowFactory, IEmailSender email, IOtpService otp,
                                     IPasswordHasher hasher, IClock clock, IAppLog log, ISiteLinks links) : base(uowFactory)
        {
            _email = email; _otp = otp; _hasher = hasher; _clock = clock; _log = log; _links = links;
        }

        /// <summary>Luon tra cung 1 thong bao thanh cong (tru khi email sai dinh dang).</summary>
        public Result<string> RequestCode(string email)
        {
            var e = Account.NormalizeEmail(email);
            if (e.Length == 0 || e.Length > 100 || !e.Contains("@")) return Result.Fail<string>("Email không hợp lệ.");

            string code = _otp.NewCode();
            var created = RunWithRetry(uow =>
            {
                var account = uow.Accounts.GetByEmail(e);
                if (account == null || account.IsLocked) return Result.Ok<Account>(null);
                // Chong spam: toi da 5 ma / gio cho 1 tai khoan
                if (uow.PasswordResets.CountSince(account.Username, _clock.Now.AddHours(-1)) >= MaxRequestsPerHour)
                    return Result.Ok<Account>(null);

                long id = uow.PasswordResets.NextId();
                uow.PasswordResets.Add(PasswordReset.Create(id, account.Username, _otp.Hash(code, Salt(id, account.Username)), _clock.Now));
                return Result.Ok(account);
            });

            if (created.IsSuccess && created.Value != null)
            {
                try
                {
                    _email.Send(new EmailMessage
                    {
                        To = created.Value.Email,
                        Subject = "Mã đặt lại mật khẩu Nhà Sách SGK: " + code,
                        HtmlBody = EmailTemplates.OtpEmail(created.Value.FullName, code, PasswordReset.ValidMinutes,
                                                           _links.Absolute("ResetPassword.aspx?email=" + Uri.EscapeDataString(e)))
                    });
                }
                catch (Exception ex)
                {
                    // Van tra thong bao chung de khong lo email co that; loi ghi vao nhat ky
                    _log.Error("Gửi email OTP cho " + created.Value.Username + " thất bại", ex);
                }
            }
            return Result.Ok(SentMessage);
        }

        /// <summary>Doi mat khau bang OTP. Lan nhap sai cung duoc luu (tang so lan thu).</summary>
        public Result Reset(string email, string code, string newPassword)
        {
            try
            {
                Account.EnsureValidPassword(newPassword);
            }
            catch (BookStore.Domain.Common.DomainException ex)
            {
                return Result.Fail(ex.Message);
            }

            // Run chi Commit khi Result thanh cong -> boc ket qua kiem tra trong 1 Result thanh cong
            // de so lan nhap sai van duoc luu, roi moi doi thanh loi cho trang.
            var outcome = RunWithRetry(uow =>
            {
                var account = uow.Accounts.GetByEmail(email);
                var reset = (account == null || account.IsLocked) ? null : uow.PasswordResets.GetLatest(account.Username);
                if (reset == null) return Result.Ok(Tuple.Create(OtpCheck.Wrong, -1));

                var check = reset.Check(hash => _otp.Hash(code, Salt(reset.Id, reset.Username)) == hash, _clock.Now);
                uow.PasswordResets.Update(reset);
                if (check == OtpCheck.Ok)
                {
                    account.ChangePasswordHash(_hasher.Hash(newPassword));
                    uow.Accounts.Update(account);
                }
                return Result.Ok(Tuple.Create(check, reset.AttemptsLeft));
            });

            if (!outcome.IsSuccess) return Result.Fail(outcome.Error);
            switch (outcome.Value.Item1)
            {
                case OtpCheck.Ok: return Result.Ok();
                case OtpCheck.Wrong:
                    return Result.Fail(outcome.Value.Item2 < 0 ? BadCode
                        : "Mã xác nhận không đúng. Bạn còn " + outcome.Value.Item2 + " lần thử.");
                case OtpCheck.Expired: return Result.Fail("Mã xác nhận đã hết hạn (quá 10 phút). Bạn yêu cầu mã mới nhé.");
                case OtpCheck.TooMany: return Result.Fail("Bạn nhập sai quá nhiều lần nên mã đã bị hủy. Bạn yêu cầu mã mới nhé.");
                default: return Result.Fail(BadCode);
            }
        }

        private static string Salt(long id, string username) => id + ":" + username;
    }
}
