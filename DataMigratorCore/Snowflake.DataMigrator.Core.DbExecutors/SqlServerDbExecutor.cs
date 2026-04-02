using System.Collections.Generic;
using System.Data.Common;
using System.Threading;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.Connectors;

namespace Snowflake.DataMigrator.Core.DbExecutors;

public class SqlServerDbExecutor : BaseDbExecutor, IDbStreamExecutor
{
	public SqlServerDbExecutor(IDbConnector dbConnector, ILogger<SqlServerDbExecutor> logger, [FromKeyedServices("sqlserver")] IDbExecutionConfiguration dbExecutionConfiguration)
		: base(dbConnector, logger, dbExecutionConfiguration)
	{
	}

	public IAsyncEnumerable<Dictionary<string, object?>> ExecuteQueryStream(string query, Dictionary<string, object>? parameters = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		return ExecuteQueryStreamImplementationAsync(query, parameters, null, cancellationToken);
	}

	public IAsyncEnumerable<Dictionary<string, object?>> ExecuteQueryStream(string query, Dictionary<string, object>? parameters, int? timeoutSeconds, CancellationToken cancellationToken = default(CancellationToken))
	{
		return ExecuteQueryStreamImplementationAsync(query, parameters, timeoutSeconds, cancellationToken);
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
