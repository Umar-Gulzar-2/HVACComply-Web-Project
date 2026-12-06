using System.Data.Common;

namespace HvacComply.Web.Data;

public interface IDbConnectionFactory
{
    DbConnection CreateConnection();
}
