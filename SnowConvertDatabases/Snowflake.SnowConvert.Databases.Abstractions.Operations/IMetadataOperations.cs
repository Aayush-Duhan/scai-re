using System.Collections.Generic;
using System.Threading.Tasks;
using Snowflake.SnowConvert.Databases.Abstractions.Models;

namespace Snowflake.SnowConvert.Databases.Abstractions.Operations;

public interface IMetadataOperations : IOperationsContext
{
	IReadOnlySet<TopLevelObjectType> SupportedObjectTypes { get; }

	Task<IEnumerable<ObjectMetadataDto>> GetDatabasesAsync(List<string>? databaseFilters = null);

	Task<IEnumerable<ObjectMetadataDto>> GetDatabasesWithFilterAsync(string? databaseFilterCriteria);

	Task<IEnumerable<ObjectMetadataDto>> GetSchemasAsync(List<string>? databaseFilters = null);

	Task<IEnumerable<ObjectMetadataDto>> GetTablesAsync(List<string>? schemaFilters = null);

	Task<IEnumerable<ObjectMetadataDto>> GetViewsAsync(List<string>? schemaFilters = null);

	Task<IEnumerable<ObjectMetadataDto>> GetMaterializedViewsAsync(List<string>? schemaFilters = null);

	Task<IEnumerable<ObjectMetadataDto>> GetProceduresAsync(List<string>? schemaFilters = null);

	Task<IEnumerable<ObjectMetadataDto>> GetFunctionsAsync(List<string>? schemaFilters = null);

	Task<IEnumerable<ObjectMetadataDto>> GetStagesAsync(List<string>? schemaFilters = null, List<string>? databaseFilters = null);

	Task<IEnumerable<ObjectMetadataDto>> GetSequencesAsync(List<string>? schemaFilters = null);

	Task<IEnumerable<ObjectMetadataDto>> GetTableTypesAsync(List<string>? schemaFilters = null);

	Task<IEnumerable<ObjectMetadataDto>> GetTriggersAsync(List<string>? schemaFilters = null);
}
