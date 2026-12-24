using System.Collections.Generic;
using BookStore.Application.Common;
using BookStore.Domain.Entities;

namespace BookStore.Application.Abstractions.Persistence
{
    /// <summary>PORT: doc / ghi sach (bang PageItems).</summary>
    public interface IBookRepository
    {
        /// <summary>Tra null neu khong co.</summary>
        Book Get(long id);

        /// <summary>Sach dang ban, moi nhat truoc.</summary>
        IReadOnlyList<Book> GetNewest(int take);

        /// <summary>Sach dang ban thuoc cac danh muc cho truoc, moi nhat truoc.</summary>
        IReadOnlyList<Book> GetNewestIn(IReadOnlyCollection<long> categoryIds, int take);

        /// <summary>Sach dang ban, xem nhieu nhat truoc.</summary>
        IReadOnlyList<Book> GetMostViewed(int take);

        /// <summary>Tat ca sach dang ban, theo lop roi ma sach (dung gom bo sach theo lop).</summary>
        IReadOnlyList<Book> GetOnSale();

        /// <summary>Loc sach dang ban theo danh muc / tu khoa, sap xep, lay 1 trang.</summary>
        PagedResult<Book> FindOnSale(BookQuery query);

        long NextId();
        void Add(Book book);
        void Update(Book book);

        // ----- Quan tri (ngay 8): thay ca sach dang an -----

        /// <summary>Loc moi sach (ke ca sach an / lop an) cho trang quan tri.</summary>
        PagedResult<Book> FindForAdmin(AdminBookQuery query);

        /// <summary>So sach (ke ca sach an) cua tung danh muc.</summary>
        IDictionary<long, int> CountByCategory();

        /// <summary>So sach dang ban co ton kho duoi muc canh bao.</summary>
        int CountLowStock(int below);

        /// <summary>Sach da nam trong don hang nao chua (co thi khong xoa duoc, chi an).</summary>
        bool IsOrdered(long bookId);

        /// <summary>Xoa sach va cac dong gio hang chua sach do.</summary>
        void Delete(long bookId);
    }

    /// <summary>PORT: doc / ghi tai khoan (bang Accounts).</summary>
    public interface IAccountRepository
    {
        /// <summary>Tra null neu khong co. Ten dang nhap khong phan biet hoa / thuong.</summary>
        Account Get(string username);

        /// <summary>Tra null neu khong co. Email khong phan biet hoa / thuong.</summary>
        Account GetByEmail(string email);
        bool EmailTaken(string email, string exceptUsername);

        /// <summary>Quan tri: tim theo ten dang nhap / ho ten / email / SDT.</summary>
        PagedResult<Account> Search(string keyword, int skip, int take);
        void Add(Account account);
        void Update(Account account);
    }

    /// <summary>PORT: gio hang cua khach da dang nhap (bang Carts).</summary>
    public interface ICartRepository
    {
        /// <summary>Gio rong neu chua co dong nao.</summary>
        Cart Get(string username);

        /// <summary>Ghi de gio trong CSDL cho khop voi cart (them / sua / xoa dong).</summary>
        void Save(string username, Cart cart, System.DateTime now);
    }

    /// <summary>PORT: don hang (bang Orders + OrderDetails).</summary>
    public interface IOrderRepository
    {
        /// <summary>Don kem cac dong; null neu khong co.</summary>
        Order Get(long id);

        /// <summary>Don cua 1 khach, moi nhat truoc. statuses null = moi trang thai.</summary>
        PagedResult<Order> GetByUser(string username, IReadOnlyCollection<BookStore.Domain.Enums.OrderStatus> statuses, int skip, int take);

        /// <summary>So don cua khach theo tung trang thai (cho cac tab loc).</summary>
        IDictionary<BookStore.Domain.Enums.OrderStatus, int> CountByStatus(string username);

        long NextId();
        void Add(Order order);

        /// <summary>Chi ghi trang thai don va trang thai thanh toan (cac cot khac khong doi sau khi dat).</summary>
        void Update(Order order);

        // ----- Quan tri (ngay 9) -----

        /// <summary>Moi don, moi nhat truoc; loc theo trang thai va tu khoa (ma don / ten / SDT / ten dang nhap).</summary>
        PagedResult<Order> Search(IReadOnlyCollection<BookStore.Domain.Enums.OrderStatus> statuses, string keyword, int skip, int take);

        /// <summary>So don theo trang thai (toan cua hang).</summary>
        IDictionary<BookStore.Domain.Enums.OrderStatus, int> CountAllByStatus();

        /// <summary>So don cua tung tai khoan.</summary>
        IDictionary<string, int> CountByUser();
    }

    /// <summary>PORT: ma OTP dat lai mat khau (bang PasswordResets).</summary>
    public interface IPasswordResetRepository
    {
        /// <summary>Ma moi nhat cua tai khoan, null neu chua co.</summary>
        PasswordReset GetLatest(string username);

        /// <summary>So ma da tao cho tai khoan ke tu thoi diem since (chong spam email).</summary>
        int CountSince(string username, System.DateTime since);

        long NextId();
        void Add(PasswordReset reset);

        /// <summary>Ghi Used va Attempts.</summary>
        void Update(PasswordReset reset);
    }

    /// <summary>PORT: ket qua thanh toan VNPay (bang Payments).</summary>
    public interface IPaymentRepository
    {
        Payment GetByTxnRef(string txnRef);
        long NextId();

        /// <summary>Trung TxnRef -> Commit nem DuplicateKeyException (VNPay goi lai dong thoi).</summary>
        void Add(Payment payment);
    }

    /// <summary>PORT: danh gia don hang (bang Reviews).</summary>
    public interface IReviewRepository
    {
        Review Get(long id);
        Review GetByOrder(long orderId);
        long NextId();

        /// <summary>Trung don (UNIQUE ID_OD) -> Commit nem DuplicateKeyException.</summary>
        void Add(Review review);
        void Update(Review review);

        /// <summary>Diem trung binh va so danh gia (khong tinh danh gia bi an) cua cac don co chua cuon sach nay.</summary>
        System.Tuple<double, int> RatingForBook(long bookId);

        /// <summary>Danh gia moi nhat (co nhan xet, khong bi an) cua cac don co chua cuon sach nay.</summary>
        IReadOnlyList<Review> RecentForBook(long bookId, int take);

        /// <summary>Quan tri: danh sach tat ca danh gia (filter: "", "visible", "hidden", "unreplied").</summary>
        PagedResult<Review> ListAll(string filter, int skip, int take);
    }

    /// <summary>Tom tat 1 cuoc tro chuyen (danh sach ben trai trang quan tri chat).</summary>
    public class ChatThreadRow
    {
        public string Username { get; set; }
        public string LastContent { get; set; }
        public bool LastFromAdmin { get; set; }
        public System.DateTime LastAt { get; set; }
        public int Unread { get; set; }       // tin cua khach nhan vien chua doc
    }

    /// <summary>PORT: tin nhan chat (bang ChatMessages).</summary>
    public interface IChatRepository
    {
        long NextId();
        void Add(ChatMessage message);

        /// <summary>Tin cua 1 cuoc tro chuyen co Id &gt; afterId, cu truoc; toi da take tin moi nhat.</summary>
        IReadOnlyList<ChatMessage> GetThread(string username, long afterId, int take);

        /// <summary>Danh dau da doc: fromAdmin = true -> tin cua nhan vien (khach vua xem); false -> tin cua khach.</summary>
        void MarkRead(string username, bool fromAdmin);

        int CountUnread(string username, bool fromAdmin);
        IReadOnlyList<ChatThreadRow> Threads(int take);
    }

    /// <summary>PORT: doc / ghi danh muc (bang Menus).</summary>
    public interface ICategoryRepository
    {
        Category Get(long id);
        long NextId();
        void Add(Category category);
        void Update(Category category);
        void Delete(long id);

        /// <summary>Tat ca danh muc, sap theo cap hoc roi thu tu (ke ca danh muc an).</summary>
        IReadOnlyList<Category> GetAll();
    }

    /// <summary>PORT: menu quan tri va phan quyen theo tung tai khoan (bang AdminMenus, AccountMenuPermissions).</summary>
    public interface IAdminMenuRepository
    {
        /// <summary>Tat ca menu quan tri, sap theo SortOrder.</summary>
        IReadOnlyList<AdminMenu> GetAll();

        /// <summary>Danh sach ma menu ma tai khoan duoc phep truy cap (chu thuong).</summary>
        IReadOnlyList<string> GetAllowedCodes(string username);

        /// <summary>So luong menu duoc cap cua tung tai khoan.</summary>
        IDictionary<string, int> CountByUser();

        /// <summary>Ghi de danh sach quyen menu cua tai khoan.</summary>
        void ReplaceForUser(string username, IReadOnlyCollection<string> menuCodes, string grantedBy, System.DateTime grantedAt);

        /// <summary>Xoa toan bo quyen menu cua tai khoan (khi bo quyen quan tri).</summary>
        void ClearForUser(string username);
    }

    /// <summary>PORT: danh sach sach yeu thich cua khach hang (bang Wishlists).</summary>
    public interface IWishlistRepository
    {
        IReadOnlyList<long> GetBookIds(string username);
        bool Contains(string username, long bookId);
        int Count(string username);
        void Add(string username, long bookId, System.DateTime now);
        void Remove(string username, long bookId);
    }

    /// <summary>PORT: nhat ky thao tac quan tri (bang AuditLogs).</summary>
    public interface IAuditLogRepository
    {
        long NextId();
        void Add(AuditLog log);
        PagedResult<AuditLog> Search(string keyword, int skip, int take);
    }
}
