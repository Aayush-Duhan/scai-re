using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Queries;
using Snowflake.SnowConvert.Databases.Core.Operations;

namespace Snowflake.SnowConvert.Databases.Snowflake.Operations;

public class SnowflakeDeploymentOperations : DefaultDeploymentOperations
{
	public SnowflakeDeploymentOperations(IQueryProvider queryProvider, IExecutorProvider executorProvider, ILogger<SnowflakeDeploymentOperations> logger)
		: base(queryProvider, executorProvider, logger)
	{
	}
}
