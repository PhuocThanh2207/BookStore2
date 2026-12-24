using System;
using System.Data.Linq;
using System.Data.Linq.Mapping;

namespace DataAccess.Persistence
{
    /// <summary>
    /// Anh xa LINQ to SQL bo sung cho cac cot & bang moi:
    ///  - Orders.CancelReason
    ///  - Reviews.IsHidden, AdminReply, RepliedAt
    ///  - Wishlists, AuditLogs
    /// Khai bao partial rieng de khong sua tay BookStore.designer.cs.
    /// </summary>
    public partial class BookStoreDataContext
    {
        public Table<WishlistRow> Wishlists => GetTable<WishlistRow>();
        public Table<AuditLogRow> AuditLogs => GetTable<AuditLogRow>();
    }

    public partial class Order
    {
        private string _CancelReason;

        [Column(Storage = "_CancelReason", DbType = "NVarChar(300)")]
        public string CancelReason
        {
            get { return _CancelReason; }
            set
            {
                if (_CancelReason == value) return;
                SendPropertyChanging();
                _CancelReason = value;
                SendPropertyChanged("CancelReason");
            }
        }
    }

    public partial class Review
    {
        private bool _IsHidden;
        private string _AdminReply;
        private DateTime? _RepliedAt;

        [Column(Storage = "_IsHidden", DbType = "Bit NOT NULL")]
        public bool IsHidden
        {
            get { return _IsHidden; }
            set
            {
                if (_IsHidden == value) return;
                SendPropertyChanging();
                _IsHidden = value;
                SendPropertyChanged("IsHidden");
            }
        }

        [Column(Storage = "_AdminReply", DbType = "NVarChar(500)")]
        public string AdminReply
        {
            get { return _AdminReply; }
            set
            {
                if (_AdminReply == value) return;
                SendPropertyChanging();
                _AdminReply = value;
                SendPropertyChanged("AdminReply");
            }
        }

        [Column(Storage = "_RepliedAt", DbType = "SmallDateTime")]
        public DateTime? RepliedAt
        {
            get { return _RepliedAt; }
            set
            {
                if (_RepliedAt == value) return;
                SendPropertyChanging();
                _RepliedAt = value;
                SendPropertyChanged("RepliedAt");
            }
        }
    }

    [Table(Name = "dbo.Wishlists")]
    public class WishlistRow
    {
        [Column(IsPrimaryKey = true, CanBeNull = false)]
        public string Username { get; set; }

        [Column(IsPrimaryKey = true, CanBeNull = false)]
        public long ID_P { get; set; }

        [Column(CanBeNull = false)]
        public DateTime CreaDate { get; set; }
    }

    [Table(Name = "dbo.AuditLogs")]
    public class AuditLogRow
    {
        [Column(IsPrimaryKey = true, CanBeNull = false)]
        public long ID_AL { get; set; }

        [Column(CanBeNull = false)]
        public string Username { get; set; }

        [Column(CanBeNull = false)]
        public string Action { get; set; }

        [Column(CanBeNull = true)]
        public string Target { get; set; }

        [Column(CanBeNull = true)]
        public string Detail { get; set; }

        [Column(CanBeNull = false)]
        public DateTime CreaDate { get; set; }
    }
}
