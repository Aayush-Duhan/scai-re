using System.Threading;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Operations;

namespace Snowflake.SnowConvert.Databases.Factory;

public interface IDatabaseOperationsFactory
{
	ISourceDatabaseOperations CreateSourceOperations(DbType dbType, string connectionString, CancellationToken cancellationToken);

	ITargetDatabaseOperations CreateTargetOperations(string connectionString, CancellationToken cancellationToken);
}
