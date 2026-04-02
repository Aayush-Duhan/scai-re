using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.CompatibilityChecking.Interfaces;
using Snowflake.DataMigrator.Core.DbExecutors;
using Snowflake.DataMigrator.Core.Infrastructure;
using Snowflake.DataMigrator.Core.Infrastructure.Configuration;
using Snowflake.DataMigrator.Core.Infrastructure.Dtos;
using Snowflake.DataMigrator.Core.Infrastructure.Telemetry;

namespace Snowflake.DataMigrator.Core.Analyzers;

public class RedshiftTableAnalyzer([FromKeyedServices("redshift")] IDbExecutor redshiftDbExecutor, ILogger<RedshiftTableAnalyzer> logger, ICompatibilityChecker checker, IDataMigrationTelemetryService telemetryService, TimeoutConfiguration timeoutConfiguration) : ITableAnalyzer
{
	private readonly string _extractCatalogQuery = "SELECT\r\n    TABLE_SCHEMA,\r\n    TABLE_NAME,\r\n    COLUMN_NAME,\r\n    DATA_TYPE,\r\n    ORDINAL_POSITION,\r\n    CASE \r\n        WHEN is_nullable = 'YES' THEN 1 \r\n        ELSE 0\r\n    END AS IS_NULLABLE\r\nFROM\r\n    information_schema.columns c\r\nWHERE\r\n    c.TABLE_SCHEMA = ANY (STRING_TO_ARRAY(@Schemas, ',')) AND\r\n    c.TABLE_NAME = ANY (STRING_TO_ARRAY(@Tables, ','));";

	private readonly string _extractMetadataQuery = "SELECT schema AS TABLE_SCHEMA,\r\n    \"table\" AS TABLE_NAME,\r\n    tbl_rows AS TOTAL_ROWS, \r\n    size / 1024.0 AS TABLE_SIZE_MB,\r\n    CASE\r\n        WHEN tbl_rows > 0 THEN (size * 1024) / tbl_rows\r\n        ELSE 0\r\n    END AS AVERAGE_ROW_BYTES\r\nFROM svv_table_info \r\nWHERE schema = ANY (STRING_TO_ARRAY(@Schemas, ',')) AND \"table\" = ANY (STRING_TO_ARRAY(@Tables, ','));";

	public IDictionary<(string schema, string name), TableMetadata> Cache { get; } = new Dictionary<(string, string), TableMetadata>();

	public TableMetadata? GetTable(string schema, string name)
	{
		if (!Cache.TryGetValue((schema, name), out TableMetadata value))
		{
			return null;
		}
		return value;
	}

	public async Task AnalyzeTablesAsync(IReadOnlyCollection<TableDto> tables)
	{
		_ = 2;
		try
		{
			logger.LogInformation("Starting to analyze tables");
			List<TableDto> filteredTables = tables.Where((TableDto t) => !Cache.ContainsKey((t.Schema, t.Name))).ToList();
			if (filteredTables.Count == 0)
			{
				logger.LogInformation("No tables were found after filtering; skipping analysis");
				return;
			}
			Dictionary<string, object> parameters = BuildParameters(filteredTables);
			List<Dictionary<string, object?>> catalogResults = await redshiftDbExecutor.ExecuteQueryAsync(_extractCatalogQuery, parameters, timeoutConfiguration.TableAnalysisTimeoutSeconds);
			Dictionary<(string, string), Dictionary<string, object>> dictionary = (await redshiftDbExecutor.ExecuteQueryAsync(_extractMetadataQuery, parameters, timeoutConfiguration.TableAnalysisTimeoutSeconds)).ToDictionary((Dictionary<string, object> mr) => (mr["table_schema"]?.ToString(), mr["table_name"]?.ToString()));
			Dictionary<(string, string), TableDto> dictionary2 = filteredTables.ToDictionary((TableDto t) => (Schema: t.Schema, Name: t.Name), (TableDto t) => t);
			foreach (Dictionary<string, object> item in catalogResults)
			{
				string text = item["table_schema"]?.ToString();
				string text2 = item["table_name"]?.ToString();
				(string, string) key = (text, text2);
				if (!Cache.TryGetValue(key, out TableMetadata value))
				{
					if (!dictionary.TryGetValue(key, out var value2))
					{
						logger.LogWarning("Metadata not found for table {schema}.{tableName}", text, text2);
						continue;
					}
					long totalRows = Convert.ToInt64(value2["total_rows"]);
					decimal averageRowSizeInBytes = Convert.ToDecimal(value2["average_row_bytes"]);
					decimal totalTableSizeInMb = Convert.ToDecimal(value2["table_size_mb"]);
					TableDto? valueOrDefault = dictionary2.GetValueOrDefault(key);
					string sourceDatabase = valueOrDefault?.Database ?? "UNKNOWN";
					string targetDatabase = valueOrDefault?.TargetDatabase;
					value = new TableMetadataRedshift(sourceDatabase, text, text2, totalRows, averageRowSizeInBytes, totalTableSizeInMb, targetDatabase, text, text2);
					Cache[key] = value;
				}
				ColumnMetadata columnMetadata = CreateColumn(item);
				value.AddColumn(columnMetadata);
				logger.LogDebug("Column added: '{column}' to table {table}", columnMetadata, value);
			}
			foreach (TableMetadataRedshift table in Cache.Values.Cast<TableMetadataRedshift>())
			{
				TableMetadataRedshift tableMetadataRedshift = table;
				tableMetadataRedshift.IsSnowflakeCompatible = await checker.CheckTable(table);
				if (!table.IsSnowflakeCompatible)
				{
					logger.LogWarning($"Table '{table.Schema}.{table.Name}' is not compatible with Snowflake.");
				}
				TrackTableAnalysis(table);
			}
			logger.LogInformation("Finished table analysis");
		}
		catch (Exception exception)
		{
			logger.LogError(exception, "An error happened while analyzing tables");
			throw;
		}
	}

	private static Dictionary<string, object> BuildParameters(List<TableDto> filteredTables)
	{
		List<string> values = filteredTables.Select((TableDto t) => t.Schema).Distinct().ToList();
		List<string> values2 = filteredTables.Select((TableDto t) => t.Name).Distinct().ToList();
		return new Dictionary<string, object>
		{
			{
				"Schemas",
				string.Join(",", values)
			},
			{
				"Tables",
				string.Join(",", values2)
			}
		};
	}

	private static ColumnMetadata CreateColumn(Dictionary<string, object?> row)
	{
		string sourceType = row["data_type"]?.ToString();
		return new ColumnMetadataRedshift(row["column_name"]?.ToString(), sourceType, Convert.ToInt32(row["is_nullable"]) == 1, isPrimaryKey: false, Convert.ToInt32(row["ordinal_position"]));
	}

	private void TrackTableAnalysis(TableMetadataRedshift tableMetadata)
	{
		telemetryService.TrackTableMigrationEvent(TelemetryEventNames.TableAnalysis, new Dictionary<string, string>
		{
			{ "TableName", tableMetadata.Name },
			{
				"TotalRows",
				tableMetadata.TotalRows.ToString()
			},
			{
				"AverageRowSizeInBytes",
				tableMetadata.AverageRowSizeInBytes.ToString(CultureInfo.InvariantCulture)
			},
			{
				"TotalTableSizeInMb",
				tableMetadata.TotalTableSizeInMb.ToString(CultureInfo.InvariantCulture)
			},
			{
				"ColumnCount",
				tableMetadata.Columns.Count.ToString()
			},
			{
				"ColumnDataTypes",
				JsonSerializer.Serialize((from c in tableMetadata.Columns
					group c by c.SourceType).ToDictionary((IGrouping<string, ColumnMetadata> g) => g.Key, (IGrouping<string, ColumnMetadata> g) => g.Count()))
			},
			{
				"IsSnowflakeCompatible",
				tableMetadata.IsSnowflakeCompatible.ToString()
			}
		});
	}
}
