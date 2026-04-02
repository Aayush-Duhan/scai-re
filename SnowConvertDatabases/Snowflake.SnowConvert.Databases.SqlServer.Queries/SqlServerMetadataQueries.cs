using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Snowflake.SnowConvert.Databases.Abstractions.Models;
using Snowflake.SnowConvert.Databases.Abstractions.Queries;
using Snowflake.SnowConvert.Databases.Core.Queries;

namespace Snowflake.SnowConvert.Databases.SqlServer.Queries;

public class SqlServerMetadataQueries : IMetadataQueries
{
	public IReadOnlySet<TopLevelObjectType> SupportedObjectTypes { get; } = new TopLevelObjectType[9]
	{
		TopLevelObjectType.Database,
		TopLevelObjectType.Schema,
		TopLevelObjectType.Table,
		TopLevelObjectType.View,
		TopLevelObjectType.Procedure,
		TopLevelObjectType.Function,
		TopLevelObjectType.Sequence,
		TopLevelObjectType.TableType,
		TopLevelObjectType.Trigger
	}.ToFrozenSet();

	public ParameterizedQuery GetDatabasesQuery(List<string>? databaseFilters = null)
	{
		Dictionary<string, object> parameters = new Dictionary<string, object>();
		string[] source = new string[6] { "tempdb", "model", "msdb", "Resource", "distribution", "Information_Schema" };
		string text = "SELECT  name as name \nFROM  sys.databases\nWHERE  state_desc = 'ONLINE'";
		text = text + "\nAND name NOT IN (" + string.Join(", ", source.Select((string db) => "'" + db + "'")) + ")";
		if (databaseFilters != null && databaseFilters.Count > 0)
		{
			text = text + "\nAND name " + QueryUtils.CreateInClause("DBEX_databaseName", databaseFilters, parameters);
		}
		text += "\nORDER BY name;";
		return new ParameterizedQuery(text, parameters);
	}

	public ParameterizedQuery GetSchemasQuery(List<string>? databaseFilters = null)
	{
		string[] source = new string[12]
		{
			"guest", "INFORMATION_SCHEMA", "sys", "db_owner", "db_accessadmin", "db_securityadmin", "db_ddladmin", "db_backupoperator", "db_datareader", "db_datawriter",
			"db_denydatareader", "db_denydatawriter"
		};
		return ParameterizedQuery.FromRawSql(string.Concat("SELECT\nSCHEMA_NAME as name,\nCATALOG_NAME as objex_parentdatabase\nFROM\nINFORMATION_SCHEMA.SCHEMATA\nWHERE\nSCHEMA_NAME NOT IN (" + string.Join(", ", source.Select((string s) => "'" + s + "'")) + ")", "\nORDER BY SCHEMA_NAME;"));
	}

	public ParameterizedQuery GetTablesQuery(List<string>? schemaFilters = null)
	{
		Dictionary<string, object> parameters = new Dictionary<string, object>();
		string text = "SELECT\n  TABLE_NAME as name,\n  TABLE_CATALOG as objex_parentdatabase,\n  TABLE_SCHEMA as objex_parentschema\nFROM\n    INFORMATION_SCHEMA.TABLES\nWHERE\n    TABLE_TYPE = 'BASE TABLE'";
		if (schemaFilters != null && schemaFilters.Count > 0)
		{
			text = text + "\n AND TABLE_SCHEMA " + QueryUtils.CreateInClause("SHEX_schemaName", schemaFilters, parameters);
		}
		text += "\nORDER BY TABLE_NAME;";
		return new ParameterizedQuery(text, parameters);
	}

	public ParameterizedQuery GetViewsQuery(List<string>? schemaFilters = null)
	{
		Dictionary<string, object> parameters = new Dictionary<string, object>();
		string text = "SELECT\n    TABLE_NAME as name,\n    TABLE_CATALOG as objex_parentdatabase,\n    TABLE_SCHEMA as objex_parentschema\nFROM\n    INFORMATION_SCHEMA.VIEWS";
		if (schemaFilters != null && schemaFilters.Count > 0)
		{
			text = text + "\nWHERE TABLE_SCHEMA " + QueryUtils.CreateInClause("SHEX_schemaName", schemaFilters, parameters);
		}
		text += "\nORDER BY TABLE_NAME;";
		return new ParameterizedQuery(text, parameters);
	}

	public ParameterizedQuery GetMaterializedViewsQuery(List<string>? schemaFilters = null)
	{
		return ParameterizedQuery.FromRawSql("");
	}

	public ParameterizedQuery GetProceduresQuery(List<string>? schemaFilters = null)
	{
		Dictionary<string, object> parameters = new Dictionary<string, object>();
		string text = "SELECT\n    pr.name AS name,\n    DB_NAME() AS objex_parentdatabase,\n    s.name AS objex_parentschema,\n    COALESCE(\n        STUFF((\n            SELECT '|||' + UPPER(\n                CASE\n                    WHEN t.is_table_type = 1\n                        THEN SCHEMA_NAME(t.schema_id) + '.' + t.name\n                    ELSE t.name  -- preserves alias types like SYSNAME\n                END\n            )\n            FROM sys.parameters AS p\n            JOIN sys.types AS t ON t.user_type_id = p.user_type_id\n            WHERE p.object_id = pr.object_id\n              AND p.parameter_id > 0  -- exclude return code\n            ORDER BY p.parameter_id\n            FOR XML PATH(''), TYPE\n        ).value('.', 'nvarchar(max)'), 1, 3, ''),\n        ''\n    ) AS parameters\nFROM sys.procedures AS pr\nJOIN sys.schemas AS s ON s.schema_id = pr.schema_id\nWHERE s.name <> 'INFORMATION_SCHEMA'";
		if (schemaFilters != null && schemaFilters.Count > 0)
		{
			text = text + "\n       AND s.name " + QueryUtils.CreateInClause("SHEX_schemaName", schemaFilters, parameters);
		}
		text += "\nORDER BY pr.name;";
		return new ParameterizedQuery(text, parameters);
	}

	public ParameterizedQuery GetFunctionsQuery(List<string>? schemaFilters = null)
	{
		Dictionary<string, object> parameters = new Dictionary<string, object>();
		string text = "SELECT\n    f.name AS name,\n    DB_NAME() AS objex_parentdatabase,\n    s.name AS objex_parentschema,\n    COALESCE(\n        STUFF((\n            SELECT '|||' + UPPER(\n                CASE\n                    WHEN t.is_table_type = 1\n                        THEN SCHEMA_NAME(t.schema_id) + '.' + t.name\n                    ELSE TYPE_NAME(p.user_type_id)  -- shows alias (e.g., SYSNAME)\n                END\n            )\n            FROM sys.parameters AS p\n            JOIN sys.types AS t ON t.user_type_id = p.user_type_id\n            WHERE p.object_id = f.object_id\n              AND p.parameter_id > 0  -- exclude return\n            ORDER BY p.parameter_id\n            FOR XML PATH(''), TYPE\n        ).value('.', 'nvarchar(max)'), 1, 3, ''),\n        ''\n    ) AS parameters\nFROM sys.objects AS f\nJOIN sys.schemas AS s ON s.schema_id = f.schema_id\nWHERE f.type IN ('FN','IF','TF','FS','FT')";
		if (schemaFilters != null && schemaFilters.Count > 0)
		{
			text = text + "\n AND s.name " + QueryUtils.CreateInClause("SHEX_schemaName", schemaFilters, parameters);
		}
		text += "\nORDER BY f.name;";
		return new ParameterizedQuery(text, parameters);
	}

	public ParameterizedQuery GetStagesQuery(List<string>? schemaFilters = null, List<string>? databaseFilters = null)
	{
		throw new NotImplementedException("Stage extraction not yet implemented for SQL Server");
	}

	public ParameterizedQuery GetSequencesQuery(List<string>? schemaFilters = null)
	{
		Dictionary<string, object> parameters = new Dictionary<string, object>();
		string text = "SELECT\n    SEQUENCE_NAME as name,\n    SEQUENCE_CATALOG as objex_parentdatabase,\n    SEQUENCE_SCHEMA as objex_parentschema\nFROM\n    INFORMATION_SCHEMA.SEQUENCES";
		if (schemaFilters != null && schemaFilters.Count > 0)
		{
			text = text + "\nWHERE SEQUENCE_SCHEMA " + QueryUtils.CreateInClause("SHEX_schemaName", schemaFilters, parameters);
		}
		text += "\nORDER BY SEQUENCE_NAME;";
		return new ParameterizedQuery(text, parameters);
	}

	public ParameterizedQuery GetTableTypesQuery(List<string>? schemaFilters = null)
	{
		Dictionary<string, object> parameters = new Dictionary<string, object>();
		string text = "SELECT\n    tt.name AS name,\n    DB_NAME() AS objex_parentdatabase,\n    s.name AS objex_parentschema\nFROM\n    sys.table_types AS tt\nJOIN\n    sys.schemas AS s ON s.schema_id = tt.schema_id\nWHERE\n    tt.is_user_defined = 1";
		if (schemaFilters != null && schemaFilters.Count > 0)
		{
			text = text + "\n AND s.name " + QueryUtils.CreateInClause("SHEX_schemaName", schemaFilters, parameters);
		}
		text += "\nORDER BY tt.name;";
		return new ParameterizedQuery(text, parameters);
	}

	public ParameterizedQuery GetTriggersQuery(List<string>? schemaFilters = null)
	{
		Dictionary<string, object> parameters = new Dictionary<string, object>();
		string text = "SELECT\n    tr.name AS name,\n    DB_NAME() AS objex_parentdatabase,\n    sch.name AS objex_parentschema\nFROM sys.triggers AS tr\nJOIN sys.objects AS obj ON tr.parent_id = obj.object_id\nJOIN sys.schemas AS sch ON obj.schema_id = sch.schema_id\nWHERE tr.parent_class_desc = 'OBJECT_OR_COLUMN'";
		text = ((schemaFilters == null || schemaFilters.Count <= 0) ? (text + "\nUNION ALL\n\nSELECT\n    tr.name AS name,\n    DB_NAME() AS objex_parentdatabase,\n    CAST(NULL AS sysname) AS objex_parentschema\nFROM sys.triggers AS tr\nWHERE tr.parent_class_desc = 'DATABASE'") : (text + "\n     AND sch.name " + QueryUtils.CreateInClause("SHEX_schemaName", schemaFilters, parameters)));
		text += "\nORDER BY name;";
		return new ParameterizedQuery(text, parameters);
	}

	public ParameterizedQuery GetDatabasesWithFilteringQuery(string? databaseFilterCriteria)
	{
		throw new NotImplementedException();
	}
}
