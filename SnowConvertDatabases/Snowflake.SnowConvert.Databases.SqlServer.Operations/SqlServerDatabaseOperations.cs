using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Operations;
using Snowflake.SnowConvert.Databases.Abstractions.Queries;
using Snowflake.SnowConvert.Databases.Core.Operations;

namespace Snowflake.SnowConvert.Databases.SqlServer.Operations;

public class SqlServerDatabaseOperations : DefaultSourceDatabaseOperations
{
	public SqlServerDatabaseOperations(IQueryProvider queryProvider, IExecutorProvider executorProvider, IMetadataOperations metadataOperations, IDataMigrationOperations dataMigrationOperations, IObjectDefinitionOperations objectDefinitionOperations)
		: base(queryProvider, executorProvider, metadataOperations, dataMigrationOperations, objectDefinitionOperations, DbType.SqlServer)
	{
	}
}
