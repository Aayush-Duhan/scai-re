using System;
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
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeConversion.Models;
using Snowflake.SnowConvert.Jobs.Services.Credentials;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.CodeConversion;

public class CodeConversionOrchestrator : JobOrchestratorBase<CodeConversionOptions, ControllerExecutionResult, CodeConversionStateData>, ICodeConversionOrchestrator, IJobOrchestrator<CodeConversionOptions, ControllerExecutionResult, CodeConversionStateData>
{
	private readonly IIsolationController controller;

	private ProductExecutionParameters? lastProductExecutionParameters;

	public override string JobType => "Code Conversion";

	public CodeConversionOrchestrator(IJobManager<ControllerExecutionResult, CodeConversionStateData> jobManager, IIsolationController controller, ICredentialsManager credentialsManager, ITelemetryService telemetryService, ILogger<CodeConversionOrchestrator>? logger = null)
		: base(jobManager, credentialsManager, telemetryService, (ILogger<JobOrchestratorBase<CodeConversionOptions, ControllerExecutionResult, CodeConversionStateData>>?)logger)
	{
		this.controller = controller;
	}

	protected override object GetTelemetryJobInitialStatePayload(JobContext<CodeConversionStateData> jobContext)
	{
		return new
		{
			StartTime = DateTime.UtcNow.ToString("o")
		};
	}

	protected override object GetTelemetryJobCompletedStatePayload(ControllerExecutionResult result)
	{
		return new { result.Files, result.Units, result.Errors, result.Bytes, result.ExecutionTime };
	}

	protected override Task<ControllerExecutionResult> StartJobAsync(CodeConversionOptions options, JobContext<CodeConversionStateData> jobContext)
	{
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
		try
		{
			ControllerExecutionResult controllerExecutionResult = controller.Execute(lastProductExecutionParameters);
			if (controllerExecutionResult.CodeProcessorExecutionsResult == null || !controllerExecutionResult.CodeProcessorExecutionsResult.Any() || !controllerExecutionResult.CodeProcessorExecutionsResult.All((CodeProcessorExecutionResult r) => r.ExecutionStatus.FinalResult == FinalResult.Success))
			{
				throw new InvalidOperationException(GetErrorMessageFromExecutionResult(controllerExecutionResult));
			}
			return Task.FromResult(controllerExecutionResult);
		}
		finally
		{
			if (progressChangedEventHandler != null && controller.ProgressDescriptor != null)
			{
				controller.ProgressDescriptor.ProgressChanged -= progressChangedEventHandler;
			}
		}
	}

	private static string GetErrorMessageFromExecutionResult(ControllerExecutionResult result)
	{
		return (result.CodeProcessorExecutionsResult?.FirstOrDefault(delegate(CodeProcessorExecutionResult p)
		{
			ExecutionStatus executionStatus = p.ExecutionStatus;
			return executionStatus == null || executionStatus.FinalResult != FinalResult.Success;
		}))?.ExecutionStatus?.FinalResult switch
		{
			FinalResult.Crashed => "Code conversion crashed unexpectedly. Check the logs for details.", 
			FinalResult.Cancelled => "Code conversion was cancelled.", 
			FinalResult.Disconnected => "Code conversion process terminated unexpectedly. The conversion engine may have crashed or run out of memory.", 
			_ => (result.CodeProcessorExecutionsResult == null || !result.CodeProcessorExecutionsResult.Any()) ? "Code conversion failed: no processor results were returned." : "Code conversion failed. Check the output folder for partial results and logs for details.", 
		};
	}

	private static void OnProgressChanged(JobContext<CodeConversionStateData> jobContext, IProgressDescriptor progressDescriptor)
	{
		jobContext.ReportProgress(delegate(JobState<CodeConversionStateData> previousState)
		{
			JobState<CodeConversionStateData> jobState = previousState.Clone();
			jobState.Data.Descriptor = progressDescriptor;
			jobState.Percentage = progressDescriptor.Percentage;
			jobState.Message = progressDescriptor.CurrentAction;
			return jobState;
		});
	}

	public StatusDto ValidateAndGetCodeDescriptor(ProductExecutionParameters executionParameters)
	{
		executionParameters = new ProductExecutionParameters(executionParameters.InputPath, executionParameters.OutputPath, ExecutionMode.Conversion, executionParameters.AdditionalParameters);
		lastProductExecutionParameters = executionParameters;
		return new StatusDto(controller.ValidateAndGetCodeDescriptor(executionParameters).status);
	}

	public override CodeConversionStateData CreateInitialState(CodeConversionOptions options)
	{
		return new CodeConversionStateData();
	}
}
