using System.Collections.Generic;
using Snowflake.SnowConvert.Databases.Abstractions.Models;
using Snowflake.SnowConvert.Databases.Core.Queries;

namespace Snowflake.SnowConvert.Databases.Abstractions.Queries;

public interface IMetadataQueries
{
	IReadOnlySet<TopLevelObjectType> SupportedObjectTypes { get; }

	ParameterizedQuery GetDatabasesQuery(List<string>? databaseFilters = null);

	ParameterizedQuery GetDatabasesWithFilteringQuery(string? databaseFilterCriteria);

	ParameterizedQuery GetSchemasQuery(List<string>? databaseFilters = null);

	ParameterizedQuery GetTablesQuery(List<string>? schemaFilters = null);

	ParameterizedQuery GetViewsQuery(List<string>? schemaFilters = null);

	ParameterizedQuery GetMaterializedViewsQuery(List<string>? schemaFilters = null);

	ParameterizedQuery GetStagesQuery(List<string>? schemaFilters = null, List<string>? databaseFilters = null);

	ParameterizedQuery GetProceduresQuery(List<string>? schemaFilters = null);

	ParameterizedQuery GetFunctionsQuery(List<string>? schemaFilters = null);

	ParameterizedQuery GetSequencesQuery(List<string>? schemaFilters = null);

	ParameterizedQuery GetTableTypesQuery(List<string>? schemaFilters = null);

	ParameterizedQuery GetTriggersQuery(List<string>? schemaFilters = null);
}
