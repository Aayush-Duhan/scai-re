using System;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.Connectors;
using Snowflake.DataMigrator.Core.Connectors.ConnectionStringBuilders;

namespace Snowflake.DataMigrator.Core.PreMigration.Snowflake;

public class SnowflakeConnectivityValidator : PreMigrationHandler
{
	private readonly SnowflakeConnectionStringBuilder? _connectionStringBuilder;

	private readonly IDbConnector _dbConnector;

	private readonly ILogger<SnowflakeConnectivityValidator> _logger;

	public SnowflakeConnectivityValidator([FromKeyedServices("snowflake")] IConnectionStringBuilder connectionStringBuilder, [FromKeyedServices("snowflake")] IDbConnector dbConnector, ILogger<SnowflakeConnectivityValidator> logger)
		: base("Snowflake Connectivity Validator")
	{
		_connectionStringBuilder = connectionStringBuilder as SnowflakeConnectionStringBuilder;
		_dbConnector = dbConnector;
		_logger = logger;
	}

	public override async Task RunAsync()
	{
		IDbConnection connection = null;
		try
		{
			connection = await _dbConnector.OpenConnectionAsync();
			ReportConnectionDetails(connection);
			UpdateStatus(PreMigrationHandlerStatus.Successful);
		}
		catch (Exception exception)
		{
			string text = "Connection to Snowflake could not be established";
			_logger.LogError(exception, text);
			UpdateStatus(PreMigrationHandlerStatus.Failed, text);
		}
		finally
		{
			connection?.Close();
		}
	}

	private void ReportConnectionDetails(IDbConnection connection)
	{
		StringBuilder stringBuilder = new StringBuilder().AppendLine("Snowflake Connection Information:");
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(12, 1, stringBuilder);
		handler.AppendLiteral("  Database: ");
		handler.AppendFormatted(connection.Database);
		StringBuilder stringBuilder2 = stringBuilder.AppendLine(ref handler);
		StringBuilder.AppendInterpolatedStringHandler handler2 = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder2);
		handler2.AppendLiteral("  Warehouse: ");
		handler2.AppendFormatted(_connectionStringBuilder?.Warehouse);
		StringBuilder stringBuilder3 = stringBuilder2.AppendLine(ref handler2);
		StringBuilder.AppendInterpolatedStringHandler handler3 = new StringBuilder.AppendInterpolatedStringHandler(8, 1, stringBuilder3);
		handler3.AppendLiteral("  User: ");
		handler3.AppendFormatted(_connectionStringBuilder?.User);
		StringBuilder stringBuilder4 = stringBuilder3.AppendLine(ref handler3);
		StringBuilder.AppendInterpolatedStringHandler handler4 = new StringBuilder.AppendInterpolatedStringHandler(11, 1, stringBuilder4);
		handler4.AppendLiteral("  Account: ");
		handler4.AppendFormatted(_connectionStringBuilder?.Account);
		string message = stringBuilder4.AppendLine(ref handler4).ToString();
		_logger.LogDebug(message);
	}
}
