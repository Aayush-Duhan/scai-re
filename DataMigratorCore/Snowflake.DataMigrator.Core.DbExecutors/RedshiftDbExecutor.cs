using System.Collections.Generic;
using System.Data.Common;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.Connectors;

namespace Snowflake.DataMigrator.Core.DbExecutors;

public class RedshiftDbExecutor : BaseDbExecutor
{
	private readonly IDbConnector _dbConnector;

	public RedshiftDbExecutor([FromKeyedServices("redshift")] IDbConnector dbConnector, ILogger<RedshiftDbExecutor> logger, [FromKeyedServices("redshift")] IDbExecutionConfiguration dbExecutionConfiguration)
	{
		_dbConnector = dbConnector;
		base._002Ector(dbConnector, logger, dbExecutionConfiguration);
	}

	protected override void AddParameters(DbCommand command, Dictionary<string, object>? parameters)
	{
		if (parameters == null)
		{
			return;
		}
		foreach (KeyValuePair<string, object> parameter in parameters)
		{
			DbParameter dbParameter = command.CreateParameter();
			dbParameter.ParameterName = "@" + parameter.Key;
			dbParameter.Value = parameter.Value;
			command.Parameters.Add(dbParameter);
		}
	}
}
