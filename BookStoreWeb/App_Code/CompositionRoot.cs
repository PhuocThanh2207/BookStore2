using System;
using System.Configuration;
using System.Web.Hosting;
using BookStore.Application.Abstractions.Persistence;
using BookStore.Application.Abstractions.Services;
using BookStore.Application.Features.Accounts;
using BookStore.Application.Features.Admin;
using BookStore.Application.Features.Carts;
using BookStore.Application.Features.Catalog;
using BookStore.Application.Features.Chat;
using BookStore.Application.Features.Orders;
using BookStore.Application.Features.Payments;
using BookStore.Application.Features.Reviews;
using BookStore.Application.Features.Wishlist;
using DataAccess.Persistence;
using DataAccess.Services;

/// <summary>
/// COMPOSITION ROOT: noi duy nhat trong BookStoreWeb duoc dung namespace DataAccess.
/// Tao cac Adapter (hien thuc Port) roi tiem vao Use Case. Goi 1 lan o Global.asax.
/// Trang .aspx va API controller chi dung: CompositionRoot.Catalog.GetNewBooks(8) ...
/// </summary>
public static class CompositionRoot
{
    // ----- Use Case (them dan theo lich) -----
    public static CatalogUseCases Catalog { get; private set; }
    public static AccountUseCases Accounts { get; private set; }
    public static CartUseCases Cart { get; private set; }
    public static OrderUseCases Orders { get; private set; }
    public static OrderEmails OrderEmails { get; private set; }
    public static PasswordResetUseCases PasswordReset { get; private set; }
    public static PaymentUseCases Payments { get; private set; }

    // ----- Quan tri (ngay 8) -----
    public static CategoryAdminUseCases CategoryAdmin { get; private set; }
    public static BookAdminUseCases BookAdmin { get; private set; }
    public static OrderAdminUseCases OrderAdmin { get; private set; }
    public static AccountAdminUseCases AccountAdmin { get; private set; }
    public static ReviewUseCases Reviews { get; private set; }
    public static ReportUseCases Reports { get; private set; }
    public static AuditLogUseCases AuditLogs { get; private set; }
    public static WishlistUseCases Wishlist { get; private set; }

    // ----- Chat (ngay 12) -----
    public static ChatUseCases Chat { get; private set; }
    public static ChatBotUseCases ChatBot { get; private set; }

    /// <summary>true = VNPay sandbox that; false = trang gia lap VnPaySimulator.aspx (chua co khoa).</summary>
    public static bool RealVnPay { get; private set; }
    private static VnPayGateway _vnPay;

    /// <summary>true = gui Gmail that; false = ghi file .eml vao App_Data/Mail (chua co Secrets.config).</summary>
    public static bool RealEmail { get; private set; }

    // ----- Dich vu dung chung -----
    public static IClock Clock { get; private set; }
    public static IPasswordHasher PasswordHasher { get; private set; }

    public static void Build()
    {
        string connectionString = ConfigurationManager
            .ConnectionStrings[BookStoreDataContext.ConnectionName].ConnectionString;

        IUnitOfWorkFactory uow = new LinqUnitOfWorkFactory(connectionString);
        Clock = new SystemClock();
        PasswordHasher = new Md5PasswordHasher();

        Catalog = new CatalogUseCases(uow);
        Accounts = new AccountUseCases(uow, PasswordHasher, Clock);

        // Adapter Session doc HttpContext.Current nen dung chung 1 the hien cho moi request
        Cart = new CartUseCases(uow, new SessionCartStore(), new SessionCurrentUser(), Clock);
        // ----- Email (ngay 6): co Secrets.config hop le thi gui Gmail, khong thi ghi file de thu -----
        var cfg = ConfigurationManager.AppSettings;
        string smtpUser = cfg["Smtp:User"], smtpPass = cfg["Smtp:Password"];
        RealEmail = !string.IsNullOrWhiteSpace(smtpUser) && !string.IsNullOrWhiteSpace(smtpPass)
                    && !smtpUser.StartsWith("ten-ban", StringComparison.OrdinalIgnoreCase);
        string from = string.IsNullOrWhiteSpace(cfg["Smtp:From"]) ? "Nhà Sách SGK <no-reply@sgk.local>" : cfg["Smtp:From"];
        IEmailSender email = RealEmail
            ? (IEmailSender)new SmtpEmailSender(cfg["Smtp:Host"] ?? "smtp.gmail.com", ParseInt(cfg["Smtp:Port"], 587), smtpUser, smtpPass, from)
            : new PickupDirectoryEmailSender(HostingEnvironment.MapPath("~/App_Data/Mail"), from);
        IAppLog log = new FileAppLog(HostingEnvironment.MapPath("~/App_Data/Logs"));
        ISiteLinks links = new SiteLinks(cfg["Site:Url"]);

        OrderEmails = new OrderEmails(uow, email, log, links);
        Orders = new OrderUseCases(uow, new SessionCurrentUser(), Clock, OrderEmails);
        PasswordReset = new PasswordResetUseCases(uow, email, new Sha256OtpService(), PasswordHasher, Clock, log, links);

        // ----- VNPay (ngay 7): co TmnCode + HashSecret thi dung sandbox that, khong thi gia lap tren may -----
        string tmn = cfg["VnPay:TmnCode"], secret = cfg["VnPay:HashSecret"];
        RealVnPay = !string.IsNullOrWhiteSpace(tmn) && !string.IsNullOrWhiteSpace(secret);
        _vnPay = RealVnPay
            ? new VnPayGateway(tmn, secret, cfg["VnPay:Url"] ?? "https://sandbox.vnpayment.vn/paymentv2/vpcpay.html")
            : new VnPayGateway("DEMOSGK1", NewDemoSecret(),
                               System.Web.HttpRuntime.AppDomainAppVirtualPath.TrimEnd('/') + "/VnPaySimulator.aspx");
        // ----- SePay: co token thi tu xac nhan tien chuyen khoan QR, khong thi cua hang bam tay -----
        string sepay = cfg["SePay:Token"];
        IBankTransactionFeed bank = string.IsNullOrWhiteSpace(sepay)
            ? null : new SePayTransactionFeed(cfg["SePay:Url"], sepay, cfg["Bank:AccountNo"]);
        Payments = new PaymentUseCases(uow, _vnPay, new SessionCurrentUser(), Clock, links, OrderEmails, bank, log);

        CategoryAdmin = new CategoryAdminUseCases(uow, new SessionCurrentUser(), Clock);
        BookAdmin = new BookAdminUseCases(uow, new SessionCurrentUser(),
                                          new FileImageStorage(HostingEnvironment.MapPath("~/uploads/iconpages")), Clock);
        OrderAdmin = new OrderAdminUseCases(uow, new SessionCurrentUser(), OrderEmails, Clock);
        AccountAdmin = new AccountAdminUseCases(uow, new SessionCurrentUser(), Clock, PasswordHasher);
        Reviews = new ReviewUseCases(uow, new SessionCurrentUser(), Clock);
        Reports = new ReportUseCases(uow, new SessionCurrentUser(), Clock);
        AuditLogs = new AuditLogUseCases(uow, new SessionCurrentUser());
        Wishlist = new WishlistUseCases(uow, new SessionCurrentUser(), Clock);
        Chat = new ChatUseCases(uow, new SessionCurrentUser(), Clock);
        ChatBot = new ChatBotUseCases(uow);
    }

    private static int ParseInt(string s, int fallback)
    {
        int v;
        return int.TryParse(s, out v) ? v : fallback;
    }

    /// <summary>
    /// CHI cho trang gia lap: ky ket qua thanh toan bang khoa thu (tao ngau nhien moi lan chay web).
    /// Khi da cau hinh VNPay that thi tra null (trang gia lap tu tat).
    /// </summary>
    public static string SignSimulatedVnPayResult(System.Collections.Generic.IDictionary<string, string> result)
    {
        return RealVnPay ? null : _vnPay.SignCallbackForSimulator(result);
    }

    /// <summary>CHI cho trang gia lap: kiem chu ky cua link thanh toan do web tao ra.</summary>
    public static bool VerifySimulatedVnPayRequest(System.Collections.Generic.IDictionary<string, string> query)
    {
        return !RealVnPay && _vnPay.ParseCallback(query).SignatureValid;
    }

    private static string NewDemoSecret()
    {
        var bytes = new byte[32];
        using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create()) rng.GetBytes(bytes);
        return Convert.ToBase64String(bytes);
    }
}
