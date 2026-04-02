using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Models;
using Snowflake.SnowConvert.Databases.Abstractions.Queries;
using Snowflake.SnowConvert.Databases.Core.Operations;

namespace Snowflake.SnowConvert.Databases.Snowflake.Operations;

public class SnowflakeMetadataOperations : DefaultMetadataOperations
{
	public SnowflakeMetadataOperations(IQueryProvider queryProvider, IExecutorProvider executorProvider, ILogger<SnowflakeMetadataOperations> logger)
		: base(queryProvider, executorProvider, logger)
	{
	}

	protected override IEnumerable<ObjectMetadataDto> MapObjectsToDtosAsync(List<Dictionary<string, object?>> objectResults, TopLevelObjectType objectType)
	{
		IEnumerable<ObjectMetadataDto> enumerable = base.MapObjectsToDtosAsync(objectResults, objectType);
		if (objectType == TopLevelObjectType.Database)
		{
			enumerable = enumerable.Where((ObjectMetadataDto dto) => !string.Equals(dto.Name, "INFORMATION_SCHEMA", StringComparison.OrdinalIgnoreCase) && !string.Equals(dto.Name, "SNOWFLAKE", StringComparison.OrdinalIgnoreCase)).ToList();
		}
		return enumerable;
	}
}
