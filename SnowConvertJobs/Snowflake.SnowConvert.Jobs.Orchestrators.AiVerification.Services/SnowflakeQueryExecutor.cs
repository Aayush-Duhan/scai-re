using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.Connectors;
using Snowflake.DataMigrator.Core.Connectors.ConnectionStringBuilders;
using Snowflake.DataMigrator.Core.DbExecutors;
using Snowflake.DataMigrator.Core.Infrastructure.Configuration;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Services;

public class SnowflakeQueryExecutor : ISnowflakeQueryExecutor
{
	private readonly ILoggerFactory _loggerFactory;

	public SnowflakeQueryExecutor(ILoggerFactory loggerFactory)
	{
		_loggerFactory = loggerFactory;
	}

	public async Task<List<Dictionary<string, object?>>> ExecuteQueryAsync(SnowflakeConnectionStringBuilder connectionStringBuilder, string query)
	{
		DbExecutionConfiguration dbExecutionConfiguration = new DbExecutionConfiguration(new TimeoutConfiguration().DefaultSnowflakeTimeoutSeconds);
		SnowflakeDbConnector connector = new SnowflakeDbConnector(connectionStringBuilder, dbExecutionConfiguration);
		SnowflakeDbExecutor executor = new SnowflakeDbExecutor(connector, _loggerFactory.CreateLogger<SnowflakeDbExecutor>(), dbExecutionConfiguration);
		try
		{
			return await executor.ExecuteQueryAsync(query);
		}
		finally
		{
			(executor as IDisposable)?.Dispose();
			(connector as IDisposable)?.Dispose();
		}
	}
}
