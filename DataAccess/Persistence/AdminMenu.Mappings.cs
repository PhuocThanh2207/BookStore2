using System;
using System.Data.Linq;
using System.Data.Linq.Mapping;

namespace DataAccess.Persistence
{
    /// <summary>
    /// Anh xa LINQ to SQL cho 2 bang AdminMenus va AccountMenuPermissions.
    /// Tach rieng de khong sua tay file BookStore.designer.cs sinh tu dong.
    /// </summary>
    public partial class BookStoreDataContext
    {
        public Table<AdminMenuRow> AdminMenus => GetTable<AdminMenuRow>();
        public Table<AccountMenuPermissionRow> AccountMenuPermissions => GetTable<AccountMenuPermissionRow>();
    }

    [Table(Name = "dbo.AdminMenus")]
    public class AdminMenuRow
    {
        [Column(IsPrimaryKey = true, CanBeNull = false)]
        public string Code { get; set; }

        [Column(CanBeNull = false)]
        public string Title { get; set; }

        [Column(CanBeNull = false)]
        public string Url { get; set; }

        [Column(CanBeNull = false)]
        public string Icon { get; set; }

        [Column(CanBeNull = true)]
        public string Description { get; set; }

        [Column(CanBeNull = false)]
        public int SortOrder { get; set; }
    }

    [Table(Name = "dbo.AccountMenuPermissions")]
    public class AccountMenuPermissionRow
    {
        [Column(IsPrimaryKey = true, CanBeNull = false)]
        public string Username { get; set; }

        [Column(IsPrimaryKey = true, CanBeNull = false)]
        public string MenuCode { get; set; }

        [Column(CanBeNull = false)]
        public DateTime GrantedAt { get; set; }

        [Column(CanBeNull = true)]
        public string GrantedBy { get; set; }
    }
}
