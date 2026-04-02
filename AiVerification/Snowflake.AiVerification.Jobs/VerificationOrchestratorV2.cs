using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.AiVerification.Constants;
using Snowflake.AiVerification.Interfaces;
using Snowflake.AiVerification.Jobs.Results;
using Snowflake.AiVerification.Models;
using Snowflake.AiVerification.Models.Job;
using Snowflake.AiVerification.Models.Status;
using Snowflake.AiVerification.Utils;
using Snowflake.DataMigrator.Core.Connectors;
using Snowflake.DataMigrator.Core.Connectors.ConnectionStringBuilders;
using Snowflake.DataMigrator.Core.DbExecutors;
using Snowflake.DataMigrator.Core.Infrastructure.Configuration;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;
using Snowflake.SnowConvert.Jobs.Services;

namespace Snowflake.AiVerification.Jobs;

public class VerificationOrchestratorV2 : IVerificationOrchestrator
{
	private readonly Dictionary<string, IVerificationJob> jobsById = new Dictionary<string, IVerificationJob>();

	private readonly TimeoutConfiguration timeoutConfiguration = new TimeoutConfiguration();

	public async Task<OrchestrationResult> ExecuteVerificationJobAsync(SnowflakeConnectionStringBuilder connectionStringBuilder, JobStartingInfo jobInfo, Snowflake.AiVerification.Models.CodePaths codePaths, ILoggerFactory loggerFactory)
	{
		IDbExecutionConfiguration dbExecutionConfiguration = new DbExecutionConfiguration(timeoutConfiguration.DefaultSnowflakeTimeoutSeconds);
		IDbExecutor dbExecutor = new SnowflakeDbExecutor(new SnowflakeDbConnector(connectionStringBuilder, dbExecutionConfiguration), loggerFactory.CreateLogger<SnowflakeDbExecutor>(), dbExecutionConfiguration);
		ExtendedFileTransferService fileTransferService = new ExtendedFileTransferService(dbExecutor);
		return await ExecuteVerificationJobAsync(dbExecutor, fileTransferService, jobInfo, codePaths, connectionStringBuilder, loggerFactory);
	}

	public async Task<OrchestrationResult> ExecuteVerificationJobAsync(IDbExecutor executor, IExtendedFileTransferService fileTransferService, JobStartingInfo jobInfo, Snowflake.AiVerification.Models.CodePaths codePaths, SnowflakeConnectionStringBuilder connectionStringBuilder, ILoggerFactory? loggerFactory = null)
	{
		string sourceDialect = jobInfo.SourceDialect;
		bool shouldRunOneSidedTests = jobInfo.ShouldRunOneSidedTests;
		string specFilePath = jobInfo.SpecFilePath;
		List<string> excludedObjects = jobInfo.ExcludedObjects;
		ILogger logger = loggerFactory?.CreateLogger<VerificationOrchestratorV2>();
		logger?.BeginScope("Executing Job");
		logger?.LogInformation("Connection: {ConnectionStringWithDb}", SnowflakeConnection.ToStringForLogs(connectionStringBuilder));
		string jobId = GenerateJobId();
		logger?.LogInformation("Job ID was assigned [Job ID = {JobId}].", jobId);
		logger?.LogInformation("Mapping objects.");
		List<CodeUnit> source = SelectedObjectsInterpreter.MapCodeUnits(jobInfo.SelectedObjects, codePaths.ConvertedDirectoryPath);
		logger?.LogInformation("Object mapping was completed.");
		logger?.LogInformation("Mapping excluded objects.");
		logger?.LogInformation("Excluded objects mapping was completed.");
		logger?.LogInformation("Filtering Objects from Excluded Objects.");
		List<CodeUnit> filteredObjects = source.Where((CodeUnit o) => !excludedObjects.Contains(o.Id)).ToList();
		logger?.LogInformation("Filtering Objects from Excluded Objects completed.");
		PartialOrchestrationResult partialOrchestrationResult = await new EnvironmentChecker(executor, loggerFactory?.CreateLogger<EnvironmentChecker>()).CheckEnvironmentAsync();
		if (!partialOrchestrationResult.Ok)
		{
			logger?.LogError("Environment checking failed with errors.");
			return OrchestrationResult.FromPartial(null, partialOrchestrationResult);
		}
		VerificationJobV2 newJob = new VerificationJobV2(jobId, jobInfo.ProjectGuid, connectionStringBuilder, codePaths, SnowflakeAccountConstants.InputStage, filteredObjects, excludedObjects, executor, loggerFactory);
		PartialOrchestrationResult partialOrchestrationResult2 = await WriteInputsToStage(fileTransferService, jobId, SnowflakeAccountConstants.InputStage, codePaths, logger);
		if (!partialOrchestrationResult2.Ok)
		{
			return OrchestrationResult.FromPartial(newJob, partialOrchestrationResult2);
		}
		OrchestrationResult result = await newJob.StartJobAsync(shouldRunOneSidedTests, sourceDialect, specFilePath);
		jobsById[jobId] = newJob;
		return result;
	}

	public Task<OrchestrationResult> LoadVerificationJobAsync(string jobId, SnowflakeConnectionStringBuilder connectionStringBuilder, string projectGuid, Snowflake.AiVerification.Models.CodePaths codePaths, List<CodeUnit> codeUnits, ILoggerFactory loggerFactory)
	{
		List<string> excluded = new List<string>();
		ILogger logger = loggerFactory.CreateLogger<SnowflakeDbExecutor>();
		logger.BeginScope("Loading Job [Job Id = " + jobId + "]");
		logger.LogInformation("Connection: {ConnectionStringWithDb}", SnowflakeConnection.ToStringForLogs(connectionStringBuilder));
		IDbExecutionConfiguration dbExecutionConfiguration = new DbExecutionConfiguration(timeoutConfiguration.DefaultSnowflakeTimeoutSeconds);
		IDbExecutor executor = new SnowflakeDbExecutor(new SnowflakeDbConnector(connectionStringBuilder, dbExecutionConfiguration), loggerFactory.CreateLogger<SnowflakeDbExecutor>(), dbExecutionConfiguration);
		logger.LogInformation("Mapping objects.");
		List<CodeUnit> objects = SelectedObjectsInterpreter.MapCodeUnits(codeUnits, codePaths.ConvertedDirectoryPath);
		logger.LogInformation("Object mapping was completed.");
		VerificationJobV2 verificationJobV = new VerificationJobV2(jobId, projectGuid, connectionStringBuilder, codePaths, SnowflakeAccountConstants.InputStage, objects, excluded, executor, loggerFactory);
		jobsById[jobId] = verificationJobV;
		return Task.FromResult(OrchestrationResult.CreateSuccess(verificationJobV));
	}

	public Task<JobStatus?> GetJobStatusAsync(string jobId, string projectGuid)
	{
		if (!jobsById.TryGetValue(jobId, out IVerificationJob value))
		{
			return Task.FromResult<JobStatus>(null);
		}
		return value.ReadLatestProgressUpdateAsync();
	}

	public async Task<OrchestrationResult> CancelJobAsync(string jobId, string projectGuid)
	{
		if (!jobsById.TryGetValue(jobId, out IVerificationJob value))
		{
			BaseOrchestrationError baseOrchestrationError = new UnexpectedError
			{
				InternalMessage = "Job not found."
			};
			return OrchestrationResult.FromPartial(null, new PartialOrchestrationResult(baseOrchestrationError));
		}
		return await value.CancelAsync();
	}

	public async Task<Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models.AiVerificationCapabilitiesResult?> GetCapabilitiesAsync(SnowflakeConnectionStringBuilder connectionStringBuilder, ILoggerFactory loggerFactory)
	{
		ILogger logger = loggerFactory.CreateLogger<VerificationOrchestratorV2>();
		try
		{
			logger.LogInformation("Retrieving AI verification capabilities from Snowflake");
			logger.LogDebug("Connection: {ConnectionStringWithDb}", SnowflakeConnection.ToStringForLogs(connectionStringBuilder));
			IDbExecutionConfiguration dbExecutionConfiguration = new DbExecutionConfiguration(timeoutConfiguration.DefaultSnowflakeTimeoutSeconds);
			return await MigrationsCapabilitiesService.GetAiVerificationCapabilitiesAsync(new SnowflakeDbExecutor(new SnowflakeDbConnector(connectionStringBuilder, dbExecutionConfiguration), loggerFactory.CreateLogger<SnowflakeDbExecutor>(), dbExecutionConfiguration), logger);
		}
		catch (Exception exception)
		{
			logger.LogError(exception, "Error while retrieving AI verification capabilities");
			return null;
		}
	}

	private static string GenerateZipFiles(string codeDirectoryPath, string zipFileName, Predicate<string> filter, string jobId, ILogger? logger)
	{
		try
		{
			string path = FileSystemUtils.GenerateTempWorkingDirectoryPath(jobId);
			logger?.LogInformation($"Generating zip file {zipFileName} from directory {codeDirectoryPath}.");
			string text = Path.Combine(path, zipFileName);
			if (File.Exists(text))
			{
				logger?.LogInformation("Removing existing zip file " + text + ".");
				File.Delete(text);
			}
			Zip.CreateZipWithPermissions(codeDirectoryPath, text, filter);
			return text;
		}
		catch (Exception ex)
		{
			logger?.LogError(ex, "An error occurred while generating zip files for the AI Enhancements job.");
			throw new InvalidOperationException("Failed to generate zip files for the AI Enhancements job.", ex);
		}
	}

	private static Task<PartialOrchestrationResult> WriteInputsToStage(IExtendedFileTransferService fileTransferService, string jobId, SnowflakeIdentifier stage, Snowflake.AiVerification.Models.CodePaths codePaths, ILogger? logger)
	{
		string inputStageDirectoryStage = SnowflakeAccountConstants.GetInputStageDirectoryStage(jobId);
		return WriteCodeToStage(fileTransferService, jobId, codePaths, stage, inputStageDirectoryStage, logger);
	}

	private static async Task<PartialOrchestrationResult> WriteCodeToStage(IExtendedFileTransferService fileTransferService, string jobId, Snowflake.AiVerification.Models.CodePaths codePaths, SnowflakeIdentifier stage, string inputDirectoryPathInStage, ILogger? logger)
	{
		logger?.LogInformation("Writing code to stage.");
		try
		{
			string sourceCodeZipFilePath = GenerateZipFiles(codePaths.SourceDirectoryPath, "source.zip", FilterSourceCodeFile, jobId, logger);
			string convertedCodeZipFilePath = GenerateZipFiles(codePaths.ConvertedDirectoryPath, "converted.zip", FilterConvertedCodeFile, jobId, logger);
			await ReportsUtils.UpdateReportsIfWindows(convertedCodeZipFilePath, codePaths.ConvertedDirectoryPath);
			logger?.LogInformation("Writing zip files to " + inputDirectoryPathInStage + ".");
			await fileTransferService.PutFileAsync(sourceCodeZipFilePath, stage, inputDirectoryPathInStage);
			await fileTransferService.PutFileAsync(convertedCodeZipFilePath, stage, inputDirectoryPathInStage);
			logger?.LogInformation("Finished writing code to stage.");
			return PartialOrchestrationResult.CreateSuccess();
		}
		catch (Exception ex)
		{
			logger?.LogInformation("An error occurred while uploading code to stage. {ErrorMessage}", ex.Message);
			return new PartialOrchestrationResult(UnavailableObjectError.FromIdentifier(SnowflakeAccountConstants.InputStage, ex.Message));
		}
	}

	private static bool FilterSourceCodeFile(string filePath)
	{
		string fileName = Path.GetFileName(filePath);
		if (fileName != "storage.sqlite3" && !fileName.EndsWith(".log"))
		{
			return !fileName.EndsWith(".snowct");
		}
		return false;
	}

	private static bool FilterConvertedCodeFile(string filePath)
	{
		if (filePath.Contains("AiVerification"))
		{
			return false;
		}
		return !Path.GetFileName(filePath).EndsWith(".log");
	}

	private static string GenerateJobId()
	{
		DateTime utcNow = DateTime.UtcNow;
		string text = $"{utcNow.Year}{utcNow.Month:00}{utcNow.Day:00}{utcNow.Hour:00}{utcNow.Minute:00}{utcNow.Second:00}";
		string text2 = RandomStringGenerator.GenerateRandomString(8, allowUpperCaseLetters: true, allowLowerCaseLetters: false, allowDigits: true, allowSymbols: false);
		return "JOB_" + text + "_" + text2;
	}
}
