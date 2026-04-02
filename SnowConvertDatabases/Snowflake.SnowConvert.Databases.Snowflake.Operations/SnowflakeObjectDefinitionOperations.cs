using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Models;
using Snowflake.SnowConvert.Databases.Abstractions.Queries;
using Snowflake.SnowConvert.Databases.Core.Operations;

namespace Snowflake.SnowConvert.Databases.Snowflake.Operations;

public class SnowflakeObjectDefinitionOperations : DefaultObjectDefinitionOperations
{
	public SnowflakeObjectDefinitionOperations(IQueryProvider queryProvider, IExecutorProvider executorProvider, ILogger<SnowflakeObjectDefinitionOperations> logger)
		: base(queryProvider, executorProvider, logger)
	{
	}

	public override bool SupportsObjectType(TopLevelObjectType objectType)
	{
		return false;
	}
}
