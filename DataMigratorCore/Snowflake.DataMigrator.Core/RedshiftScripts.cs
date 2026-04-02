namespace Snowflake.DataMigrator.Core;

public static class RedshiftScripts
{
	public const string GetTableCatalogForDatabase = "SELECT\r\n    TABLE_SCHEMA,\r\n    TABLE_NAME,\r\n    COLUMN_NAME,\r\n    DATA_TYPE,\r\n    ORDINAL_POSITION,\r\n    CASE \r\n        WHEN is_nullable = 'YES' THEN 1 \r\n        ELSE 0\r\n    END AS IS_NULLABLE\r\nFROM\r\n    information_schema.columns c\r\nWHERE\r\n    c.TABLE_SCHEMA = ANY (STRING_TO_ARRAY(@Schemas, ',')) AND\r\n    c.TABLE_NAME = ANY (STRING_TO_ARRAY(@Tables, ','));";

	public const string GetTableMetadata = "SELECT schema AS TABLE_SCHEMA,\r\n    \"table\" AS TABLE_NAME,\r\n    tbl_rows AS TOTAL_ROWS, \r\n    size / 1024.0 AS TABLE_SIZE_MB,\r\n    CASE\r\n        WHEN tbl_rows > 0 THEN (size * 1024) / tbl_rows\r\n        ELSE 0\r\n    END AS AVERAGE_ROW_BYTES\r\nFROM svv_table_info \r\nWHERE schema = ANY (STRING_TO_ARRAY(@Schemas, ',')) AND \"table\" = ANY (STRING_TO_ARRAY(@Tables, ','));";

	public const string GeometryValuesNot2D = "\r\nSELECT\r\n    COUNT(*) as invalid_records\r\nFROM\r\n    {0}.{1}\r\nWHERE\r\n    ST_NDims({2}) > 2;\r\n";
}
