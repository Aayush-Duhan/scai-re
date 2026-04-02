using System.Data.Common;
using System.Threading.Tasks;

namespace Snowflake.DataMigrator.Core.Connectors;

public interface IDbConnector
{
	DbConnection CreateConnection();

	Task<DbConnection> OpenConnectionAsync();
}
