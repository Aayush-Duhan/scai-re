using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mobilize.Common.TelemetryMonitor.Interfaces;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Infrastructure.Utils;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation.Exceptions;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation.Interfaces;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation.Models;
using Snowflake.SnowConvert.Jobs.Services.Credentials;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation;

public class DataValidationOrchestrator : JobOrchestratorBase<DataValidationOptions, DataValidationResult, DataValidationStateData>, IDataValidationOrchestrator, IJobOrchestrator<DataValidationOptions, DataValidationResult, DataValidationStateData>
{
	private const int SuccessfulExitCode = 0;

	private const string PathEnvVar = "PATH";

	private readonly DataValidationConfigWriter configWriter;

	private readonly DataValidationArgumentsBuilder argumentsBuilder;

	private readonly IDataValidationEnvironmentManager environmentManager;

	public override string JobType => "Data Validation";

	public DataValidationOrchestrator(IJobManager<DataValidationResult, DataValidationStateData> jobManager, DataValidationConfigWriter configWriter, DataValidationArgumentsBuilder argumentsBuilder, IDataValidationEnvironmentManager environmentManager, ICredentialsManager credentialsManager, ITelemetryService telemetryService, ILogger<DataValidationOrchestrator>? logger = null)
		: base(jobManager, credentialsManager, telemetryService, (ILogger<JobOrchestratorBase<DataValidationOptions, DataValidationResult, DataValidationStateData>>?)logger)
	{
		this.configWriter = configWriter;
		this.argumentsBuilder = argumentsBuilder;
		this.environmentManager = environmentManager;
	}

	protected override async Task<DataValidationResult> StartJobAsync(DataValidationOptions options, JobContext<DataValidationStateData> jobContext)
	{
		try
		{
			Directory.CreateDirectory(options.OutputPath);
			await ExecutePythonProcess(jobContext, options);
			return InitializeDataValidationResult(options.OutputPath, options.TableCount);
		}
		catch (DataValidationException ex)
		{
			DataValidationException ex2 = ex;
			DataValidationException ex3 = ex2;
			TelemetryService.TrackEvent("jobFailed", ex3.UserFriendlyErrorMessage, jobContext.JobTags);
			jobContext.ReportProgress(delegate(JobState<DataValidationStateData> prevState)
			{
				JobState<DataValidationStateData> jobState = prevState.Clone();
				jobState.Data.ErrorMessage = ex3.UserFriendlyErrorMessage;
				return jobState;
			});
			jobContext.ReportFailure(ex3.UserFriendlyErrorMessage);
			return InitializeDataValidationResult(options.OutputPath, options.TableCount, ex3.UserFriendlyErrorMessage);
		}
	}

	protected override string GetErrorMessageFromState(JobContext<DataValidationStateData> jobContext)
	{
		if (!string.IsNullOrEmpty(jobContext.State.Data?.ErrorMessage))
		{
			return jobContext.State.Data.ErrorMessage;
		}
		return base.GetErrorMessageFromState(jobContext);
	}

	public override DataValidationStateData CreateInitialState(DataValidationOptions options)
	{
		return new DataValidationStateData
		{
			StartedTables = 0,
			TotalTables = options.TableCount
		};
	}

	protected override object GetTelemetryJobInitialStatePayload(JobContext<DataValidationStateData> jobContext)
	{
		return new { jobContext.State.Data.TotalTables };
	}

	protected override object GetTelemetryJobCompletedStatePayload(DataValidationResult result)
	{
		return new { result.StartTime, result.EndTime, result.Units, result.Errors, result.Status };
	}

	private async Task ExecutePythonProcess(JobContext<DataValidationStateData> jobContext, DataValidationOptions options)
	{
		await environmentManager.SetupPythonEnvironmentAsync();
		string text = options.ConfigFilePath;
		if (string.IsNullOrEmpty(text))
		{
			text = await configWriter.WriteConfigFile(options);
			if (text == null)
			{
				Logger.LogError("Could not write config file for Data Validation.");
				TelemetryService.TrackEvent("jobFailed", "Could not write config file for Data Validation.", jobContext.JobTags);
				jobContext.ReportFailure("Could not write config file for Data Validation.");
				throw new DataValidationException("Could not write config file for Data Validation.");
			}
		}
		else
		{
			Logger.LogInformation("Using provided config file: {ConfigFilePath}", text);
		}
		List<string> arguments = await argumentsBuilder.BuildArguments(text, options);
		DirectoryInfo parent = Directory.GetParent(environmentManager.GetPythonExecutablePath());
		ShellProcess shellProcess = new ShellProcess("snowflake-data-validation", arguments, parent.FullName, new Dictionary<string, string>
		{
			["PYTHONUNBUFFERED"] = "1",
			["PATH"] = $"{parent.FullName}{Path.PathSeparator}{Environment.GetEnvironmentVariable("PATH")}"
		}, sendNullOutput: true);
		DataValidationProgressReporter progressReporter = new DataValidationProgressReporter(jobContext, Logger);
		if (!shellProcess.Start())
		{
			throw new DataValidationException("Data Validation process (snowflake-data-validation Python module) did not start.");
		}
		shellProcess.HandleStandardOutput(delegate(object _, DataReceivedEventArgs eventArgs)
		{
			if (eventArgs.Data != null)
			{
				progressReporter.ProcessStandardOutput(eventArgs.Data);
			}
		});
		shellProcess.HandleStandardError(delegate(object _, DataReceivedEventArgs eventArgs)
		{
			if (eventArgs.Data != null)
			{
				progressReporter.ProcessStandardError(eventArgs.Data);
			}
		});
		int num = await shellProcess.WaitForExitAsync();
		if (num != 0)
		{
			string userFriendlyErrorMessage = ((!string.IsNullOrEmpty(progressReporter.LastError)) ? progressReporter.LastError : $"Data Validation process exited with code {num}. Please check the logs for more details.");
			string internalError = $"Data Validation process (snowflake-data-validation Python module) exited with code {num}.";
			throw new DataValidationException(userFriendlyErrorMessage, internalError);
		}
	}

	private static DataValidationResult InitializeDataValidationResult(string outputPath, int tableCount, string? errorMessage = null)
	{
		return new DataValidationResult
		{
			StartTime = DateTime.UtcNow,
			Units = tableCount,
			Errors = 0,
			Status = JobStatus.Finished,
			OutputPath = outputPath,
			UserFriendlyError = errorMessage
		};
	}
}
