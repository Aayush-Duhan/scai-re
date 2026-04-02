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

public abstract class DefaultObjectDefinitionOperations : OperationsContext, IObjectDefinitionOperations, IOperationsContext
{
	protected readonly IQueryProvider QueryProvider;

	protected readonly IExecutorProvider ExecutorProvider;

	protected readonly ILogger Logger;

	protected DefaultObjectDefinitionOperations(IQueryProvider queryProvider, IExecutorProvider executorProvider, ILogger logger)
	{
		QueryProvider = queryProvider;
		ExecutorProvider = executorProvider;
		Logger = logger;
	}

	public abstract bool SupportsObjectType(TopLevelObjectType objectType);

	public virtual string FormatDdlStatement(string ddlStatement, ObjectSelector objectSelector)
	{
		return ddlStatement;
	}

	public async Task<ObjectDefinitionInternalResult> GetObjectDefinitionAsync(ObjectSelector objectSelector)
	{
		try
		{
			if (!SupportsObjectType(objectSelector.ObjectType))
			{
				return CreateErrorResult(objectSelector, $"Object type '{objectSelector.ObjectType}' is not supported for DDL extraction");
			}
			List<ParameterizedQuery> list = GetParameterizedQueriesForObject(objectSelector).ToList();
			if (list.Count == 0)
			{
				return CreateErrorResult(objectSelector, $"Object type '{objectSelector.ObjectType}' doesn't have any queries for DDL extraction");
			}
			List<string> list2 = await ExecuteQueriesAndCollectDdlPartsAsync(list, objectSelector);
			if (list2.Count == 0)
			{
				return CreateErrorResult(objectSelector, "No DDL returned from database");
			}
			string ddlStatement = string.Join("\n", list2);
			ddlStatement = FormatDdlStatement(ddlStatement, objectSelector);
			return new ObjectDefinitionInternalResult
			{
				ObjectSelector = objectSelector,
				DdlStatement = ddlStatement,
				Success = true
			};
		}
		catch (Exception ex)
		{
			Logger.LogError(ex, "Failed to extract DDL for {ObjectType} '{ObjectName}'", objectSelector.ObjectType, objectSelector.ObjectName);
			return CreateErrorResult(objectSelector, ex.Message);
		}
	}

	private async Task<List<string>> ExecuteQueriesAndCollectDdlPartsAsync(List<ParameterizedQuery> queries, ObjectSelector objectSelector)
	{
		List<string> ddlParts = new List<string>();
		IDbExecutor executor = ExecutorProvider.GetOrCreateExecutorAsync(GetConnectionString());
		for (int i = 0; i < queries.Count; i++)
		{
			GetCancellationToken().ThrowIfCancellationRequested();
			Logger.LogDebug("Executing object definition query {QueryNumber} of {TotalQueries} for {ObjectType} '{ObjectName}'", i + 1, queries.Count, objectSelector.ObjectType, objectSelector.ObjectName);
			ParameterizedQuery query = queries[i];
			string text = await ExecuteObjectDefinitionQuery(query, executor);
			GetCancellationToken().ThrowIfCancellationRequested();
			if (string.IsNullOrEmpty(text))
			{
				if (i == 0)
				{
					return ddlParts;
				}
				Logger.LogDebug("Query {QueryNumber} returned no results for {ObjectType} '{ObjectName}' - continuing", i + 1, objectSelector.ObjectType, objectSelector.ObjectName);
			}
			else
			{
				ddlParts.Add(text);
			}
		}
		return ddlParts;
	}

	protected virtual Task<string?> ExecuteObjectDefinitionQuery(ParameterizedQuery query, IDbExecutor executor)
	{
		return executor.ExecuteScalarAsync<string>(query.Query, query.Parameters);
	}

	protected virtual IEnumerable<ParameterizedQuery> GetParameterizedQueriesForObject(ObjectSelector objectSelector)
	{
		return objectSelector.ObjectType switch
		{
			TopLevelObjectType.Database => QueryProvider.ObjectDefinitionQueries.GetDatabaseDefinitionQuery(objectSelector), 
			TopLevelObjectType.Schema => QueryProvider.ObjectDefinitionQueries.GetSchemaDefinitionQuery(objectSelector), 
			TopLevelObjectType.Table => QueryProvider.ObjectDefinitionQueries.GetTableDefinitionQuery(objectSelector), 
			TopLevelObjectType.View => QueryProvider.ObjectDefinitionQueries.GetViewDefinitionQuery(objectSelector), 
			TopLevelObjectType.MaterializedView => QueryProvider.ObjectDefinitionQueries.GetMaterializedViewDefinitionQueries(objectSelector), 
			TopLevelObjectType.Procedure => QueryProvider.ObjectDefinitionQueries.GetProcedureDefinitionQuery(objectSelector), 
			TopLevelObjectType.Function => QueryProvider.ObjectDefinitionQueries.GetFunctionDefinitionQuery(objectSelector), 
			TopLevelObjectType.Sequence => QueryProvider.ObjectDefinitionQueries.GetSequenceDefinitionQuery(objectSelector), 
			TopLevelObjectType.TableType => QueryProvider.ObjectDefinitionQueries.GetTableTypeDefinitionQuery(objectSelector), 
			TopLevelObjectType.Trigger => QueryProvider.ObjectDefinitionQueries.GetTriggerDefinitionQuery(objectSelector), 
			_ => Array.Empty<ParameterizedQuery>(), 
		};
	}

	private static ObjectDefinitionInternalResult CreateErrorResult(ObjectSelector objectSelector, string errorMessage)
	{
		return new ObjectDefinitionInternalResult
		{
			ObjectSelector = objectSelector,
			DdlStatement = "",
			Success = false,
			ErrorMessage = errorMessage
		};
	}
}
