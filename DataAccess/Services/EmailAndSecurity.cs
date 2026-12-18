using System;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using BookStore.Application.Abstractions.Services;

namespace DataAccess.Services
{
    /// <summary>
    /// Gui email qua Gmail SMTP (cong 587, STARTTLS). Can "mat khau ung dung" 16 ky tu,
    /// doc tu Secrets.config (khong nop kem do an).
    /// </summary>
    public class SmtpEmailSender : IEmailSender
    {
        private readonly string _host, _user, _password, _from;
        private readonly int _port;

        public SmtpEmailSender(string host, int port, string user, string password, string from)
        {
            _host = host; _port = port; _user = user; _password = password; _from = from;
        }

        public void Send(EmailMessage message)
        {
            using (var mail = Build(_from, message))
            using (var client = new SmtpClient(_host, _port))
            {
                client.EnableSsl = true;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.UseDefaultCredentials = false;
                client.Credentials = new NetworkCredential(_user, _password);
                client.Timeout = 15000;
                client.Send(mail);
            }
        }

        internal static MailMessage Build(string from, EmailMessage m)
        {
            var mail = new MailMessage
            {
                From = new MailAddress(ParseAddress(from, out var name), name, Encoding.UTF8),
                Subject = m.Subject,
                SubjectEncoding = Encoding.UTF8,
                Body = m.HtmlBody,
                BodyEncoding = Encoding.UTF8,
                IsBodyHtml = true
            };
            mail.To.Add(m.To);
            return mail;
        }

        /// <summary>"Nha Sach SGK &lt;a@b.c&gt;" -> dia chi a@b.c, ten "Nha Sach SGK".</summary>
        private static string ParseAddress(string from, out string displayName)
        {
            displayName = null;
            int lt = from.IndexOf('<'), gt = from.IndexOf('>');
            if (lt < 0 || gt < lt) return from.Trim();
            displayName = from.Substring(0, lt).Trim();
            return from.Substring(lt + 1, gt - lt - 1).Trim();
        }
    }

    /// <summary>
    /// Khi chua cau hinh Gmail: khong gui that ma ghi moi email thanh file .eml trong thu muc
    /// (vd. App_Data/Mail - IIS khong cho tai thu muc nay). Mo file .eml bang Outlook / trinh duyet de xem.
    /// </summary>
    public class PickupDirectoryEmailSender : IEmailSender
    {
        private readonly string _directory, _from;

        public PickupDirectoryEmailSender(string directory, string from)
        {
            _directory = directory;
            _from = from;
        }

        public void Send(EmailMessage message)
        {
            Directory.CreateDirectory(_directory);
            using (var mail = SmtpEmailSender.Build(_from, message))
            using (var client = new SmtpClient())
            {
                client.DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory;
                client.PickupDirectoryLocation = _directory;
                client.Send(mail);
            }
        }
    }

    /// <summary>OTP 6 so tu RandomNumberGenerator; bam SHA-256 kem salt (ma yeu cau + ten dang nhap).</summary>
    public class Sha256OtpService : IOtpService
    {
        public string NewCode()
        {
            var bytes = new byte[4];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(bytes);
            uint n = BitConverter.ToUInt32(bytes, 0) % 1000000;
            return n.ToString("000000");
        }

        public string Hash(string code, string salt)
        {
            using (var sha = SHA256.Create())
            {
                var hash = sha.ComputeHash(Encoding.UTF8.GetBytes(salt + ":" + (code ?? "").Trim()));
                var sb = new StringBuilder(64);
                foreach (var b in hash) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }

    /// <summary>Ghi loi vao file nhat ky theo ngay (vd. App_Data/Logs/2026-12-14.log).</summary>
    public class FileAppLog : IAppLog
    {
        private static readonly object Gate = new object();
        private readonly string _directory;

        public FileAppLog(string directory)
        {
            _directory = directory;
        }

        public void Error(string message, Exception ex)
        {
            try
            {
                lock (Gate)
                {
                    Directory.CreateDirectory(_directory);
                    File.AppendAllText(Path.Combine(_directory, DateTime.Now.ToString("yyyy-MM-dd") + ".log"),
                        DateTime.Now.ToString("HH:mm:ss") + " LOI " + message + Environment.NewLine + ex + Environment.NewLine + Environment.NewLine,
                        Encoding.UTF8);
                }
            }
            catch
            {
                // Ghi nhat ky that bai thi bo qua: khong duoc lam hong trang cua khach
            }
        }
    }
}
