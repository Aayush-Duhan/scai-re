using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.DbExecutors;
using Snowflake.DataMigrator.Core.Infrastructure;
using Snowflake.DataMigrator.Core.Infrastructure.Configuration;
using Snowflake.DataMigrator.Core.Infrastructure.Dtos;

namespace Snowflake.DataMigrator.Core.PreMigration.Snowflake;

public class SnowflakeTablesValidator : PreMigrationHandler
{
	private readonly IDbExecutor _dbExecutor;

	private readonly MigrationSettings _migrationSettings;

	private readonly ILogger<SnowflakeTablesValidator> _logger;

	private readonly IMigrationConfigurationProvider _configurationProvider;

	public SnowflakeTablesValidator(MigrationSettings settings, [FromKeyedServices("snowflake")] IDbExecutor dbExecutor, ILogger<SnowflakeTablesValidator> logger, IMigrationConfigurationProvider configurationProvider)
		: base("Snowflake Target Tables Validator")
	{
		_dbExecutor = dbExecutor;
		_migrationSettings = settings;
		_logger = logger;
		_configurationProvider = configurationProvider;
	}

	public override async Task RunAsync()
	{
		try
		{
			List<(string, string)> list = await GetMissingTables();
			if (list.Count > 0)
			{
				string text = string.Join(", ", list.Select<(string, string), string>(((string Schema, string Name) t) => $"\"{t.Schema}.{t.Name}\""));
				string text2 = "The following target tables are missing in Snowflake: " + text;
				_logger.LogWarning(text2);
				UpdateStatus(PreMigrationHandlerStatus.Failed, text2);
			}
			else
			{
				UpdateStatus(PreMigrationHandlerStatus.Successful);
			}
		}
		catch (Exception exception)
		{
			string text3 = "An exception occurred while verifying the Snowflake target tables";
			_logger.LogError(exception, text3);
			UpdateStatus(PreMigrationHandlerStatus.Failed, text3 + ". Check the logs at \"" + _configurationProvider.GetLoggerPath() + "\" for more details.");
		}
	}

	private async Task<List<(string Schema, string Name)>> GetMissingTables()
	{
		HashSet<(string, string)> schemaTablePairs = _migrationSettings.Tables.Select((TableDto t) => (SnowflakeIdentifierHelper.NormalizeIdentifier(t.TargetSchema), SnowflakeIdentifierHelper.NormalizeIdentifier(t.TargetName))).ToHashSet();
		if (!schemaTablePairs.Any())
		{
			return new List<(string, string)>();
		}
		return schemaTablePairs.Except(await GetExistingTablesFromSnowflake(schemaTablePairs)).ToList();
	}

	private async Task<List<(string, string)>> GetExistingTablesFromSnowflake(HashSet<(string Schema, string Name)> schemaTablePairs)
	{
		string text = string.Join(", ", schemaTablePairs.Select<(string, string), string>(((string Schema, string Name) t) => $"('{SnowflakeIdentifierHelper.TrimSurroundingQuotes(t.Schema)}', '{SnowflakeIdentifierHelper.TrimSurroundingQuotes(t.Name)}')"));
		string sql = "SELECT TABLE_SCHEMA, TABLE_NAME\r\nFROM INFORMATION_SCHEMA.TABLES\r\nWHERE (TABLE_SCHEMA, TABLE_NAME) IN (" + text + ");";
		return (await _dbExecutor.ExecuteQueryAsync(sql)).Select((Dictionary<string, object> row) => (SnowflakeIdentifierHelper.NormalizeIdentifierFromQueryResult(row["TABLE_SCHEMA"]?.ToString()), SnowflakeIdentifierHelper.NormalizeIdentifierFromQueryResult(row["TABLE_NAME"]?.ToString()))).ToList();
	}
}
