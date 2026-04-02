using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.DbExecutors;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Models;
using Snowflake.SnowConvert.Databases.Abstractions.Operations;
using Snowflake.SnowConvert.Databases.Abstractions.Queries;
using Snowflake.SnowConvert.Databases.Core.Queries;

namespace Snowflake.SnowConvert.Databases.Core.Operations;

public abstract class DefaultMetadataOperations(IQueryProvider queryProvider, IExecutorProvider executorProvider, ILogger logger) : OperationsContext(), IMetadataOperations, IOperationsContext
{
	private const string ParametersKey = "parameters";

	private const string ParametersSeparator = "|||";

	public IReadOnlySet<TopLevelObjectType> SupportedObjectTypes => queryProvider.MetadataQueries.SupportedObjectTypes;

	public async Task<IEnumerable<ObjectMetadataDto>> GetDatabasesAsync(List<string>? databaseFilters = null)
	{
		ParameterizedQuery databasesQuery = queryProvider.MetadataQueries.GetDatabasesQuery(databaseFilters);
		return await ExecuteMetadataQueryAsync(databasesQuery, TopLevelObjectType.Database);
	}

	public async Task<IEnumerable<ObjectMetadataDto>> GetDatabasesWithFilterAsync(string? databaseFilterCriteria)
	{
		ParameterizedQuery databasesWithFilteringQuery = queryProvider.MetadataQueries.GetDatabasesWithFilteringQuery(databaseFilterCriteria);
		return await ExecuteMetadataQueryAsync(databasesWithFilteringQuery, TopLevelObjectType.Database);
	}

	public async Task<IEnumerable<ObjectMetadataDto>> GetSchemasAsync(List<string>? databaseFilters = null)
	{
		ParameterizedQuery schemasQuery = queryProvider.MetadataQueries.GetSchemasQuery(databaseFilters);
		return await ExecuteMetadataQueryAsync(schemasQuery, TopLevelObjectType.Schema);
	}

	public async Task<IEnumerable<ObjectMetadataDto>> GetTablesAsync(List<string>? schemaFilters = null)
	{
		ParameterizedQuery tablesQuery = queryProvider.MetadataQueries.GetTablesQuery(schemaFilters);
		return await ExecuteMetadataQueryAsync(tablesQuery, TopLevelObjectType.Table);
	}

	public async Task<IEnumerable<ObjectMetadataDto>> GetViewsAsync(List<string>? schemaFilters = null)
	{
		ParameterizedQuery viewsQuery = queryProvider.MetadataQueries.GetViewsQuery(schemaFilters);
		return await ExecuteMetadataQueryAsync(viewsQuery, TopLevelObjectType.View);
	}

	public async Task<IEnumerable<ObjectMetadataDto>> GetStagesAsync(List<string>? schemaFilters = null, List<string>? databaseFilters = null)
	{
		ParameterizedQuery stagesQuery = queryProvider.MetadataQueries.GetStagesQuery(schemaFilters, databaseFilters);
		return await ExecuteMetadataQueryAsync(stagesQuery, TopLevelObjectType.Stage);
	}

	public async Task<IEnumerable<ObjectMetadataDto>> GetMaterializedViewsAsync(List<string>? schemaFilters = null)
	{
		ParameterizedQuery materializedViewsQuery = queryProvider.MetadataQueries.GetMaterializedViewsQuery(schemaFilters);
		return await ExecuteMetadataQueryAsync(materializedViewsQuery, TopLevelObjectType.MaterializedView);
	}

	public async Task<IEnumerable<ObjectMetadataDto>> GetProceduresAsync(List<string>? schemaFilters = null)
	{
		ParameterizedQuery proceduresQuery = queryProvider.MetadataQueries.GetProceduresQuery(schemaFilters);
		return await ExecuteMetadataQueryAsync(proceduresQuery, TopLevelObjectType.Procedure);
	}

	public async Task<IEnumerable<ObjectMetadataDto>> GetFunctionsAsync(List<string>? schemaFilters = null)
	{
		ParameterizedQuery functionsQuery = queryProvider.MetadataQueries.GetFunctionsQuery(schemaFilters);
		return await ExecuteMetadataQueryAsync(functionsQuery, TopLevelObjectType.Function);
	}

	public async Task<IEnumerable<ObjectMetadataDto>> GetSequencesAsync(List<string>? schemaFilters = null)
	{
		ParameterizedQuery sequencesQuery = queryProvider.MetadataQueries.GetSequencesQuery(schemaFilters);
		return await ExecuteMetadataQueryAsync(sequencesQuery, TopLevelObjectType.Sequence);
	}

	public async Task<IEnumerable<ObjectMetadataDto>> GetTableTypesAsync(List<string>? schemaFilters = null)
	{
		ParameterizedQuery tableTypesQuery = queryProvider.MetadataQueries.GetTableTypesQuery(schemaFilters);
		return await ExecuteMetadataQueryAsync(tableTypesQuery, TopLevelObjectType.TableType);
	}

	public async Task<IEnumerable<ObjectMetadataDto>> GetTriggersAsync(List<string>? schemaFilters = null)
	{
		ParameterizedQuery triggersQuery = queryProvider.MetadataQueries.GetTriggersQuery(schemaFilters);
		return await ExecuteMetadataQueryAsync(triggersQuery, TopLevelObjectType.Trigger);
	}

	private async Task<IEnumerable<ObjectMetadataDto>> ExecuteMetadataQueryAsync(ParameterizedQuery query, TopLevelObjectType objectType)
	{
		GetCancellationToken().ThrowIfCancellationRequested();
		if (query.IsEmpty)
		{
			return Array.Empty<ObjectMetadataDto>();
		}
		IDbExecutor orCreateExecutorAsync = executorProvider.GetOrCreateExecutorAsync(GetConnectionString());
		GetCancellationToken().ThrowIfCancellationRequested();
		return MapObjectsToDtosAsync(await orCreateExecutorAsync.ExecuteQuery(query.Query, query.Parameters), objectType);
	}

	protected virtual IEnumerable<ObjectMetadataDto> MapObjectsToDtosAsync(List<Dictionary<string, object?>> objectResults, TopLevelObjectType objectType)
	{
		return MapToDtos(objectResults, objectType);
	}

	private IEnumerable<ObjectMetadataDto> MapToDtos(List<Dictionary<string, object?>> results, TopLevelObjectType objectType)
	{
		if (results.Count == 0)
		{
			return Array.Empty<ObjectMetadataDto>();
		}
		List<ObjectMetadataDto> list = new List<ObjectMetadataDto>();
		foreach (Dictionary<string, object> result in results)
		{
			if (!TryGetValueCaseInsensitive(result, "name", out object value) || value == null)
			{
				logger.LogWarning("Expected key 'name' not found or null in result dictionary. Skipping entry.");
				continue;
			}
			string[] parameters = Array.Empty<string>();
			bool flag = (uint)(objectType - 5) <= 1u;
			if (flag && TryGetValueCaseInsensitive(result, "parameters", out object value2) && value2 != null)
			{
				string text = value2.ToString();
				if (!string.IsNullOrWhiteSpace(text))
				{
					parameters = (from p in text.Split("|||", StringSplitOptions.RemoveEmptyEntries)
						select p.Trim()).ToArray();
				}
			}
			object value3;
			object value4;
			ObjectMetadataDto item = new ObjectMetadataDto
			{
				Type = objectType,
				Name = (value.ToString() ?? string.Empty),
				Parameters = parameters,
				ParentDatabase = ((!TryGetValueCaseInsensitive(result, "objex_parentdatabase", out value3)) ? null : value3?.ToString()),
				ParentSchema = ((!TryGetValueCaseInsensitive(result, "objex_parentschema", out value4)) ? null : value4?.ToString())
			};
			list.Add(item);
		}
		return list;
	}

	public static bool TryGetValueCaseInsensitive(Dictionary<string, object?> dictionary, string key, out object? value)
	{
		value = null;
		KeyValuePair<string, object> keyValuePair = dictionary.FirstOrDefault<KeyValuePair<string, object>>((KeyValuePair<string, object> kvp) => string.Equals(kvp.Key, key, StringComparison.OrdinalIgnoreCase));
		if (!string.IsNullOrEmpty(keyValuePair.Key))
		{
			value = keyValuePair.Value;
			return true;
		}
		return false;
	}
}
