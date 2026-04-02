using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.DataTypeMappers;
using Snowflake.DataMigrator.Core.DbExecutors;
using Snowflake.DataMigrator.Core.Infrastructure;
using Snowflake.DataMigrator.Core.Infrastructure.Configuration;
using Snowflake.DataMigrator.Core.Infrastructure.Dtos;
using Snowflake.DataMigrator.Core.Infrastructure.Telemetry;

namespace Snowflake.DataMigrator.Core.Analyzers;

public class SqlServerTableAnalyzer([FromKeyedServices("sqlserver")] IDbExecutor sqlServerDbExecutor, [FromKeyedServices("sqlserver")] IQueryBuilder queryBuilder, IDataTypeMapper dataTypeMapper, ILogger<SqlServerTableAnalyzer> logger, TimeoutConfiguration timeoutConfiguration, IDataMigrationTelemetryService telemetryService, bool IsCaseSensitive = false) : ITableAnalyzer
{
	public IDictionary<(string schema, string name), TableMetadata> Cache { get; } = new Dictionary<(string, string), TableMetadata>(new SchemaTableComparer(IsCaseSensitive));

	public async Task AnalyzeTablesAsync(IReadOnlyCollection<TableDto> tables)
	{
		_ = 1;
		try
		{
			List<TableDto> newTables = FilterTables(tables);
			if (!newTables.Any())
			{
				logger.LogInformation("No tables were found after filtering; skipping analysis");
				return;
			}
			string text = string.Join(",", newTables.Select((TableDto t) => t.Schema + "." + t.Name));
			logger.LogDebug("Fetching metadata for tables: {tables}", text);
			var (sql, parameters) = await queryBuilder.BuildCompleteQueryAsync("WITH {TABLE_SPLIT_CTE},\r\nSchemaTablePairs AS (\r\n    SELECT DISTINCT\r\n        PARSENAME(SPLIT_VALUE, 2) AS TABLE_SCHEMA,\r\n        PARSENAME(SPLIT_VALUE, 1) AS TABLE_NAME,\r\n        OBJECT_ID(SPLIT_VALUE) AS OBJECT_ID\r\n    FROM StringSplitCTE\r\n),\r\nTableStats AS (\r\n    SELECT\r\n        p.object_id,\r\n        SUM(p.row_count) AS row_count,\r\n        SUM(p.used_page_count) AS used_page_count\r\n    FROM sys.dm_db_partition_stats p\r\n    INNER JOIN SchemaTablePairs stp ON p.object_id = stp.OBJECT_ID\r\n    WHERE p.index_id < 2\r\n    GROUP BY p.object_id\r\n),\r\nColumnInfo AS (\r\n    SELECT\r\n        c.object_id,\r\n        c.column_id,\r\n        c.name AS COLUMN_NAME,\r\n        c.is_identity AS IS_IDENTITY\r\n    FROM sys.columns c\r\n    INNER JOIN SchemaTablePairs stp ON c.object_id = stp.OBJECT_ID\r\n),\r\nColumnIndexes AS (\r\n    SELECT\r\n        ic.object_id,\r\n        ic.column_id,\r\n        MAX(CASE WHEN i.type_desc = 'CLUSTERED' THEN 1 ELSE 0 END) AS IS_CLUSTER_INDEX,\r\n        MAX(CASE WHEN i.is_unique = 1 THEN 1 ELSE 0 END) AS IS_UNIQUE_INDEX\r\n    FROM sys.indexes i\r\n    INNER JOIN sys.index_columns ic ON ic.object_id = i.object_id AND ic.index_id = i.index_id\r\n    INNER JOIN SchemaTablePairs stp ON ic.object_id = stp.OBJECT_ID\r\n    GROUP BY ic.object_id, ic.column_id\r\n),\r\nPrimaryKeys AS (\r\n    SELECT\r\n        OBJECT_ID(tc.TABLE_SCHEMA + '.' + tc.TABLE_NAME) AS object_id,\r\n        kcu.COLUMN_NAME,\r\n        1 AS IS_PRIMARY_KEY,\r\n        kcu.ORDINAL_POSITION AS KEY_ORDINAL_POSITION\r\n    FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS tc\r\n    INNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE kcu\r\n        ON tc.CONSTRAINT_NAME = kcu.CONSTRAINT_NAME\r\n        AND tc.TABLE_SCHEMA = kcu.TABLE_SCHEMA\r\n        AND tc.TABLE_NAME = kcu.TABLE_NAME\r\n    INNER JOIN SchemaTablePairs stp\r\n        ON tc.TABLE_SCHEMA = stp.TABLE_SCHEMA\r\n        AND tc.TABLE_NAME = stp.TABLE_NAME\r\n    WHERE tc.CONSTRAINT_TYPE = 'PRIMARY KEY'\r\n)\r\nSELECT\r\n    C.TABLE_SCHEMA,\r\n    C.TABLE_NAME,\r\n    C.COLUMN_NAME,\r\n    C.DATA_TYPE,\r\n    IIF(C.IS_NULLABLE = 'YES', 1, 0) AS IS_NULLABLE,\r\n    ISNULL(CI.IS_IDENTITY, 0) AS IS_IDENTITY,\r\n    ISNULL(PK.IS_PRIMARY_KEY, 0) AS IS_PRIMARY_KEY,\r\n    ISNULL(IDX.IS_CLUSTER_INDEX, 0) AS IS_CLUSTER_INDEX,\r\n    ISNULL(IDX.IS_UNIQUE_INDEX, 0) AS IS_UNIQUE_INDEX,\r\n    C.ORDINAL_POSITION,\r\n    PK.KEY_ORDINAL_POSITION,\r\n    ISNULL(TS.row_count, 0) AS TOTAL_ROWS,\r\n    CASE\r\n        WHEN ISNULL(TS.row_count, 0) > 0 THEN\r\n            CAST((TS.used_page_count * 8.0 * 1024) / TS.row_count AS DECIMAL(18,2))\r\n        ELSE 0\r\n    END AS AVERAGE_ROW_BYTES,\r\n    CAST(ISNULL(TS.used_page_count, 0) * 8.0 / 1024 AS DECIMAL(18,2)) AS TABLE_SIZE_MB\r\nFROM INFORMATION_SCHEMA.COLUMNS C\r\n-- Filter directly by SchemaTablePairs\r\nINNER JOIN SchemaTablePairs stp ON\r\n    C.TABLE_SCHEMA = stp.TABLE_SCHEMA AND\r\n    C.TABLE_NAME = stp.TABLE_NAME\r\n-- Efficient joins to metadata\r\nLEFT JOIN ColumnInfo CI ON\r\n    CI.object_id = stp.OBJECT_ID AND\r\n    CI.COLUMN_NAME = C.COLUMN_NAME\r\nLEFT JOIN PrimaryKeys PK ON\r\n    PK.object_id = stp.OBJECT_ID AND\r\n    PK.COLUMN_NAME = C.COLUMN_NAME\r\nLEFT JOIN ColumnIndexes IDX ON\r\n    IDX.object_id = stp.OBJECT_ID AND\r\n    IDX.column_id = CI.column_id\r\nLEFT JOIN TableStats TS ON\r\n    TS.object_id = stp.OBJECT_ID;", text);
			ProcessColumnsInformation(await sqlServerDbExecutor.ExecuteQueryAsync(sql, parameters, timeoutConfiguration.TableAnalysisTimeoutSeconds), newTables);
			foreach (TableMetadata value in Cache.Values)
			{
				TrackTableAnalysis(value);
			}
		}
		catch (Exception exception)
		{
			logger.LogError(exception, "An error occurred while analyzing tables");
			throw;
		}
	}

	public TableMetadata? GetTable(string schema, string name)
	{
		if (string.IsNullOrWhiteSpace(schema) || string.IsNullOrWhiteSpace(name))
		{
			return null;
		}
		(string, string) key = (schema, name);
		if (!Cache.TryGetValue(key, out TableMetadata value))
		{
			return null;
		}
		return value;
	}

	private void ProcessColumnsInformation(List<Dictionary<string, object?>> metadataRows, List<TableDto> tables)
	{
		Dictionary<(string, string), TableDto> dictionary = tables.ToDictionary((TableDto t) => (t.Schema, t.Name), (TableDto t) => t, new SchemaTableComparer(IsCaseSensitive));
		foreach (Dictionary<string, object> metadataRow in metadataRows)
		{
			string text = metadataRow["TABLE_SCHEMA"]?.ToString();
			string text2 = metadataRow["TABLE_NAME"]?.ToString();
			(string, string) tuple = (text, text2);
			if (!Cache.TryGetValue(tuple, out TableMetadata value))
			{
				long totalRows = Convert.ToInt64(metadataRow["TOTAL_ROWS"]);
				decimal averageRowSizeInBytes = Convert.ToDecimal(metadataRow["AVERAGE_ROW_BYTES"]);
				decimal totalTableSizeInMb = Convert.ToDecimal(metadataRow["TABLE_SIZE_MB"]);
				TableDto? valueOrDefault = dictionary.GetValueOrDefault(tuple);
				string sourceDatabase = valueOrDefault?.Database ?? "UNKNOWN";
				string targetDatabase = valueOrDefault?.TargetDatabase;
				value = new TableMetadata(sourceDatabase, text, text2, totalRows, averageRowSizeInBytes, totalTableSizeInMb, targetDatabase, text, text2);
				Cache[tuple] = value;
			}
			ColumnMetadataSqlServer columnMetadataSqlServer = CreateColumn(metadataRow);
			if (value.GetColumn(columnMetadataSqlServer.Name) == null)
			{
				value.AddColumn(columnMetadataSqlServer);
				logger.LogDebug("Column added: {column} to table {table}", value, tuple);
			}
		}
	}

	private ColumnMetadataSqlServer CreateColumn(Dictionary<string, object?> row)
	{
		string sourceType = row["DATA_TYPE"]?.ToString();
		int result;
		return new ColumnMetadataSqlServer(row["COLUMN_NAME"]?.ToString(), dataTypeMapper.MapType(sourceType), sourceType, Convert.ToInt32(row["IS_NULLABLE"]) == 1, Convert.ToInt32(row["IS_PRIMARY_KEY"]) == 1, Convert.ToInt32(row["IS_IDENTITY"]) == 1, Convert.ToInt32(row["IS_UNIQUE_INDEX"]) == 1, Convert.ToInt32(row["IS_CLUSTER_INDEX"]) == 1, Convert.ToInt32(row["ORDINAL_POSITION"]), int.TryParse(row["KEY_ORDINAL_POSITION"]?.ToString(), out result) ? new int?(result) : ((int?)null));
	}

	private List<TableDto> FilterTables(IReadOnlyCollection<TableDto> tables)
	{
		List<TableDto> list = (from table in tables
			where GetTable(table.Schema, table.Name) == null
			select new TableDto(table.Database, table.Schema, table.Name, table.TargetDatabase, table.TargetSchema, table.TargetName)).ToList();
		Dictionary<(string, string), TableDto> dictionary = new Dictionary<(string, string), TableDto>(new SchemaTableComparer(IsCaseSensitive));
		foreach (TableDto item in list)
		{
			dictionary.TryAdd((item.Schema, item.Name), new TableDto(item.Database, item.Schema, item.Name, item.TargetDatabase, item.TargetSchema, item.TargetName));
		}
		return dictionary.Values.Select((TableDto t) => new TableDto(t.Database, t.Schema, t.Name, t.TargetDatabase, t.TargetSchema, t.TargetName)).ToList();
	}

	private void TrackTableAnalysis(TableMetadata tableMetadata)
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
			}
		});
	}
}
