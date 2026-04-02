namespace Snowflake.DataMigrator.Core.Infrastructure.Queries;

public static class SnowflakeQueries
{
	public const string GET_STAGE_DETAILS = "-- 0 = database\r\n-- 1 = schema\r\n-- 2 = stage\r\n-- 3 = stage as string\r\nBEGIN\r\n    LET stageFileFormat STRING;\r\n    LET stageType STRING;\r\n\r\n    DESCRIBE STAGE {0}.{1}.{2};\r\n    stageFileFormat := (\r\n\t\tSELECT \"property_value\"\r\n\t\tFROM TABLE(RESULT_SCAN(LAST_QUERY_ID()))\r\n\t\tWHERE \"property\" = 'TYPE'\r\n\t);\r\n\r\n    SHOW STAGES IN {0}.{1};\r\n    \r\n    stageType := (\r\n        SELECT \"type\"\r\n        FROM TABLE(RESULT_SCAN(LAST_QUERY_ID()))\r\n        WHERE \"name\" = '{3}'\r\n    );\r\n\r\n    RETURN OBJECT_CONSTRUCT('fileFormat', stageFileFormat, 'type', stageType);\r\nEND;";

	public const string SET_MULTI_STATEMENT_COUNT = "ALTER SESSION SET MULTI_STATEMENT_COUNT = 0";
}
