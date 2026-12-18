using System.Configuration;

namespace DataAccess.Persistence
{
    /// <summary>
    /// Bo sung ham khoi tao cho DataContext do SqlMetal / designer sinh ra (Chuong 3.2):
    /// khong tham so -> doc chuoi ket noi "BOOKSTOREConnectionString" trong Web.config.
    /// </summary>
    public partial class BookStoreDataContext
    {
        public const string ConnectionName = "BOOKSTOREConnectionString";

        public BookStoreDataContext()
            : base(ConfigurationManager.ConnectionStrings[ConnectionName].ConnectionString, mappingSource)
        {
            OnCreated();
        }
    }
}
