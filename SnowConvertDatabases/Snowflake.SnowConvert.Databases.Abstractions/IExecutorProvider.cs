using System.Threading.Tasks;
using Snowflake.DataMigrator.Core.Connectors;
using Snowflake.DataMigrator.Core.DbExecutors;

namespace Snowflake.SnowConvert.Databases.Abstractions;

public interface IExecutorProvider
{
	DbType SupportedDatabaseType { get; }

	IDbExecutor GetOrCreateExecutorAsync(string connectionString, DbExecutionConfiguration? dbExecutionConfiguration = null);

	IDbConnector GetOrCreateConnector(string connectionString, DbExecutionConfiguration dbExecutionConfiguration);

	Task CloseConnectionAsync(string connectionString);

	Task CloseAllConnectionsAsync();
}
