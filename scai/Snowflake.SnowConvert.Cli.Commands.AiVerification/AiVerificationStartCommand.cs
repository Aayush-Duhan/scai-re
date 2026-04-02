using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Cli.Console.Writers;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Storage;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Utils;
using Snowflake.SnowConvert.Jobs.Services.Credentials;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Snowflake.SnowConvert.Jobs.Services.Project;
using Snowflake.SnowConvert.Results;
using Snowflake.SnowConvertDesktop.Common.Utils;

namespace Snowflake.SnowConvert.Cli.Commands.AiVerification;

public class AiVerificationStartCommand : AsyncJobCommandBase<AiVerificationStartingOptions, AiVerificationLoadingOptions, AiVerificationStateData, AiVerificationStateData, AiVerificationStartSettings>
{
	private readonly AiVerificationJobStorageHelper storageHelper;

	private readonly IDisclaimerWriter disclaimerWriter;

	private readonly ITomlCredentialsManager credentialsManager;

	private bool watch;

	private AiVerificationStartingOptions? currentOptions;

	protected override SnowflakeConnectionRequirements SnowflakeRequirements
	{
		get
		{
			SnowflakeConnectionRequirements snowflakeConnectionRequirements = new SnowflakeConnectionRequirements();
			snowflakeConnectionRequirements.IsRequired = true;
			snowflakeConnectionRequirements.RequiredFieldsByAuthMethod = SnowflakeConnectionRequirements.BuildRequiredFieldsByAuthMethod(new global::_003C_003Ez__ReadOnlyArray<SnowflakeAuthMethod>(new SnowflakeAuthMethod[2]
			{
				SnowflakeAuthMethod.Standard,
				SnowflakeAuthMethod.ProgrammaticAccessToken
			}), new global::_003C_003Ez__ReadOnlyArray<SnowflakeCredentialField>(new SnowflakeCredentialField[3]
			{
				SnowflakeCredentialField.Account,
				SnowflakeCredentialField.Username,
				SnowflakeCredentialField.Warehouse
			}), SnowflakeConnectionRequirements.DefaultAuthMethodFields());
			return snowflakeConnectionRequirements;
		}
	}

	protected override bool ShouldWatch => watch;

	public AiVerificationStartCommand(CommandDependencies dependencies, IAiVerificationOrchestrator orchestrator, IResultWriter<AiVerificationStartingOptions, AiVerificationStateData> writer, AiVerificationJobStorageHelper storageHelper, IDisclaimerWriter disclaimerWriter, ITomlCredentialsManager credentialsManager)
		: base((IAsyncJobOrchestrator<AiVerificationStartingOptions, AiVerificationLoadingOptions, AiVerificationStateData, AiVerificationStateData>)orchestrator, writer, dependencies)
	{
		this.storageHelper = storageHelper;
		this.disclaimerWriter = disclaimerWriter;
		this.credentialsManager = credentialsManager;
	}

	protected override bool IsRemoteJobCreated(JobState<AiVerificationStateData> state)
	{
		if (state.Data != null)
		{
			return state.Data.Status != JobStatus.Pending;
		}
		return false;
	}

	protected override async Task<Result> PrepareExecutionAsync(AiVerificationStartSettings settings)
	{
		watch = settings.Watch;
		Logger.LogDebug("Checking AI verification availability for connection {ConnectionId}", base.ResolvedSnowflakeConnectionId);
		QualifiedCredentialsId qualifiedId = new QualifiedCredentialsId
		{
			DbType = DbType.Snowflake,
			Id = base.ResolvedSnowflakeConnectionId
		};
		DbCredentials dbCredentials = await credentialsManager.LoadCredentialsAsync(qualifiedId);
		if (dbCredentials == null)
		{
			Logger.LogError("Failed to load credentials for connection {ConnectionId}", base.ResolvedSnowflakeConnectionId);
			return Result.Failure("CNX0011", ("connectionId", base.ResolvedSnowflakeConnectionId));
		}
		MaybeError<string> maybeError = await credentialsManager.CheckAIVerificationAvailabilityAsync(dbCredentials);
		if (maybeError.Error != null)
		{
			Logger.LogError("AI verification is not available: {Error}", maybeError.Error);
			return Result.Failure("AIV0021");
		}
		Logger.LogDebug("AI verification availability check passed");
		if (!disclaimerWriter.ShowDisclaimersAndPrompt(settings.AcceptDisclaimers))
		{
			return Result.Failure("AIV0020");
		}
		return Result.Success();
	}

	protected override Result<AiVerificationStartingOptions> BuildOptions(AiVerificationStartSettings settings)
	{
		if (base.ProjectMetadata == null || base.ProjectRoot == null)
		{
			Logger.LogError("AI code conversion failed: Project root or metadata not found");
			return Result<AiVerificationStartingOptions>.Failure("PRJ0013");
		}
		ProjectPaths.GetAiVerificationPaths(base.ProjectRoot).Deconstruct(out string SourceCodePath, out string ConvertedCodePath, out string AiVerificationOutputPath);
		string sourceCodeDirectoryPath = SourceCodePath;
		string text = ConvertedCodePath;
		string targetCodeDirectoryPath = AiVerificationOutputPath;
		List<AiVerificationCodeUnit> list = ParseSelectedObjects(settings.Objects, text);
		if (list.Count == 0)
		{
			if (Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Utils.FileSystemUtils.FindTopLevelCodeUnitsReport(text) == null)
			{
				string convertedReportsPath = ProjectPaths.GetConvertedReportsPath(base.ProjectRoot);
				return Result<AiVerificationStartingOptions>.Failure("AIV0018", ("path", convertedReportsPath));
			}
			return Result<AiVerificationStartingOptions>.Failure("AIV0019", ("details", "No code units found in TopLevelCodeUnits report."));
		}
		string sourceDialectString = GetSourceDialectString(base.ProjectMetadata.SourceDialect);
		if (sourceDialectString == null)
		{
			Logger.LogError("AI code conversion failed: Unsupported source dialect {Dialect}", base.ProjectMetadata.SourceDialect);
			TelemetryService.TrackEvent("AiVerification_UnsupportedDialect", new
			{
				Dialect = base.ProjectMetadata.SourceDialect.ToString()
			});
			return Result<AiVerificationStartingOptions>.Failure("AIV0005", ("dialect", base.ProjectMetadata.SourceDialect.ToString()));
		}
		if (!string.IsNullOrEmpty(settings.InstructionsFilePath) && !File.Exists(settings.InstructionsFilePath))
		{
			Logger.LogError("AI code conversion failed: Instructions file not found at {Path}", settings.InstructionsFilePath);
			return Result<AiVerificationStartingOptions>.Failure("PRJ0016", ("path", settings.InstructionsFilePath));
		}
		return Result<AiVerificationStartingOptions>.Success(currentOptions = new AiVerificationStartingOptions
		{
			ProjectGuid = base.ProjectMetadata.ProjectId,
			CredentialsId = base.ResolvedSnowflakeConnectionId,
			SourceCodeDirectoryPath = sourceCodeDirectoryPath,
			ConvertedCodeDirectoryPath = text,
			TargetCodeDirectoryPath = targetCodeDirectoryPath,
			SelectedObjects = list,
			SourceDialect = sourceDialectString,
			ExcludedObjects = new List<string>(),
			JobType = "DDL_VERIFICATION",
			Watch = false,
			ProjectRootPath = base.ProjectRoot,
			SpecFilePath = settings.InstructionsFilePath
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
		else
		{
			Logger.LogDebug("Job {JobId} saved to storage", jobId);
		}
	}

	protected override async Task OnJobCompletedAsync(string migrationProjectId, string jobId, JobResult<AiVerificationStateData> result)
	{
		if (currentOptions == null || string.IsNullOrEmpty(currentOptions.ProjectRootPath))
		{
			Logger.LogDebug("Project root path not set, skipping job status update");
			return;
		}
		JobStatus finalStatus = ((!result.Ok) ? JobStatus.Failed : (result.Data?.Status ?? JobStatus.Finished));
		Result result2 = await storageHelper.UpdateJobStatusAsync(currentOptions.ProjectRootPath, migrationProjectId, jobId, finalStatus, DateTime.UtcNow);
		if (!result2.Ok)
		{
			Logger.LogWarning("Failed to update job status in storage: {Error}", result2.Error?.Message);
		}
		else
		{
			Logger.LogDebug("Job {JobId} status updated to {Status} in storage", jobId, finalStatus);
		}
		if (!result.Ok)
		{
			return;
		}
		AiVerificationStateData? data = result.Data;
		if (data != null && data.CodeUnitResults.Count > 0)
		{
			Result result3 = await storageHelper.SaveCodeUnitResultsAsync(currentOptions.ProjectRootPath, migrationProjectId, jobId, result.Data.CodeUnitResults);
			if (!result3.Ok)
			{
				Logger.LogWarning("Failed to save code unit results to storage: {Error}", result3.Error?.Message);
			}
			else
			{
				Logger.LogDebug("Saved {Count} code unit results to local storage for job {JobId}", result.Data.CodeUnitResults.Count, jobId);
			}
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
		AiVerificationStateData data = state.Data;
		if (data != null)
		{
			int num = data.TotalCodeUnits ?? 1;
			int processedCodeUnits = data.ProcessedCodeUnits;
			double percentage = ((num > 0) ? ((double)processedCodeUnits / (double)num) : 0.0);
			string description = $"Verified {processedCodeUnits}/{num} code units";
			UpdateProgress(percentage, description);
		}
	}

	private static List<AiVerificationCodeUnit> ParseSelectedObjects(string objectsArg, string convertedCodePath)
	{
		if (string.IsNullOrEmpty(objectsArg) || objectsArg.Equals("all", StringComparison.OrdinalIgnoreCase))
		{
			return LoadAllCodeUnitsFromReport(convertedCodePath);
		}
		string[] objectNames = objectsArg.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		return FilterCodeUnitsByNames(convertedCodePath, objectNames);
	}

	private static List<AiVerificationCodeUnit> LoadAllCodeUnitsFromReport(string convertedCodePath)
	{
		return SelectedObjectsInterpreter.GetAllCodeUnits(convertedCodePath);
	}

	private static List<AiVerificationCodeUnit> FilterCodeUnitsByNames(string convertedCodePath, string[] objectNames)
	{
		return SelectedObjectsInterpreter.MapCodeUnits(objectNames.Select((string name) => new AiVerificationCodeUnit
		{
			Id = name,
			Type = "UNKNOWN"
		}).ToList(), convertedCodePath);
	}

	private static string? GetSourceDialectString(SourceDialect dialect)
	{
		return dialect switch
		{
			SourceDialect.SqlServer => "MS_SQL_SERVER", 
			SourceDialect.Redshift => "REDSHIFT", 
			SourceDialect.BigQuery => "BIGQUERY", 
			SourceDialect.Postgresql => "POSTGRESQL", 
			_ => null, 
		};
	}
}
