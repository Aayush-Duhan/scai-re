using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Queries;
using Snowflake.SnowConvert.Databases.Core.Operations;

namespace Snowflake.SnowConvert.Databases.Redshift.Operations;

public class RedshiftMetadataOperations : DefaultMetadataOperations
{
	public RedshiftMetadataOperations(IQueryProvider queryProvider, IExecutorProvider executorProvider, ILogger<RedshiftMetadataOperations> logger)
		: base(queryProvider, executorProvider, logger)
	{
	}
}
