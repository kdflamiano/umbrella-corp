using Microsoft.Data.SqlClient;

namespace UmbrellaCorp.Plugins.DataStore.Repositories
{
    public class SqlConnectionRepository
    {
        private readonly string _connectionString;
        public SqlConnectionRepository(string connectionString)
        {
                _connectionString = connectionString;
        }

        public SqlConnection Create()
        {
            return new SqlConnection(_connectionString);
        }

    }
}
