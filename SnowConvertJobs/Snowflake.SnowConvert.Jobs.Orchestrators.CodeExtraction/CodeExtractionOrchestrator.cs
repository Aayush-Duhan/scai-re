using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mobilize.Common.TelemetryMonitor.Interfaces;
using Snowflake.SnowConvert.CodeUnitRegistry.Models;
using Snowflake.SnowConvert.CodeUnitRegistry.Services;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Models;
using Snowflake.SnowConvert.Databases.Abstractions.Operations;
using Snowflake.SnowConvert.Databases.Core.Identifiers;
using Snowflake.SnowConvert.Databases.Factory;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeExtraction.Models;
using Snowflake.SnowConvert.Jobs.Services.Credentials;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Snowflake.SnowConvert.Jobs.Services.FileManagement;
using Snowflake.SnowConvert.Jobs.Services.Project;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.CodeExtraction;

[ExcludeFromCodeCoverage]
public class CodeExtractionOrchestrator : JobOrchestratorBase<CodeExtractionOptions, CodeExtractionResult, CodeExtractionStateData>, ICodeExtractionOrchestrator, IJobOrchestrator<CodeExtractionOptions, CodeExtractionResult, CodeExtractionStateData>
{
	private readonly IObjectDefinitionFileManager fileManager;

	private readonly IDatabaseOperationsFactory dbOperationsFactory;

	private readonly IProjectService projectService;

	private readonly ICodeUnitRegistryService codeUnitRegistryService;

	private const string EmptyCodeExtraction = "EmptyCodeExtraction";

	public override string JobType => "Code Extraction";

	public CodeExtractionOrchestrator(IJobManager<CodeExtractionResult, CodeExtractionStateData> jobManager, IDatabaseOperationsFactory dbOperationsFactory, IObjectDefinitionFileManager fileManager, ICredentialsManager credentialsManager, ITelemetryService telemetryService, IProjectService projectService, ICodeUnitRegistryService codeUnitRegistryService, ILogger<CodeExtractionOrchestrator>? logger = null)
		: base(jobManager, credentialsManager, telemetryService, (ILogger<JobOrchestratorBase<CodeExtractionOptions, CodeExtractionResult, CodeExtractionStateData>>?)logger)
	{
		this.fileManager = fileManager;
		this.dbOperationsFactory = dbOperationsFactory;
		this.projectService = projectService;
		this.codeUnitRegistryService = codeUnitRegistryService;
	}

	protected override object GetTelemetryJobCompletedStatePayload(CodeExtractionResult result)
	{
		return new
		{
			StartTime = result.StartTime,
			EndTime = result.EndTime,
			Units = result.Units,
			Errors = result.Errors,
			ExecutionTimeInMilliseconds = result.ExecutionTimeInMilliseconds,
			Status = result.Status.ToString()
		};
	}

	protected override async Task<CodeExtractionResult> StartJobAsync(CodeExtractionOptions options, JobContext<CodeExtractionStateData> jobContext)
	{
		_ = 1;
		try
		{
			string connectionString = await CredentialsManager.LoadConnectionStringAsync(new QualifiedCredentialsId
			{
				Id = options.CredentialsId,
				DbType = options.DatabaseType
			});
			ISourceDatabaseOperations dbOperations = dbOperationsFactory.CreateSourceOperations(options.DatabaseType, connectionString, jobContext.CancellationToken);
			return await ExtractObjectDefinitions(options, dbOperations, jobContext);
		}
		catch (Exception ex)
		{
			jobContext.ReportFailure(ex.Message);
			throw;
		}
	}

	protected override Task OnLocalJobCompletedAsync(CodeExtractionResult result, CodeExtractionOptions options, JobContext<CodeExtractionStateData> jobContext)
	{
		if (!projectService.IsStateManagementEnabled(options.OutputPath))
		{
			Logger.LogDebug("State management skipped: not enabled for this project");
			return Task.CompletedTask;
		}
		string projectRoot = projectService.FindProjectRoot(options.OutputPath);
		List<CodeUnitStateData> list = new List<CodeUnitStateData>();
		foreach (ObjectFileResult extractedObjectFile in result.ExtractedObjectFiles)
		{
			if (extractedObjectFile.Selector == null)
			{
				Logger.LogWarning("Skipping code unit state creation for object '{ObjectName}' as selector is null.", extractedObjectFile.ObjectName);
				continue;
			}
			CodeUnitStateData item = new CodeUnitStateData
			{
				Database = (extractedObjectFile.Selector.ParentDatabase ?? "unknown"),
				SchemaName = (extractedObjectFile.Selector.ParentSchema ?? "unknown"),
				ObjectType = extractedObjectFile.Selector.ObjectType.ToJsonString(),
				RawName = extractedObjectFile.Selector.ObjectName,
				SourcePath = extractedObjectFile.FilePath,
				SourceId = options.SourceId,
				ExtractionStatus = (extractedObjectFile.Success ? CodeUnitStatus.Completed.ToJsonString() : CodeUnitStatus.Failed.ToJsonString())
			};
			list.Add(item);
		}
		if (list.Count > 0)
		{
			codeUnitRegistryService.UpsertStateDocumentBatch(projectRoot, list);
			Logger.LogInformation("Updated state for {Count} code units", list.Count);
		}
		return Task.CompletedTask;
	}

	private async Task<CodeExtractionResult> ExtractObjectDefinitions(CodeExtractionOptions options, ISourceDatabaseOperations dbOperations, JobContext<CodeExtractionStateData> jobContext)
	{
		CodeExtractionResult result = InitializeExtractionResult(options.ObjectDefinitionSelectors);
		if (options.ObjectDefinitionSelectors.Length == 0)
		{
			FinalizeExtractionResult(result);
			TelemetryService.TrackEvent("EmptyCodeExtraction", result, jobContext.JobTags);
			return result;
		}
		await PrepareObjectDefinitionExtraction(options);
		await ProcessObjectDefinitionSelectors(options, dbOperations, result.ExtractedObjectFiles, jobContext);
		result.Errors = result.ExtractedObjectFiles.Count((ObjectFileResult r) => !r.Success);
		if (result.Errors > 0)
		{
			TelemetryService.TrackMetric("jobErrors", result.Errors, jobContext.JobTags);
		}
		FinalizeExtractionResult(result);
		return result;
	}

	private async Task ProcessObjectDefinitionSelectors(CodeExtractionOptions options, ISourceDatabaseOperations dbOperations, List<ObjectFileResult> results, JobContext<CodeExtractionStateData> jobContext)
	{
		ObjectSelector[] objectDefinitionSelectors = options.ObjectDefinitionSelectors;
		foreach (ObjectSelector selector in objectDefinitionSelectors)
		{
			ObjectFileResult objectFileResult = await ProcessSingleObjectDefinition(selector, options, dbOperations);
			results.Add(objectFileResult);
			if (objectFileResult.Success || options.ContinueOnError)
			{
				SendProgressUpdate(jobContext, objectFileResult.Success);
				continue;
			}
			break;
		}
	}

	private async Task PrepareObjectDefinitionExtraction(CodeExtractionOptions options)
	{
		if (string.IsNullOrWhiteSpace(options.OutputPath))
		{
			throw new ArgumentException("OutputPath is required for object definition extraction");
		}
		await fileManager.EnsureDirectoryStructureAsync(options.OutputPath);
	}

	private async Task<ObjectFileResult> ProcessSingleObjectDefinition(ObjectSelector selector, CodeExtractionOptions options, ISourceDatabaseOperations dbOperations)
	{
		_ = 1;
		try
		{
			ObjectDefinitionInternalResult objectDefinitionInternalResult = await dbOperations.ObjectDefinitions.GetObjectDefinitionAsync(selector);
			if (!objectDefinitionInternalResult.Success)
			{
				return CreateErrorResult(selector, options.OutputPath, objectDefinitionInternalResult.ErrorMessage, options.DatabaseType);
			}
			return await fileManager.WriteObjectDefinitionToFileAsync(objectDefinitionInternalResult, options.OutputPath, options.DatabaseType, options.IncludeUseDatabasePrefix);
		}
		catch (Exception ex)
		{
			return CreateErrorResult(selector, options.OutputPath, ex.Message, options.DatabaseType);
		}
	}

	private ObjectFileResult CreateErrorResult(ObjectSelector selector, string outputPath, string? errorMessage, DbType dbType)
	{
		return new ObjectFileResult
		{
			ObjectName = SqlIdentifiers.GetFullyQualifiedName(selector, dbType),
			ObjectType = selector.ObjectType,
			FilePath = fileManager.GetExpectedFilePath(selector, outputPath),
			Success = false,
			ErrorMessage = errorMessage
		};
	}

	private static CodeExtractionResult InitializeExtractionResult(ObjectSelector[] selectors)
	{
		return new CodeExtractionResult
		{
			ExtractedObjectFiles = new List<ObjectFileResult>(),
			StartTime = DateTime.UtcNow,
			Units = selectors.Length,
			Errors = 0,
			Status = JobStatus.InProgress
		};
	}

	private static void FinalizeExtractionResult(CodeExtractionResult result)
	{
		result.EndTime = DateTime.UtcNow;
		result.Status = JobStatus.Finished;
		result.ExecutionTimeInMilliseconds = (int)result.EndTime.Subtract(result.StartTime).TotalMilliseconds;
	}

	private static void SendProgressUpdate(JobContext<CodeExtractionStateData> jobContext, bool successfullyExtracted)
	{
		jobContext.ReportProgress(delegate(JobState<CodeExtractionStateData> prevState)
		{
			JobState<CodeExtractionStateData> jobState = prevState.Clone();
			if (successfullyExtracted)
			{
				jobState.Data.ExtractedElements++;
			}
			else
			{
				jobState.Data.FailedElements++;
			}
			int num = jobState.Data.ExtractedElements + jobState.Data.FailedElements;
			if (jobState.Data.TotalElements > 0)
			{
				jobState.Percentage = (int)Math.Round((double)num * 100.0 / (double)jobState.Data.TotalElements);
			}
			else
			{
				jobState.Percentage = 0f;
			}
			return jobState;
		});
	}

	public override CodeExtractionStateData CreateInitialState(CodeExtractionOptions options)
	{
		CodeExtractionStateData obj = new CodeExtractionStateData
		{
			ExtractedElements = 0,
			FailedElements = 0
		};
		ObjectSelector[] objectDefinitionSelectors = options.ObjectDefinitionSelectors;
		obj.TotalElements = ((objectDefinitionSelectors != null) ? objectDefinitionSelectors.Length : 0);
		return obj;
	}
}
