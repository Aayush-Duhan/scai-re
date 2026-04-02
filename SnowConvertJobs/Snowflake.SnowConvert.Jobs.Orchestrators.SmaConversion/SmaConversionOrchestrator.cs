using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Contracts.Controller;
using Mobilize.Common.Controller.Interfaces;
using Mobilize.Common.ElectronCGIAdapter;
using Mobilize.Common.TelemetryMonitor.Interfaces;
using Mobilize.Common.Utils.Progress;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.SmaConversion.Models;
using Snowflake.SnowConvert.Jobs.Services.Credentials;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.SmaConversion;

public class SmaConversionOrchestrator : JobOrchestratorBase<SmaConversionOptions, SmaConversionResult, SmaConversionStateData>, ISmaConversionOrchestrator, IJobOrchestrator<SmaConversionOptions, SmaConversionResult, SmaConversionStateData>
{
	private readonly IIsolationController controller;

	private ProductExecutionParameters? lastProductExecutionParameters;

	public override string JobType => "SMA Conversion";

	public SmaConversionOrchestrator(IJobManager<SmaConversionResult, SmaConversionStateData> jobManager, IIsolationController controller, ICredentialsManager credentialsManager, ITelemetryService telemetryService, ILogger<SmaConversionOrchestrator>? logger = null)
		: base(jobManager, credentialsManager, telemetryService, (ILogger<JobOrchestratorBase<SmaConversionOptions, SmaConversionResult, SmaConversionStateData>>?)logger)
	{
		this.controller = controller;
	}

	protected override object GetTelemetryJobInitialStatePayload(JobContext<SmaConversionStateData> jobContext)
	{
		return new
		{
			StartTime = DateTime.UtcNow.ToString("o")
		};
	}

	protected override object GetTelemetryJobCompletedStatePayload(SmaConversionResult result)
	{
		return new { result.Status, result.FilesProcessed, result.Errors, result.OutputPath, result.Units };
	}

	protected override async Task<SmaConversionResult> StartJobAsync(SmaConversionOptions options, JobContext<SmaConversionStateData> jobContext)
	{
		DateTime utcNow = DateTime.UtcNow;
		try
		{
			string executionMode = options.ExecutionMode;
			if (!(executionMode == "Assessment") && !(executionMode == "Conversion"))
			{
				throw new ArgumentException("Invalid ExecutionMode: " + options.ExecutionMode, "options");
			}
			ProgressChangedEventHandler progressChangedEventHandler = null;
			if (controller.ProgressDescriptor != null)
			{
				progressChangedEventHandler = delegate(object _, ProgressChangedEventArgs eventArgs)
				{
					OnProgressChanged(jobContext, eventArgs.Progress);
				};
				controller.ProgressDescriptor.ProgressChanged += progressChangedEventHandler;
				OnProgressChanged(jobContext, controller.ProgressDescriptor);
			}
			ControllerExecutionResult controllerExecutionResult;
			try
			{
				controllerExecutionResult = controller.Execute(lastProductExecutionParameters);
			}
			finally
			{
				if (progressChangedEventHandler != null && controller.ProgressDescriptor != null)
				{
					controller.ProgressDescriptor.ProgressChanged -= progressChangedEventHandler;
				}
			}
			DateTime utcNow2 = DateTime.UtcNow;
			int executionTimeInMilliseconds = (int)(utcNow2 - utcNow).TotalMilliseconds;
			bool flag = controllerExecutionResult?.CodeProcessorExecutionsResult != null && controllerExecutionResult.CodeProcessorExecutionsResult.Any() && controllerExecutionResult.CodeProcessorExecutionsResult.All((CodeProcessorExecutionResult r) => r.ExecutionStatus.FinalResult == FinalResult.Success);
			string actualOutputPath = GetActualOutputPath(lastProductExecutionParameters, options.OutputPath, utcNow);
			return new SmaConversionResult
			{
				Status = (flag ? JobStatus.Finished : JobStatus.Failed),
				Units = (controllerExecutionResult?.Files ?? 0),
				FilesProcessed = (controllerExecutionResult?.Files ?? 0),
				Errors = (controllerExecutionResult?.Errors ?? 0),
				OutputPath = actualOutputPath,
				StartTime = utcNow,
				EndTime = utcNow2,
				ExecutionTimeInMilliseconds = executionTimeInMilliseconds
			};
		}
		catch (Exception ex)
		{
			Logger.LogError(ex, "SMA Conversion failed");
			jobContext.ReportFailure(ex.Message);
			string outputPath = ((lastProductExecutionParameters != null) ? GetActualOutputPath(lastProductExecutionParameters, options.OutputPath, utcNow) : ConstructOutputPath(options.OutputPath, utcNow));
			return CreateFailureResult(utcNow, outputPath, ex.Message);
		}
	}

	private static SmaConversionResult CreateFailureResult(DateTime startTime, string outputPath, string errorMessage)
	{
		DateTime utcNow = DateTime.UtcNow;
		return new SmaConversionResult
		{
			Status = JobStatus.Failed,
			Units = 0,
			FilesProcessed = 0,
			Errors = 1,
			OutputPath = outputPath,
			ErrorMessage = errorMessage,
			StartTime = startTime,
			EndTime = utcNow,
			ExecutionTimeInMilliseconds = (int)(utcNow - startTime).TotalMilliseconds
		};
	}

	private static string GetActualOutputPath(ProductExecutionParameters executionParameters, string baseOutputPath, DateTime startTime)
	{
		if (executionParameters.AdditionalParameters.TryGetValue("Root", out string value) && !string.IsNullOrEmpty(value))
		{
			return value;
		}
		return ConstructOutputPath(baseOutputPath, startTime);
	}

	private static string ConstructOutputPath(string baseOutputPath, DateTime startTime)
	{
		DateTime value = startTime.ToLocalTime();
		string path = $"sma-code-process-{value:yyyy-MM-dd-HH-mm-ss}";
		return Path.Combine(baseOutputPath, "results", "sma-code-processes", path);
	}

	private static void OnProgressChanged(JobContext<SmaConversionStateData> jobContext, IProgressDescriptor progressDescriptor)
	{
		jobContext.ReportProgress(delegate(JobState<SmaConversionStateData> previousState)
		{
			JobState<SmaConversionStateData> jobState = previousState.Clone();
			jobState.Data.Descriptor = progressDescriptor;
			jobState.Percentage = progressDescriptor.Percentage;
			jobState.Message = progressDescriptor.CurrentAction;
			return jobState;
		});
	}

	public override SmaConversionStateData CreateInitialState(SmaConversionOptions options)
	{
		return new SmaConversionStateData();
	}

	public StatusDto ValidateAndGetCodeDescriptor(SmaConversionOptions options)
	{
		string executionMode = options.ExecutionMode;
		ExecutionMode executionMode2;
		if (!(executionMode == "Assessment"))
		{
			if (!(executionMode == "Conversion"))
			{
				throw new ArgumentException("Invalid ExecutionMode: " + options.ExecutionMode, "options");
			}
			executionMode2 = ExecutionMode.Conversion;
		}
		else
		{
			executionMode2 = ExecutionMode.Assessment;
		}
		ExecutionMode executionMode3 = executionMode2;
		ProductExecutionParameters productExecutionParameters = (lastProductExecutionParameters = new ProductExecutionParameters(options.InputPath, options.OutputPath, executionMode3, options.AdditionalParameters ?? new Dictionary<string, string>()));
		return new StatusDto(controller.ValidateAndGetCodeDescriptor(productExecutionParameters).status);
	}
}
