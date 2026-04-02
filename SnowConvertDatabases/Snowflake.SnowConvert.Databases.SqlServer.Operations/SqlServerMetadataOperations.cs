using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Queries;
using Snowflake.SnowConvert.Databases.Core.Operations;

namespace Snowflake.SnowConvert.Databases.SqlServer.Operations;

public class SqlServerMetadataOperations : DefaultMetadataOperations
{
	public SqlServerMetadataOperations(IQueryProvider queryProvider, IExecutorProvider executorProvider, ILogger<SqlServerMetadataOperations> logger)
		: base(queryProvider, executorProvider, logger)
	{
	}
}
