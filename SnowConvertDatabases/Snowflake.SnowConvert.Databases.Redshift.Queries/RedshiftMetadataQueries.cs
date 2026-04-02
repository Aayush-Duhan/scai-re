using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using Snowflake.SnowConvert.Databases.Abstractions.Models;
using Snowflake.SnowConvert.Databases.Abstractions.Queries;
using Snowflake.SnowConvert.Databases.Core.Queries;

namespace Snowflake.SnowConvert.Databases.Redshift.Queries;

public class RedshiftMetadataQueries : IMetadataQueries
{
	public IReadOnlySet<TopLevelObjectType> SupportedObjectTypes { get; } = new TopLevelObjectType[7]
	{
		TopLevelObjectType.Database,
		TopLevelObjectType.Schema,
		TopLevelObjectType.Table,
		TopLevelObjectType.View,
		TopLevelObjectType.MaterializedView,
		TopLevelObjectType.Procedure,
		TopLevelObjectType.Function
	}.ToFrozenSet();

	public ParameterizedQuery GetDatabasesQuery(List<string>? databaseFilters = null)
	{
		Dictionary<string, object> parameters = new Dictionary<string, object>();
		string text = "SELECT\n   QUOTE_IDENT(datname) AS name\nFROM\n   pg_database";
		if (databaseFilters != null && databaseFilters.Count > 0)
		{
			text = text + "\nWHERE datname " + QueryUtils.CreateInClause("DBEX_databaseName", databaseFilters, parameters);
		}
		text += ";";
		return new ParameterizedQuery(text, parameters);
	}

	public ParameterizedQuery GetSchemasQuery(List<string>? databaseFilters = null)
	{
		return ParameterizedQuery.FromRawSql("SELECT\n   QUOTE_IDENT(schema_name) AS name,\n   database_name AS objex_parentdatabase\nFROM svv_all_schemas\nWHERE schema_name NOT IN ('pg_catalog', 'pg_auto_copy', 'information_schema');");
	}

	public ParameterizedQuery GetTablesQuery(List<string>? schemaFilters = null)
	{
		Dictionary<string, object> parameters = new Dictionary<string, object>();
		string text = "SELECT\n    QUOTE_IDENT(table_name) AS name,\n    table_catalog AS objex_parentdatabase,\n    table_schema AS objex_parentschema\nFROM\n    information_schema.tables\nWHERE\n    table_schema != 'pg_catalog'\n    AND table_schema != 'pg_auto_copy'\n    AND table_schema != 'information_schema'\n    AND table_type != 'VIEW'";
		if (schemaFilters != null && schemaFilters.Count > 0)
		{
			text = text + "\n    AND table_schema " + QueryUtils.CreateInClause("SHEX_schemaName", schemaFilters, parameters);
		}
		text += ";";
		return new ParameterizedQuery(text, parameters);
	}

	public ParameterizedQuery GetViewsQuery(List<string>? schemaFilters = null)
	{
		Dictionary<string, object> parameters = new Dictionary<string, object>();
		string text = "SELECT\n    QUOTE_IDENT(TRIM(v.viewname)) AS name,\n    current_database() AS objex_parentdatabase,\n    TRIM(v.schemaname) AS objex_parentschema\nFROM\n    pg_views v\nLEFT JOIN\n    svv_mv_info m\n    ON v.schemaname = m.schema_name\n    AND v.viewname  = m.name\nWHERE\n    v.schemaname NOT IN ('pg_catalog', 'pg_auto_copy', 'information_schema')\n    AND m.schema_name IS NULL";
		if (schemaFilters != null && schemaFilters.Count > 0)
		{
			text = text + "\n   AND v.schemaname " + QueryUtils.CreateInClause("SHEX_schemaName", schemaFilters, parameters);
		}
		text += ";";
		return new ParameterizedQuery(text, parameters);
	}

	public ParameterizedQuery GetMaterializedViewsQuery(List<string>? schemaFilters = null)
	{
		Dictionary<string, object> parameters = new Dictionary<string, object>();
		string text = "SELECT \n  QUOTE_IDENT(TRIM(name)) AS name,\n  TRIM(schema_name) AS objex_parentschema,\n  TRIM(database_name) AS objex_parentdatabase\nFROM svv_mv_info";
		if (schemaFilters != null && schemaFilters.Count > 0)
		{
			text = text + "\nWHERE schema_name " + QueryUtils.CreateInClause("SHEX_schemaName", schemaFilters, parameters);
		}
		text += ";";
		return new ParameterizedQuery(text, parameters);
	}

	public ParameterizedQuery GetProceduresQuery(List<string>? schemaFilters = null)
	{
		Dictionary<string, object> parameters = new Dictionary<string, object>();
		string text = "SELECT\n    QUOTE_IDENT(proname) As name,\n    REPLACE(UPPER(oidvectortypes(proargtypes)), ', ', ',') As parameters,\n    current_database()    As objex_parentdatabase,\n    n.nspname             As objex_parentschema\nFROM pg_proc_info pi\n    JOIN pg_catalog.pg_namespace AS n on n.oid = pi.pronamespace\nWHERE\n    n.nspname NOT IN ('pg_catalog', 'pg_auto_copy', 'information_schema')\n    AND pi.prokind = 'p'";
		if (schemaFilters != null && schemaFilters.Count > 0)
		{
			text = text + "\n   AND n.nspname " + QueryUtils.CreateInClause("SHEX_schemaName", schemaFilters, parameters);
		}
		text += ";";
		return new ParameterizedQuery(text, parameters);
	}

	public ParameterizedQuery GetFunctionsQuery(List<string>? schemaFilters = null)
	{
		return ParameterizedQuery.FromRawSql("");
	}

	public ParameterizedQuery GetStagesQuery(List<string>? schemaFilters = null, List<string>? databaseFilters = null)
	{
		throw new NotImplementedException();
	}

	public ParameterizedQuery GetSequencesQuery(List<string>? schemaFilters = null)
	{
		throw new NotImplementedException();
	}

	public ParameterizedQuery GetTableTypesQuery(List<string>? schemaFilters = null)
	{
		throw new NotImplementedException();
	}

	public ParameterizedQuery GetTriggersQuery(List<string>? schemaFilters = null)
	{
		throw new NotImplementedException();
	}

	public ParameterizedQuery GetDatabasesWithFilteringQuery(string? databaseFilterCriteria)
	{
		throw new NotImplementedException();
	}
}
