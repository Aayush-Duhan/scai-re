using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.Connectors;

namespace Snowflake.DataMigrator.Core.DbExecutors;

public class SnowflakeDbExecutor : BaseDbExecutor
{
	public SnowflakeDbExecutor(IDbConnector dbConnector, ILogger<SnowflakeDbExecutor> logger, [FromKeyedServices("snowflake")] IDbExecutionConfiguration dbExecutionConfiguration)
		: base(dbConnector, logger, dbExecutionConfiguration)
	{
	}

	protected override void AddParameters(DbCommand command, Dictionary<string, object>? parameters)
	{
		if (parameters == null || parameters.Count == 0)
		{
			return;
		}
		int num = 1;
		foreach (KeyValuePair<string, object> item in parameters.OrderBy<KeyValuePair<string, object>, string>((KeyValuePair<string, object> p) => p.Key))
		{
			DbParameter dbParameter = command.CreateParameter();
			dbParameter.ParameterName = num.ToString();
			dbParameter.Value = item.Value;
			command.Parameters.Add(dbParameter);
			num++;
		}
	}
}
