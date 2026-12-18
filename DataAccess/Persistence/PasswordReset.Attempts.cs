namespace DataAccess.Persistence
{
    /// <summary>
    /// Cot PasswordResets.Attempts (them o ngay 6, sau khi da sinh BookStore.designer.cs).
    /// Khai bao o file partial rieng de khong sua tay file sinh tu dong.
    /// Neu chay lai SqlMetal (da co cot nay) thi XOA file nay de khoi trung.
    /// </summary>
    public partial class PasswordReset
    {
        private byte _Attempts;

        [global::System.Data.Linq.Mapping.ColumnAttribute(Storage = "_Attempts", DbType = "TinyInt NOT NULL")]
        public byte Attempts
        {
            get { return _Attempts; }
            set
            {
                if (_Attempts == value) return;
                SendPropertyChanging();     // bao cho LINQ to SQL biet dong da doi
                _Attempts = value;
                SendPropertyChanged("Attempts");
            }
        }
    }
}
