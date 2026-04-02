using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Operations;
using Snowflake.SnowConvert.Databases.Abstractions.Queries;
using Snowflake.SnowConvert.Databases.Core.Operations;

namespace Snowflake.SnowConvert.Databases.Redshift.Operations;

public class RedshiftDatabaseOperations : DefaultSourceDatabaseOperations
{
	public RedshiftDatabaseOperations(IQueryProvider queryProvider, IExecutorProvider executorProvider, IMetadataOperations metadataOperations, IDataMigrationOperations dataMigrationOperations, IObjectDefinitionOperations objectDefinitionOperations)
		: base(queryProvider, executorProvider, metadataOperations, dataMigrationOperations, objectDefinitionOperations, DbType.Redshift)
	{
	}
}
