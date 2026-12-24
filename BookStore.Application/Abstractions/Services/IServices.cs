using System;

namespace BookStore.Application.Abstractions.Services
{
    /// <summary>PORT: dong ho he thong (de Use Case khong goi DateTime.Now truc tiep).</summary>
    public interface IClock
    {
        DateTime Now { get; }
    }

    /// <summary>PORT: bam mat khau. Hien thuc: Md5PasswordHasher (theo giao trinh).</summary>
    public interface IPasswordHasher
    {
        string Hash(string password);
        bool Verify(string password, string hash);
    }

    /// <summary>
    /// PORT: nguoi dang dung trang (doc tu Session o tang web).
    /// Hien thuc: BookStoreWeb/App_Code/Security/SessionCurrentUser.
    /// </summary>
    public interface ICurrentUser
    {
        bool IsAuthenticated { get; }
        string Username { get; }
        string FullName { get; }
        bool IsAdmin { get; }
        System.Collections.Generic.IReadOnlyCollection<string> AllowedMenus { get; }
        bool HasMenu(string menuCode);
    }

    /// <summary>
    /// PORT: gio hang cua khach vang lai (chua dang nhap) - luu trong Session.
    /// Hien thuc: BookStoreWeb/App_Code/Security/SessionCartStore.
    /// </summary>
    public interface ICartStore
    {
        BookStore.Domain.Entities.Cart Load();
        void Save(BookStore.Domain.Entities.Cart cart);
        void Clear();
    }

    /// <summary>1 email HTML.</summary>
    public class EmailMessage
    {
        public string To { get; set; }
        public string Subject { get; set; }
        public string HtmlBody { get; set; }
    }

    /// <summary>
    /// PORT: gui email. Hien thuc: SmtpEmailSender (Gmail) hoac PickupDirectoryEmailSender
    /// (ghi file .eml vao App_Data/Mail khi chua cau hinh Gmail - de thu tren may).
    /// Loi thi nem Exception; Use Case tu quyet bat loi hay khong.
    /// </summary>
    public interface IEmailSender
    {
        void Send(EmailMessage message);
    }

    /// <summary>PORT: sinh ma OTP ngau nhien an toan va bam ma (khong luu ma that).</summary>
    public interface IOtpService
    {
        /// <summary>6 chu so, tu bo sinh so ngau nhien mat ma.</summary>
        string NewCode();
        string Hash(string code, string salt);
    }

    /// <summary>PORT: ghi nhat ky loi (vd. gui email that bai) ma khong lam hong trang.</summary>
    public interface IAppLog
    {
        void Error(string message, Exception ex);
    }

    /// <summary>PORT: doi duong dan trong web thanh link day du de dat trong email.</summary>
    public interface ISiteLinks
    {
        /// <summary>"OrderDetail.aspx?id=5" -> "http://localhost:8086/OrderDetail.aspx?id=5"</summary>
        string Absolute(string relativePath);
    }

    /// <summary>Thong tin tao link thanh toan.</summary>
    public class PaymentRequest
    {
        public string TxnRef { get; set; }
        public decimal Amount { get; set; }          // VND
        public string OrderInfo { get; set; }
        public string ReturnUrl { get; set; }
        public string ClientIp { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>Ket qua cong thanh toan gui ve (trang tra ve hoac IPN), da kiem chu ky.</summary>
    public class PaymentCallback
    {
        public bool SignatureValid { get; set; }
        public string TxnRef { get; set; }
        public decimal Amount { get; set; }          // VND (da chia 100)
        public string ResponseCode { get; set; }
        public string TransactionStatus { get; set; }
        public string BankCode { get; set; }
        public string TransactionNo { get; set; }
        public DateTime? PayDate { get; set; }
        public string RawData { get; set; }

        /// <summary>VNPay: ResponseCode = 00 va TransactionStatus = 00.</summary>
        public bool IsSuccess => ResponseCode == "00" && TransactionStatus == "00";
    }

    /// <summary>
    /// PORT: cong thanh toan online. Hien thuc: DataAccess.Services.VnPayGateway (HMAC-SHA512).
    /// </summary>
    public interface IPaymentGateway
    {
        string CreatePaymentUrl(PaymentRequest request);

        /// <summary>Doc tham so VNPay gui ve va kiem chu ky (khong nem loi khi sai chu ky).</summary>
        PaymentCallback ParseCallback(System.Collections.Generic.IDictionary<string, string> query);
    }

    /// <summary>1 giao dich TIEN VAO tai khoan ngan hang cua cua hang.</summary>
    public class BankTransaction
    {
        public string Id { get; set; }
        public decimal Amount { get; set; }          // VND
        public string Content { get; set; }
        public string BankCode { get; set; }
        public DateTime Time { get; set; }
    }

    /// <summary>
    /// PORT: doc giao dich moi cua tai khoan ngan hang. Hien thuc: DataAccess.Services.SePayTransactionFeed.
    /// Loi mang / sai token thi nem Exception.
    /// </summary>
    public interface IBankTransactionFeed
    {
        System.Collections.Generic.IReadOnlyList<BankTransaction> RecentIncoming();
    }

    /// <summary>File anh nguoi dung tai len (chua kiem tra).</summary>
    public class ImageUpload
    {
        public System.IO.Stream Content { get; set; }
        public string FileName { get; set; }
        public long Length { get; set; }
    }

    /// <summary>
    /// PORT: luu anh bia (R15). Hien thuc: FileImageStorage (thu muc uploads/iconpages).
    /// Chi nhan jpg / png / gif, toi da 2 MB, kiem ca noi dung file (khong chi duoi file).
    /// </summary>
    public interface IImageStorage
    {
        /// <summary>Tra ve ten file da luu, hoac loi tieng Viet neu file khong hop le.</summary>
        BookStore.Application.Common.Result<string> Save(ImageUpload upload);
        void Delete(string fileName);
    }

    // Cac Port con lai them dan theo lich:
    //   Ngay 6: IEmailSender      Ngay 7: IPaymentGateway
    //   Ngay 8: IImageStorage
}
