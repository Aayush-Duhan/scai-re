using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mobilize.Common.TelemetryMonitor.Interfaces;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Models;
using Snowflake.SnowConvert.Databases.Abstractions.Operations;
using Snowflake.SnowConvert.Databases.Factory;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeExtraction.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.MetadataExtraction.Models;
using Snowflake.SnowConvert.Jobs.Services.Credentials;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.MetadataExtraction;

public class MetadataExtractionOrchestrator : JobOrchestratorBase<MetadataExtractionOptions, MetadataExtractionResult, MetadataExtractionStateData>, IMetadataExtractionOrchestrator, IJobOrchestrator<MetadataExtractionOptions, MetadataExtractionResult, MetadataExtractionStateData>
{
	private readonly IDatabaseOperationsFactory dbOperationsFactory;

	public override string JobType => "Metadata Extraction";

	public MetadataExtractionOrchestrator(IJobManager<MetadataExtractionResult, MetadataExtractionStateData> jobManager, IDatabaseOperationsFactory dbOperationsFactory, ICredentialsManager credentialsManager, ITelemetryService telemetryService)
		: base(jobManager, credentialsManager, telemetryService, (ILogger<JobOrchestratorBase<MetadataExtractionOptions, MetadataExtractionResult, MetadataExtractionStateData>>?)null)
	{
		this.dbOperationsFactory = dbOperationsFactory;
	}

	protected override void OnInitializeTelemetryServiceTags(string migrationProjectId, JobContext<MetadataExtractionStateData> jobContext, MetadataExtractionOptions options)
	{
		TelemetryService.CommonTags["databaseType"] = options.DatabaseType.ToString();
	}

	protected override object GetTelemetryJobInitialStatePayload(JobContext<MetadataExtractionStateData> jobContext)
	{
		return new { };
	}

	protected override object GetTelemetryJobCompletedStatePayload(MetadataExtractionResult result)
	{
		return new
		{
			StartTime = result.StartTime,
			EndTime = result.EndTime,
			Units = result.Units,
			Errors = result.Errors,
			ExecutionTimeInMilliseconds = result.ExecutionTimeInMilliseconds,
			Status = result.Status.ToString(),
			ObjectTypeExtractionResults = result.ObjectTypeExtractionResults
		};
	}

	protected override async Task<MetadataExtractionResult> StartJobAsync(MetadataExtractionOptions options, JobContext<MetadataExtractionStateData> jobContext)
	{
		string connectionString = await CredentialsManager.LoadConnectionStringAsync(new QualifiedCredentialsId
		{
			Id = options.CredentialsId,
			DbType = options.DatabaseType
		});
		ISourceDatabaseOperations dbOperations = dbOperationsFactory.CreateSourceOperations(options.DatabaseType, connectionString, jobContext.CancellationToken);
		return await ExtractMetadata(options, dbOperations, jobContext);
	}

	private async Task<MetadataExtractionResult> ExtractMetadata(MetadataExtractionOptions options, ISourceDatabaseOperations dbOperations, JobContext<MetadataExtractionStateData> jobContext)
	{
		TopLevelObjectType[] source = options.ObjectTypes ?? Enum.GetValues<TopLevelObjectType>();
		IReadOnlySet<TopLevelObjectType> supportedTypes = dbOperations.Metadata.SupportedObjectTypes;
		TopLevelObjectType[] objectTypes = source.Where((TopLevelObjectType ot) => supportedTypes.Contains(ot)).ToArray();
		MetadataExtractionResult result = new MetadataExtractionResult
		{
			Results = new List<ObjectMetadataDto>(),
			StartTime = DateTime.UtcNow,
			Status = JobStatus.InProgress,
			Units = objectTypes.Length,
			Errors = 0
		};
		int processedObjectTypes = 0;
		TopLevelObjectType[] array = objectTypes;
		foreach (TopLevelObjectType objectType in array)
		{
			try
			{
				int extractedObjectsCount = await ProcessSingleObjectType(objectType, options, dbOperations, result, jobContext);
				processedObjectTypes++;
				SendProgressUpdate(jobContext, objectType, processedObjectTypes, objectTypes.Length, extractedObjectsCount);
			}
			catch (Exception)
			{
				result.Errors++;
				processedObjectTypes++;
				SendProgressUpdate(jobContext, objectType, processedObjectTypes, objectTypes.Length, 0);
			}
		}
		result.EndTime = DateTime.UtcNow;
		result.Status = JobStatus.Finished;
		result.ExecutionTimeInMilliseconds = (int)result.EndTime.Subtract(result.StartTime).TotalMilliseconds;
		return result;
	}

	private static async Task<int> ProcessSingleObjectType(TopLevelObjectType objectType, MetadataExtractionOptions options, ISourceDatabaseOperations dbOperations, MetadataExtractionResult result, JobContext<MetadataExtractionStateData> jobContext)
	{
		try
		{
			IEnumerable<ObjectMetadataDto> enumerable = await ExtractObjectMetadataAsync(objectType, dbOperations, options);
			HandleObjectTypeSuccess(objectType, enumerable.Count(), result);
			result.Results.AddRange(enumerable);
			return enumerable.Count();
		}
		catch (Exception ex)
		{
			result.Errors++;
			HandleObjectTypeError(objectType, ex.Message, result);
			return 0;
		}
	}

	private static void HandleObjectTypeSuccess(TopLevelObjectType objectType, int extractedCount, MetadataExtractionResult result)
	{
		ObjectTypeExtractionResult item = new ObjectTypeExtractionResult
		{
			ObjectType = objectType,
			Extracted = true,
			ExtractedCount = extractedCount,
			ErrorMessage = null
		};
		result.ObjectTypeExtractionResults.Add(item);
	}

	private static void HandleObjectTypeError(TopLevelObjectType objectType, string errorMessage, MetadataExtractionResult result)
	{
		ObjectTypeExtractionResult item = new ObjectTypeExtractionResult
		{
			ObjectType = objectType,
			Extracted = false,
			ExtractedCount = 0,
			ErrorMessage = errorMessage
		};
		result.ObjectTypeExtractionResults.Add(item);
	}

	private static Task<IEnumerable<ObjectMetadataDto>> ExtractObjectMetadataAsync(TopLevelObjectType objectType, ISourceDatabaseOperations dbOperations, MetadataExtractionOptions options)
	{
		List<string> schemaFilters = options.SchemaFilters;
		List<string> databaseFilters = options.DatabaseFilters;
		return objectType switch
		{
			TopLevelObjectType.Database => (options.DatabaseType == DbType.Snowflake) ? dbOperations.Metadata.GetDatabasesWithFilterAsync(options.DatabaseFilterCriteria) : dbOperations.Metadata.GetDatabasesAsync(databaseFilters), 
			TopLevelObjectType.Schema => dbOperations.Metadata.GetSchemasAsync(databaseFilters), 
			TopLevelObjectType.Table => dbOperations.Metadata.GetTablesAsync(schemaFilters), 
			TopLevelObjectType.View => dbOperations.Metadata.GetViewsAsync(schemaFilters), 
			TopLevelObjectType.MaterializedView => dbOperations.Metadata.GetMaterializedViewsAsync(schemaFilters), 
			TopLevelObjectType.Stage => dbOperations.Metadata.GetStagesAsync(schemaFilters, databaseFilters), 
			TopLevelObjectType.Procedure => dbOperations.Metadata.GetProceduresAsync(schemaFilters), 
			TopLevelObjectType.Function => dbOperations.Metadata.GetFunctionsAsync(schemaFilters), 
			TopLevelObjectType.Sequence => dbOperations.Metadata.GetSequencesAsync(schemaFilters), 
			TopLevelObjectType.TableType => dbOperations.Metadata.GetTableTypesAsync(schemaFilters), 
			TopLevelObjectType.Trigger => dbOperations.Metadata.GetTriggersAsync(schemaFilters), 
			TopLevelObjectType.UdfHelper => Task.FromResult(Enumerable.Empty<ObjectMetadataDto>()), 
			TopLevelObjectType.Other => Task.FromResult(Enumerable.Empty<ObjectMetadataDto>()), 
			_ => throw new ArgumentOutOfRangeException("objectType", objectType, null), 
		};
	}

	private static void SendProgressUpdate(JobContext<MetadataExtractionStateData> jobContext, TopLevelObjectType objectType, int processedObjectTypes, int totalObjectTypes, int extractedObjectsCount)
	{
		jobContext.ReportProgress(delegate(JobState<MetadataExtractionStateData> prevState)
		{
			JobState<MetadataExtractionStateData> jobState = prevState.Clone();
			switch (objectType)
			{
			case TopLevelObjectType.Database:
				jobState.Data.ExtractedDatabases += extractedObjectsCount;
				break;
			case TopLevelObjectType.Schema:
				jobState.Data.ExtractedSchemas += extractedObjectsCount;
				break;
			case TopLevelObjectType.Table:
				jobState.Data.ExtractedTables += extractedObjectsCount;
				break;
			case TopLevelObjectType.View:
				jobState.Data.ExtractedViews += extractedObjectsCount;
				break;
			case TopLevelObjectType.MaterializedView:
				jobState.Data.ExtractedMaterializedViews += extractedObjectsCount;
				break;
			case TopLevelObjectType.Procedure:
				jobState.Data.ExtractedProcedures += extractedObjectsCount;
				break;
			case TopLevelObjectType.Function:
				jobState.Data.ExtractedFunctions += extractedObjectsCount;
				break;
			}
			jobState.Percentage = ((totalObjectTypes > 0) ? ((int)Math.Round((double)processedObjectTypes * 100.0 / (double)totalObjectTypes)) : 0);
			return jobState;
		});
	}

	public override MetadataExtractionStateData CreateInitialState(MetadataExtractionOptions options)
	{
		return new MetadataExtractionStateData
		{
			ExtractedDatabases = 0,
			ExtractedSchemas = 0,
			ExtractedTables = 0,
			ExtractedViews = 0,
			ExtractedMaterializedViews = 0,
			ExtractedProcedures = 0,
			ExtractedFunctions = 0
		};
	}
}
