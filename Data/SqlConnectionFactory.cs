using System.Data.Common;
using Microsoft.Data.SqlClient;

namespace HvacComply.Web.Data;

public sealed class SqlConnectionFactory(IConfiguration configuration) : IDbConnectionFactory
{
    public DbConnection CreateConnection()
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("DefaultConnection is not configured.");
        return new SqlConnection(connectionString);
    }
}
