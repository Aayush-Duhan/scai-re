using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Snowflake.SnowConvert.Databases.Abstractions.Models;
using Snowflake.SnowConvert.Databases.Abstractions.Queries;
using Snowflake.SnowConvert.Databases.Core.Queries;

namespace Snowflake.SnowConvert.Databases.Snowflake.Queries;

public class SnowflakeMetadataQueries : IMetadataQueries
{
	public IReadOnlySet<TopLevelObjectType> SupportedObjectTypes { get; } = new TopLevelObjectType[3]
	{
		TopLevelObjectType.Database,
		TopLevelObjectType.Schema,
		TopLevelObjectType.Stage
	}.ToFrozenSet();

	private static string EscapeIdentifier(string identifier)
	{
		if (string.IsNullOrEmpty(identifier))
		{
			return identifier;
		}
		string text = identifier.Replace("\"", "\"\"");
		return "\"" + text + "\"";
	}

	public ParameterizedQuery GetDatabasesQuery(List<string>? databaseFilters = null)
	{
		return new ParameterizedQuery("SHOW DATABASES LIMIT 10000");
	}

	public ParameterizedQuery GetDatabasesWithFilteringQuery(string? databaseFilterCriteria)
	{
		if (!string.IsNullOrEmpty(databaseFilterCriteria))
		{
			return new ParameterizedQuery("SHOW DATABASES LIKE '%" + databaseFilterCriteria + "%' LIMIT 10000;");
		}
		return GetDatabasesQuery();
	}

	public ParameterizedQuery GetSchemasQuery(List<string>? databaseFilters = null)
	{
		string text = databaseFilters?.FirstOrDefault();
		string text2 = ((text != null) ? (EscapeIdentifier(text) + ".") : "");
		return new ParameterizedQuery("SELECT \n    schema_name AS name\nFROM " + text2 + "information_schema.schemata;");
	}

	public ParameterizedQuery GetTablesQuery(List<string>? schemaFilters = null)
	{
		throw new NotImplementedException("Table extraction not yet implemented for Snowflake");
	}

	public ParameterizedQuery GetViewsQuery(List<string>? schemaFilters = null)
	{
		throw new NotImplementedException("View extraction not yet implemented for Snowflake");
	}

	public ParameterizedQuery GetMaterializedViewsQuery(List<string>? schemaFilters = null)
	{
		throw new NotImplementedException("Materialized view extraction not yet implemented for Snowflake");
	}

	public ParameterizedQuery GetProceduresQuery(List<string>? schemaFilters = null)
	{
		throw new NotImplementedException("Procedure extraction not yet implemented for Snowflake");
	}

	public ParameterizedQuery GetFunctionsQuery(List<string>? schemaFilters = null)
	{
		throw new NotImplementedException("Function extraction not yet implemented for Snowflake");
	}

	public ParameterizedQuery GetStagesQuery(List<string>? schemaFilters = null, List<string>? databaseFilters = null)
	{
		string text = databaseFilters?.FirstOrDefault();
		string text2 = schemaFilters?.FirstOrDefault();
		string text3 = ((text != null) ? (EscapeIdentifier(text) + ".") : "");
		string text4 = "SELECT \n    STAGE_NAME AS name\nFROM " + text3 + "information_schema.stages";
		if (!string.IsNullOrEmpty(text2))
		{
			text4 = text4 + "\nWHERE STAGE_SCHEMA = '" + text2 + "'";
		}
		text4 += ";";
		return new ParameterizedQuery(text4);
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
}
