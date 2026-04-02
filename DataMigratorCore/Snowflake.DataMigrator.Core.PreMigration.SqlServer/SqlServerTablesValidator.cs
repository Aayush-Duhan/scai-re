using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.Analyzers;
using Snowflake.DataMigrator.Core.DbExecutors;
using Snowflake.DataMigrator.Core.Infrastructure;
using Snowflake.DataMigrator.Core.Infrastructure.Configuration;
using Snowflake.DataMigrator.Core.Infrastructure.Dtos;

namespace Snowflake.DataMigrator.Core.PreMigration.SqlServer;

public class SqlServerTablesValidator : PreMigrationHandler
{
	private readonly IDbExecutor _dbExecutor;

	private readonly IQueryBuilder _queryBuilder;

	private readonly ILogger<SqlServerTablesValidator> _logger;

	private readonly IReadOnlyCollection<TableDto> _tablesDtos;

	private readonly TimeoutConfiguration _timeoutConfiguration;

	private readonly bool _isCaseSensitive;

	public SqlServerTablesValidator([FromKeyedServices("sqlserver")] IDbExecutor dbExecutor, [FromKeyedServices("sqlserver")] IQueryBuilder queryBuilder, ILogger<SqlServerTablesValidator> logger, MigrationSettings settings, TimeoutConfiguration timeoutConfiguration)
		: base("SQL Server Tables Validator")
	{
		_dbExecutor = dbExecutor;
		_queryBuilder = queryBuilder;
		_logger = logger;
		_tablesDtos = settings.Tables;
		_timeoutConfiguration = timeoutConfiguration;
	}

	public override async Task RunAsync()
	{
		try
		{
			List<TableDto> tablesToValidate = _tablesDtos.Select((TableDto table) => new TableDto(table.Database, table.Schema, table.Name, table.TargetDatabase, table.TargetSchema, table.TargetName)).ToList();
			List<TableDto> source = FindDuplicateTables(tablesToValidate);
			if (source.Any())
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("Found duplicate tables for SQL Server:");
				stringBuilder.AppendJoin('\n', source.Select((TableDto table) => table.Schema + "." + table.Name));
				_logger.LogWarning(stringBuilder.ToString());
				UpdateStatus(PreMigrationHandlerStatus.Failed, stringBuilder.ToString());
				return;
			}
			List<string> missingTables = GetMissingTables(await GetTablesFromServer(tablesToValidate));
			if (missingTables.Any())
			{
				StringBuilder messageBuilder = new StringBuilder();
				messageBuilder.AppendLine("SQL Server tables not found:");
				missingTables.ForEach(delegate(string missingTable)
				{
					messageBuilder.AppendLine(missingTable);
				});
				_logger.LogWarning(messageBuilder.ToString());
				UpdateStatus(PreMigrationHandlerStatus.Failed, messageBuilder.ToString());
			}
			else
			{
				UpdateStatus(PreMigrationHandlerStatus.Successful);
			}
		}
		catch (Exception exception)
		{
			string text = "An exception occurred while verifying the SQL Server tables";
			_logger.LogError(exception, text);
			UpdateStatus(PreMigrationHandlerStatus.Failed, text + ". Check the logs for more details.");
		}
	}

	private async Task<List<Dictionary<string, object?>>> GetTablesFromServer(List<TableDto> tablesToValidate)
	{
		string tableEntries = string.Join(",", tablesToValidate.Select((TableDto t) => t.Schema + "." + t.Name));
		var (sql, parameters) = await _queryBuilder.BuildCompleteQueryAsync("WITH {TABLE_SPLIT_CTE},\r\nSchemaTablePairs AS (\r\n    SELECT SPLIT_VALUE AS SchemaTablePair\r\n    FROM StringSplitCTE\r\n)\r\nSELECT \r\n    stp.SchemaTablePair AS TABLE_IDENTIFIER,\r\n    CASE \r\n        WHEN EXISTS (\r\n            SELECT 1 FROM INFORMATION_SCHEMA.TABLES t\r\n            WHERE t.TABLE_SCHEMA + '.' + t.TABLE_NAME = stp.SchemaTablePair\r\n        ) \r\n        THEN 1 ELSE 0 \r\n    END AS EXISTS_FLAG\r\nFROM SchemaTablePairs stp;", tableEntries);
		return await _dbExecutor.ExecuteQueryAsync(sql, parameters, _timeoutConfiguration.TableValidationTimeoutSeconds);
	}

	private List<TableDto> FindDuplicateTables(List<TableDto> tablesToValidate)
	{
		Dictionary<(string schema, string name), TableDto> uniqueTables = new Dictionary<(string, string), TableDto>(new SchemaTableComparer(_isCaseSensitive));
		return tablesToValidate.Where((TableDto table) => !uniqueTables.TryAdd((table.Schema, table.Name), table)).ToList();
	}

	private static List<string> GetMissingTables(List<Dictionary<string, object?>> rows)
	{
		List<string> missingTables = new List<string>();
		rows.ForEach(delegate(Dictionary<string, object?> row)
		{
			string item = Convert.ToString(row["TABLE_IDENTIFIER"]);
			if (!Convert.ToBoolean(row["EXISTS_FLAG"]))
			{
				missingTables.Add(item);
			}
		});
		return missingTables;
	}
}
