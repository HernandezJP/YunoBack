using System.Data;
using Microsoft.Data.SqlClient;
using Yuno.Utilities.Abstractions;

namespace Yuno.Utilities.Infraestructure
{
    public class DbConnectionFactory : IDbConnectionFactory
    {
        private readonly string _connectionString;

        public DbConnectionFactory(string connectionString)
        {
            _connectionString = connectionString;
        }

        public IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
