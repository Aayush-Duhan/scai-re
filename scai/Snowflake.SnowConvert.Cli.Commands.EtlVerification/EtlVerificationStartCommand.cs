using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Cli.Console.Writers;
using Snowflake.SnowConvert.Cli.Services.Connection;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Storage;
using Snowflake.SnowConvert.Jobs.Services.FileManagement;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Cli.Commands.EtlVerification;

public class EtlVerificationStartCommand : AsyncJobCommandBase<AiVerificationStartingOptions, AiVerificationLoadingOptions, AiVerificationStateData, AiVerificationStateData, EtlVerificationStartSettings>
{
	private readonly IAiVerificationOrchestrator aiVerificationOrchestrator;

	private readonly IConnectionResolver connectionResolver;

	private readonly AiVerificationJobStorageHelper storageHelper;

	private readonly IDisclaimerWriter disclaimerWriter;

	private readonly IFileSystemService fileSystemService;

	private string? resolvedCredentialsId;

	private bool watch;

	private AiVerificationStartingOptions? currentOptions;

	protected override bool ShouldWatch => watch;

	public EtlVerificationStartCommand(CommandDependencies dependencies, IAiVerificationOrchestrator orchestrator, IResultWriter<AiVerificationStartingOptions, AiVerificationStateData> writer, IConnectionResolver connectionResolver, AiVerificationJobStorageHelper storageHelper, IDisclaimerWriter disclaimerWriter, IFileSystemService fileSystemService)
		: base((IAsyncJobOrchestrator<AiVerificationStartingOptions, AiVerificationLoadingOptions, AiVerificationStateData, AiVerificationStateData>)orchestrator, writer, dependencies)
	{
		aiVerificationOrchestrator = orchestrator;
		this.connectionResolver = connectionResolver;
		this.storageHelper = storageHelper;
		this.disclaimerWriter = disclaimerWriter;
		this.fileSystemService = fileSystemService;
	}

	protected override bool IsRemoteJobCreated(JobState<AiVerificationStateData> state)
	{
		if (state.Data != null)
		{
			return state.Data.Status != JobStatus.Pending;
		}
		return false;
	}

	protected override async Task<Result> PrepareExecutionAsync(EtlVerificationStartSettings settings)
	{
		if (!disclaimerWriter.ShowDisclaimersAndPrompt(settings.AcceptDisclaimers))
		{
			return Result.Failure("AIV0020");
		}
		watch = settings.Watch;
		Result<string> result = await connectionResolver.ResolveConnectionIdAsync(settings.ConnectionName, DbType.Snowflake);
		if (!result.Ok)
		{
			return Result.Failure(result.Error);
		}
		resolvedCredentialsId = result.Data;
		Result<bool> result2 = await aiVerificationOrchestrator.IsEtlVerificationEnabledAsync(resolvedCredentialsId);
		if (!result2.Ok)
		{
			Logger.LogError("Failed to check ETL verification capabilities: {Error}", result2.Error?.Message);
			return Result.Failure(result2.Error);
		}
		if (!result2.Data)
		{
			Logger.LogError("ETL verification is not enabled for this Snowflake account");
			return Result.Failure("ETL0008");
		}
		Logger.LogInformation("ETL verification is enabled for this account");
		return Result.Success();
	}

	protected override Result<AiVerificationStartingOptions> BuildOptions(EtlVerificationStartSettings settings)
	{
		if (base.ProjectMetadata == null || base.ProjectRoot == null)
		{
			Logger.LogError("ETL Verification failed: Project root or metadata not found");
			return Result<AiVerificationStartingOptions>.Failure("PRJ0013");
		}
		string text = settings.Target.ToUpperInvariant();
		if (text != "DBT" && text != "SNOWFLAKE")
		{
			Logger.LogError("ETL Verification failed: Invalid target {Target}. Must be 'dbt' or 'snowflake'", settings.Target);
			return Result<AiVerificationStartingOptions>.Failure("ETL0007");
		}
		string text2 = ((text == "DBT") ? "DBT" : "SNOWFLAKE");
		string text3 = settings.EtlSourcePath ?? base.ProjectMetadata.EtlSourcePath;
		if (string.IsNullOrEmpty(text3))
		{
			Logger.LogError("ETL Verification failed: ETL source path not configured");
			return Result<AiVerificationStartingOptions>.Failure("ETL0003");
		}
		if (!fileSystemService.DirectoryExists(text3))
		{
			Logger.LogError("ETL Verification failed: ETL source path not found at {Path}", text3);
			return Result<AiVerificationStartingOptions>.Failure("ETL0004");
		}
		string text4 = Path.Combine(Path.Combine(base.ProjectRoot, "converted"), "Output", "SnowConvert", "ETL");
		if (!fileSystemService.DirectoryExists(text4))
		{
			Logger.LogError("ETL Verification failed: ETL output directory not found at {Path}", text4);
			return Result<AiVerificationStartingOptions>.Failure("ETL0005");
		}
		string targetCodeDirectoryPath = Path.Combine(base.ProjectRoot, "ai-verification-etl");
		List<AiVerificationCodeUnit> selectedObjects = new List<AiVerificationCodeUnit>();
		string text5;
		if (fileSystemService.GetFiles(text3, "*.dtsx", SearchOption.AllDirectories).Length != 0)
		{
			text5 = "SSIS";
		}
		else
		{
			if (fileSystemService.GetFiles(text3, "*.xml", SearchOption.AllDirectories).Length == 0)
			{
				Logger.LogError("ETL Verification failed: Could not determine ETL source dialect from path {Path}", text3);
				return Result<AiVerificationStartingOptions>.Failure("ETL0006");
			}
			text5 = "INFORMATICA";
		}
		Logger.LogInformation("ETL Verification using ETL source dialect: {EtlSourceDialect}, ETL target dialect: {EtlTargetDialect}", text5, text2);
		string sourceDialectString = GetSourceDialectString(base.ProjectMetadata.SourceDialect);
		if (sourceDialectString == null)
		{
			Logger.LogError("ETL Verification failed: Unsupported project source dialect {Dialect}", base.ProjectMetadata.SourceDialect);
			return Result<AiVerificationStartingOptions>.Failure(Result.CreateError("UNSUPPORTED_SOURCE_DIALECT", $"Source dialect '{base.ProjectMetadata.SourceDialect}' is not supported for ETL verification."));
		}
		return Result<AiVerificationStartingOptions>.Success(currentOptions = new AiVerificationStartingOptions
		{
			ProjectGuid = base.ProjectMetadata.ProjectId,
			CredentialsId = resolvedCredentialsId,
			SourceCodeDirectoryPath = text3,
			ConvertedCodeDirectoryPath = text4,
			TargetCodeDirectoryPath = targetCodeDirectoryPath,
			SelectedObjects = selectedObjects,
			SourceDialect = sourceDialectString,
			ExcludedObjects = new List<string>(),
			JobType = "ETL_VERIFICATION",
			Watch = false,
			ProjectRootPath = base.ProjectRoot,
			SpecFilePath = settings.SpecFilePath,
			EtlSourceDialect = text5,
			EtlTargetDialect = text2,
			MaxRetriesNode = settings.MaxRetriesNode,
			MaxRetriesProject = settings.MaxRetriesProject
		});
	}

	protected override void OnJobInfoAvailable(string remoteJobId, AiVerificationStateData initialState)
	{
		if (Writer is AiVerificationWriter aiVerificationWriter)
		{
			aiVerificationWriter.WriteInitialJobInfo(initialState);
		}
	}

	protected override async Task OnJobStartedAsync(string migrationProjectId, string jobId, AiVerificationStartingOptions options)
	{
		if (string.IsNullOrEmpty(options.ProjectRootPath))
		{
			Logger.LogDebug("Project root path not set, skipping job persistence");
			return;
		}
		Result result = await storageHelper.SaveJobAsync(options.ProjectRootPath, migrationProjectId, jobId, options, JobStatus.Pending);
		if (!result.Ok)
		{
			Logger.LogWarning("Job started but persistence failed: {Error}. Job cannot be resumed if interrupted.", result.Error?.Message);
		}
	}

	protected override async Task OnJobCompletedAsync(string migrationProjectId, string jobId, JobResult<AiVerificationStateData> result)
	{
		if (currentOptions == null || string.IsNullOrEmpty(currentOptions.ProjectRootPath))
		{
			Logger.LogDebug("Project root path not set, skipping job status update");
			return;
		}
		JobStatus status = ((!result.Ok) ? JobStatus.Failed : (result.Data?.Status ?? JobStatus.Finished));
		Result result2 = await storageHelper.UpdateJobStatusAsync(currentOptions.ProjectRootPath, migrationProjectId, jobId, status, DateTime.UtcNow);
		if (!result2.Ok)
		{
			Logger.LogWarning("Failed to update job status in storage: {Error}", result2.Error?.Message);
		}
	}

	protected override string GetRemoteJobId(JobState<AiVerificationStateData> state)
	{
		return state.Data?.Id ?? throw new InvalidOperationException("Remote job ID not found in state");
	}

	protected override AiVerificationLoadingOptions CreateLoadingOptions(AiVerificationStartingOptions options, string remoteJobId)
	{
		return new AiVerificationLoadingOptions
		{
			JobId = remoteJobId,
			CredentialsId = options.CredentialsId,
			ProjectGuid = options.ProjectGuid,
			SourceCodeDirectoryPath = options.SourceCodeDirectoryPath,
			ConvertedCodeDirectoryPath = options.ConvertedCodeDirectoryPath,
			TargetCodeDirectoryPath = options.TargetCodeDirectoryPath,
			SelectedObjects = options.SelectedObjects
		};
	}

	protected override void ProcessStateChanged(JobState<AiVerificationStateData> state)
	{
	}

	private static string? GetSourceDialectString(SourceDialect dialect)
	{
		return dialect switch
		{
			SourceDialect.SqlServer => "MS_SQL_SERVER", 
			SourceDialect.Redshift => "REDSHIFT", 
			SourceDialect.Teradata => "TERADATA", 
			SourceDialect.Oracle => "ORACLE", 
			SourceDialect.BigQuery => "BIGQUERY", 
			_ => null, 
		};
	}
}
