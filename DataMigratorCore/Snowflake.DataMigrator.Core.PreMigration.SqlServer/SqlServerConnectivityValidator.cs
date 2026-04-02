using System;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.Connectors;

namespace Snowflake.DataMigrator.Core.PreMigration.SqlServer;

public class SqlServerConnectivityValidator : PreMigrationHandler
{
	private readonly IDbConnector _dbConnector;

	private readonly ILogger<SqlServerConnectivityValidator> _logger;

	public SqlServerConnectivityValidator([FromKeyedServices("sqlserver")] IDbConnector dbConnector, ILogger<SqlServerConnectivityValidator> logger)
		: base("SQL Server Connection Validator")
	{
		_dbConnector = dbConnector;
		_logger = logger;
	}

	public override async Task RunAsync()
	{
		IDbConnection connection = null;
		try
		{
			connection = await _dbConnector.OpenConnectionAsync();
			LogConnectionDetails(connection);
			UpdateStatus(PreMigrationHandlerStatus.Successful);
		}
		catch (Exception exception)
		{
			string text = "Connection to SQL Server could not be established";
			_logger.LogError(exception, text);
			UpdateStatus(PreMigrationHandlerStatus.Failed, text + ". Check the logs for more details.");
		}
		finally
		{
			connection?.Close();
		}
	}

	private void LogConnectionDetails(IDbConnection connection)
	{
		StringBuilder stringBuilder = new StringBuilder().AppendLine("SQL Server Connection Information:");
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(12, 1, stringBuilder);
		handler.AppendLiteral("  Database: ");
		handler.AppendFormatted(connection.Database);
		string message = stringBuilder.AppendLine(ref handler).ToString();
		_logger.LogDebug(message);
	}
}
