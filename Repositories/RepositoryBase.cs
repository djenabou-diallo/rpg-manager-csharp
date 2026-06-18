using System.Configuration;
using System.Data.SqlClient;

namespace TP1_LSDA.Repositories
{
    public abstract class RepositoryBase<T> : IRepository<T>
    {
        protected readonly string connectionString;

        public RepositoryBase()
        {
            connectionString = ConfigurationManager
                .ConnectionStrings["DefaultConnection"]
                .ConnectionString;
        }

        protected SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public abstract System.Collections.Generic.IEnumerable<T> GetAll();
        public abstract System.Data.DataTable GetDataTable();
        public abstract void SaveChanges(System.Data.DataTable table);
    }
}