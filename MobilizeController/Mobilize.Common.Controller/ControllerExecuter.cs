using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mobilize.Common.Contracts.AssessmentModel;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Contracts.Controller;
using Mobilize.Common.Contracts.Fingerprint;
using Mobilize.Common.Controller.Extensions;
using Mobilize.Common.Controller.Interfaces;
using Mobilize.Common.Controller.Utilities;
using Mobilize.Common.Utils.LoggerUtils;
using Mobilize.Common.Utils.Progress;
using Newtonsoft.Json.Linq;

namespace Mobilize.Common.Controller;

internal class ControllerExecuter
{
	private const string ExecutionIdKey = "ExecutionId";

	private readonly ControllerDependencies dependencies;

	private readonly ControllerSettings settings;

	private readonly LoggerManager loggerManager;

	private readonly CodeDescriptor codeDescriptor;

	private readonly Guid sessionId;

	private readonly ControllerErrorManager errorHandler;

	private readonly IFingerprint fingerprint;

	private ProductExecutionParameters productExecutionParametersUsed;

	private ICodeProcessorWorker[] executableCodeProcessorWorkers;

	private long usedLinesOfCode;

	public ControllerExecuter(ControllerDependencies dependencies, ControllerSettings settings, LoggerManager loggerManager, CodeDescriptor codeDescriptor, Guid sessionId, ControllerErrorManager errorHandler, IFingerprint fingerprint)
	{
		this.dependencies = dependencies;
		this.settings = settings;
		this.loggerManager = loggerManager;
		this.codeDescriptor = codeDescriptor;
		this.sessionId = sessionId;
		this.errorHandler = errorHandler;
		this.fingerprint = fingerprint;
	}

	public ControllerExecutionResult Execute(string codeProcessorProductId, ProductExecutionParameters productExecutionParameters, ICodeProcessorWorker[] executableCodeProcessorWorkers, bool isAssessmentAutomaticallyUploaded)
	{
		productExecutionParametersUsed = productExecutionParameters;
		this.executableCodeProcessorWorkers = executableCodeProcessorWorkers;
		Stopwatch stopwatch = new Stopwatch();
		List<CodeProcessorExecutionResult> codeProcessorExecutionsResult = new List<CodeProcessorExecutionResult>();
		try
		{
			ExecuteCodeProcessors(codeProcessorProductId, productExecutionParameters, stopwatch, codeProcessorExecutionsResult);
			MoveControllerLogToOutput(productExecutionParameters);
		}
		catch (Exception ex)
		{
			ReportError(ex, "There was an exception trying to setup and execute the code processor workers.");
		}
		finally
		{
			dependencies.AssessmentModelManager.AssessmentModelWriter.FinalizeControllerExecution(new ExecutionStatus(FinalResult.Success));
			dependencies.AssessmentModelManager.AssessmentModelWriter.Dispose();
			AutomaticallyUploadAssessmentIfNeeded(productExecutionParameters, isAssessmentAutomaticallyUploaded);
		}
		return CreateControllerExecutionResult(stopwatch.Elapsed, codeProcessorExecutionsResult);
	}

	private void AutomaticallyUploadAssessmentIfNeeded(ProductExecutionParameters productExecutionParameters, bool isAssessmentAutomaticallyUploaded)
	{
		if (isAssessmentAutomaticallyUploaded)
		{
			string ownerEmail = productExecutionParameters.AdditionalParameters.GetValueOrDefault("OwnerEmail");
			string projectName = productExecutionParameters.AdditionalParameters.GetValueOrDefault("ProjectName");
			string ownerCompany = productExecutionParameters.AdditionalParameters.GetValueOrDefault("OwnerCompany");
			Task.Run(delegate
			{
				Upload(ownerEmail, projectName, ownerCompany);
			});
		}
	}

	public bool Upload(string userEmail = "", string projectName = "", string ownerCompany = "", bool uploadLogsAndOutput = true)
	{
		ProjectData projectData = new ProjectData(userEmail, ownerCompany, projectName);
		TryLogInfo("Starting to upload the Assessment results");
		string assessmentModelOutputPath = dependencies.AssessmentModelManager.AssessmentModelOutputPath;
		CodeProcessorDescriptor descriptor = settings.CodeProcessorProduct.GetDescriptor();
		try
		{
			return UploadAssessmentModel(projectData, assessmentModelOutputPath, descriptor, uploadLogsAndOutput);
		}
		catch (Exception ex)
		{
			ReportError(ex, "Failed to upload the assessment model. Exception message: " + ex.Message);
			return false;
		}
	}

	private void TryLogInfo(string message)
	{
		try
		{
			dependencies.ControllerLogger.LogInfo(message);
		}
		catch
		{
		}
	}

	private void TryLogError(Exception ex, string details)
	{
		try
		{
			dependencies.ControllerLogger.LogError(ex, details);
		}
		catch
		{
		}
	}

	private void TryLogError(string details)
	{
		try
		{
			dependencies.ControllerLogger.LogError(details);
		}
		catch
		{
		}
	}

	private void TryReportErrorEvent(Exception ex, string details)
	{
		TryUsingControllerMonitor(delegate(Mobilize.Common.Controller.Interfaces.IControllerMonitor monitor)
		{
			monitor.ReportErrorEvent(ex, details);
		});
	}

	private void TryUsingControllerMonitor(Action<Mobilize.Common.Controller.Interfaces.IControllerMonitor> action)
	{
		try
		{
			action(dependencies.ControllerMonitor);
		}
		catch (Exception ex)
		{
			TryLogError(ex, "An error occurred while trying to use the controller monitor.");
		}
	}

	public bool TryGenerateDatasets(string catalogName, long catalogVersion, JObject configuration, out string datasetsAsJson)
	{
		try
		{
			string assessmentModelOutputPath = dependencies.AssessmentModelManager.AssessmentModelOutputPath;
			return dependencies.Uploader.GenerateDatasets(assessmentModelOutputPath, catalogName, catalogVersion, configuration, out datasetsAsJson);
		}
		catch (Exception ex)
		{
			ReportError(ex, "Failed to generate the requested datasets");
			datasetsAsJson = "[]";
			return false;
		}
	}

	private static void FinishAllProgressDescriptorsStatus(ICodeProcessorWorker worker)
	{
		if (worker.ProgressDescriptor is CompoundProgressDescriptor)
		{
			foreach (SingleProgressDescriptor item in worker.ProgressDescriptor.SubProgressDescriptors.OfType<SingleProgressDescriptor>())
			{
				SimulateProgress(item);
				item.UpdateState(ProgressStatus.Completed);
			}
			return;
		}
		if (worker.ProgressDescriptor is SingleProgressDescriptor singleProgressDescriptor)
		{
			singleProgressDescriptor.UpdateState(ProgressStatus.Completed);
		}
	}

	private static void SimulateProgress(SingleProgressDescriptor subProgressDescriptor)
	{
		float num = 100f - subProgressDescriptor.Percentage;
		int num2 = 500;
		int num3 = 4;
		int num4 = num2 / num3;
		while (num2 > 0)
		{
			num -= num / (float)num3;
			subProgressDescriptor.UpdateState(100f - num);
			num2 -= num4;
			Thread.Sleep(num4);
		}
	}

	private void ReportError(Exception ex, string details)
	{
		TryReportErrorEvent(ex, details);
		TryLogError(ex, details);
	}

	private bool UploadAssessmentModel(ProjectData projectData, string assessmentOutputPath, CodeProcessorDescriptor codeProcessorDescriptor, bool uploadLogsAndOutput = true)
	{
		TryUsingControllerMonitor(delegate(Mobilize.Common.Controller.Interfaces.IControllerMonitor monitor)
		{
			monitor.ReportAssessmentUploadBeginning();
		});
		if (uploadLogsAndOutput)
		{
			MoveLogsAndOutputToAssessmentModelIfNeeded();
		}
		if (string.IsNullOrEmpty(projectData.OwnerEmail))
		{
			projectData.OwnerEmail = dependencies.LicenseManager.ActiveLicenseModel?.OwnerEmail ?? string.Empty;
		}
		string reason;
		UploaderResult uploadResult = dependencies.Uploader.Upload(assessmentOutputPath, settings.SessionId.ToString(), codeProcessorDescriptor.Name, codeProcessorDescriptor.Version, projectData, out reason, dependencies.LicenseManager.ActiveLicenseModel?.GUID ?? string.Empty);
		if (uploadResult == UploaderResult.Failed)
		{
			TryLogError("Could not upload assessment. Error: " + reason);
			TryUsingControllerMonitor(delegate(Mobilize.Common.Controller.Interfaces.IControllerMonitor monitor)
			{
				monitor.ReportAssessmentUploadResults(uploadResult, reason);
			});
			return false;
		}
		TryLogInfo(uploadResult.ToString() + " assessment upload");
		TryUsingControllerMonitor(delegate(Mobilize.Common.Controller.Interfaces.IControllerMonitor monitor)
		{
			monitor.ReportAssessmentUploadResults(uploadResult);
		});
		return true;
	}

	private void MoveLogsAndOutputToAssessmentModelIfNeeded()
	{
		MoveLogsToAssessmentModel();
		MoveOutputToAssessmentModelIfNeeded();
	}

	private void MoveLogsToAssessmentModel()
	{
		string path = Path.Combine(productExecutionParametersUsed.OutputPath, "Logs");
		string path2 = Path.Combine(dependencies.AssessmentModelManager.AssessmentModelOutputPath, "Logs");
		if (!Directory.Exists(path2))
		{
			Directory.CreateDirectory(path2);
			CopyLastLogsToAssessmentModel(new DirectoryInfo(path), new DirectoryInfo(path2));
		}
	}

	private void CopyLastLogsToAssessmentModel(DirectoryInfo logPaths, DirectoryInfo assessmentModelLogsDirectory)
	{
		DirectoryInfo[] directories = logPaths.GetDirectories();
		foreach (DirectoryInfo directoryInfo in directories)
		{
			string targetDirectoryPath = Path.Combine(assessmentModelLogsDirectory.FullName, directoryInfo.Name);
			CopyLastModifiedFile(directoryInfo, targetDirectoryPath);
		}
		CopyLastModifiedFile(logPaths, assessmentModelLogsDirectory.FullName);
	}

	private void CopyLastModifiedFile(DirectoryInfo sourceDirectory, string targetDirectoryPath)
	{
		IEnumerable<FileInfo> files = sourceDirectory.GetFiles();
		if (files.Any())
		{
			DateTime lastUpdateTime = files.Max((FileInfo file) => file.LastWriteTime);
			FileInfo fileInfo = files.First((FileInfo file) => file.LastWriteTime.Equals(lastUpdateTime));
			Directory.CreateDirectory(targetDirectoryPath);
			fileInfo.CopyTo(Path.Combine(targetDirectoryPath, fileInfo.Name));
		}
	}

	private void MoveOutputToAssessmentModelIfNeeded()
	{
		string assessmentModelOutputPath = dependencies.AssessmentModelManager.AssessmentModelOutputPath;
		ICodeProcessorWorker[] array = executableCodeProcessorWorkers;
		foreach (ICodeProcessorWorker codeProcessorWorker in array)
		{
			MoveOutputFromFolderIfNeeded(codeProcessorWorker.Name, assessmentModelOutputPath);
		}
	}

	private void MoveOutputFromFolderIfNeeded(string folderPath, string assessmentModelPath)
	{
		if (!settings.NamesOfProcessorsThatWillUploadOutput.Contains(folderPath))
		{
			return;
		}
		string pathToCodeProcessorWorkerOutput = GetPathToCodeProcessorWorkerOutput(folderPath);
		string path = Path.Combine(assessmentModelPath, "Output", folderPath);
		if (!Directory.Exists(path))
		{
			if (Directory.Exists(pathToCodeProcessorWorkerOutput))
			{
				FileSystemManager.CopyFilesRecursively(new DirectoryInfo(pathToCodeProcessorWorkerOutput), new DirectoryInfo(path));
			}
			else if (Directory.Exists(pathToCodeProcessorWorkerOutput + "Output"))
			{
				FileSystemManager.CopyFilesRecursively(new DirectoryInfo(pathToCodeProcessorWorkerOutput + "Output"), new DirectoryInfo(path));
			}
		}
	}

	private string GetPathToCodeProcessorWorkerOutput(string codeProcessorWorkerName)
	{
		if (settings.CodeProcessorWorkers.Length == 1)
		{
			return Path.Combine(productExecutionParametersUsed.OutputPath, "Output");
		}
		return Path.Combine(productExecutionParametersUsed.OutputPath, "Output", codeProcessorWorkerName);
	}

	private void MoveControllerLogToOutput(ProductExecutionParameters productExecutionParameters)
	{
		string logsPathForController = ExecutionParametersManager.GetLogsPathForController(productExecutionParameters);
		DirectoryInfo outputLogsDirectory = Directory.CreateDirectory(logsPathForController);
		if (FileHasNotAlreadyBeenCopied(outputLogsDirectory))
		{
			dependencies.ControllerLogger.CopyLogFile(logsPathForController);
		}
	}

	private bool FileHasNotAlreadyBeenCopied(DirectoryInfo outputLogsDirectory)
	{
		string logFileName = Path.GetFileName(dependencies.ControllerLogger.LogFilePath);
		return !outputLogsDirectory.GetFiles().Any((FileInfo fileInfo) => fileInfo.Name.Equals(logFileName));
	}

	private void ExecuteCodeProcessors(string codeProcessorProductId, ProductExecutionParameters productExecutionParameters, Stopwatch stopwatch, List<CodeProcessorExecutionResult> codeProcessorExecutionsResult)
	{
		dependencies.ControllerLogger.LogDebug("Starting the execution of the controller");
		dependencies.ControllerMonitor.ReportRequestExecutionEvent(codeProcessorProductId, settings.CodeProcessorProduct.GetDescriptor());
		stopwatch.Start();
		ApplyWorkloadPreemptively(codeDescriptor.Units, productExecutionParameters);
		ICodeProcessorWorker[] array = executableCodeProcessorWorkers;
		foreach (ICodeProcessorWorker worker in array)
		{
			Guid codeProcessorExecutionId = (settings.UseSessionIdAsExecutionId ? sessionId : Guid.NewGuid());
			SetupAndExecuteWorker(productExecutionParameters, stopwatch, codeProcessorExecutionsResult, worker, codeProcessorExecutionId);
			FinishAllProgressDescriptorsStatus(worker);
		}
		CheckAndApplyWorkload();
		stopwatch.Stop();
		dependencies.ControllerLogger.LogInfo("Controller execution ended");
	}

	private void CheckAndApplyWorkload()
	{
		if (!settings.LicenseSettings.IsOnlineValidation && !dependencies.LicenseManager.TryApplyWorkloadToActiveLicense(codeDescriptor.Units, out IError error))
		{
			dependencies.ControllerLogger.LogError("Error applying workload: " + error.Message);
		}
	}

	private void ApplyWorkloadPreemptively(long workload, ProductExecutionParameters productExecutionParameters)
	{
		if (settings.LicenseSettings.IsOnlineValidation && productExecutionParameters != null && productExecutionParameters.AdditionalParameters != null && productExecutionParameters.AdditionalParameters.ContainsKey("LICENSE_KEY"))
		{
			ExecuteWorkloadApplication(workload, productExecutionParameters.AdditionalParameters["LICENSE_KEY"]);
		}
	}

	private void ExecuteWorkloadApplication(long workloadToApply, string licenseKey)
	{
		if (dependencies.LicenseManager.TryApplyWorkloadForOnlineLicense(workloadToApply, licenseKey, discount: true, out IError error))
		{
			usedLinesOfCode = workloadToApply;
		}
		else
		{
			ReportError(new Exception($"Workload discount ({workloadToApply} LOC) failed."), error.Message);
		}
	}

	private void SetupAndExecuteWorker(ProductExecutionParameters productExecutionParameters, Stopwatch stopwatch, List<CodeProcessorExecutionResult> codeProcessorExecutionsResult, ICodeProcessorWorker worker, Guid codeProcessorExecutionId)
	{
		ICodeModelWriter codeModelWriter = null;
		ExecutionStatus executionStatus;
		try
		{
			string logsPath = ExecutionParametersManager.GetLogsPath(worker, productExecutionParameters);
			using ILogger logger = loggerManager.CreateAndInitializeLoggerForCodeProcessor(worker, codeProcessorExecutionId.ToString(), logsPath);
			codeModelWriter = dependencies.AssessmentModelManager.AssessmentModelWriter.CreateModelWriter(worker.GetDescriptor(), codeProcessorExecutionId);
			codeModelWriter.AddFingerprint(fingerprint);
			ICodeModelReader codeModelReader = dependencies.AssessmentModelManager.AssessmentModelReader.CreateCodeModelReader(worker.Name);
			string loggerCreationTimestamp = loggerManager.GetMetadataOfWorkerAssociatedToLogger(logger).LoggerCreationTimestamp;
			ExecutionMetadata executionMetadata = new ExecutionMetadata(dependencies.LicenseManager.ActiveLicenseModel?.GUID ?? string.Empty, sessionId.ToString(), loggerCreationTimestamp);
			WorkerExecutionParameters workerExecutionParameters = ExecutionParametersManager.CreateCodeProcessorWorkerExecutionParameters(worker, productExecutionParameters, productExecutionParameters.ExecutionMode, executionMetadata);
			CodeProcessorExecutionResult codeProcessorExecutionResult = ExecuteCodeProcessor(worker, workerExecutionParameters, stopwatch, codeModelWriter, codeModelReader, logger, codeProcessorExecutionId);
			codeProcessorExecutionResult.CustomResultDetails["ExecutionId"] = codeProcessorExecutionId.ToString();
			codeProcessorExecutionsResult.Add(codeProcessorExecutionResult);
			executionStatus = codeProcessorExecutionResult.ExecutionStatus;
		}
		catch (Exception ex)
		{
			stopwatch.Stop();
			executionStatus = new ExecutionStatus(FinalResult.Crashed);
			string details = string.Format("There was an exception trying to execute the code processor worker: " + worker.Name);
			ReportError(ex, details);
			ExecutionStatus executionStatus2 = new ExecutionStatus(FinalResult.Crashed, ex);
			dependencies.ControllerMonitor.ReportExecutionFinishedEvent(codeProcessorExecutionId.ToString(), worker.GetDescriptor(), stopwatch.ElapsedMilliseconds, executionStatus2);
			CodeProcessorExecutionResult codeProcessorExecutionResult2 = new CodeProcessorExecutionResult(worker, executionStatus2);
			codeProcessorExecutionResult2.CustomResultDetails["ExecutionId"] = codeProcessorExecutionId.ToString();
			codeProcessorExecutionsResult.Add(codeProcessorExecutionResult2);
		}
		if (codeModelWriter != null)
		{
			if (NeedsToRestoreLinesOfCodeToLicense(executionStatus) && !dependencies.LicenseManager.TryApplyWorkloadForOnlineLicense(usedLinesOfCode, "LicenseKey", discount: false, out IError error))
			{
				ReportError(new Exception($"Workload restoration ({usedLinesOfCode} LOC) failed."), error.Message);
			}
			dependencies.AssessmentModelManager.AssessmentModelWriter.FinalizeCodeProcessorExecution(worker.GetDescriptor(), executionStatus);
		}
	}

	private bool NeedsToRestoreLinesOfCodeToLicense(ExecutionStatus executionStatus)
	{
		if (usedLinesOfCode > 0 && settings.LicenseSettings.IsOnlineValidation && executionStatus != null)
		{
			return executionStatus.FinalResult != FinalResult.Success;
		}
		return false;
	}

	private CodeProcessorExecutionResult ExecuteCodeProcessor(ICodeProcessorWorker codeProcessorWorker, WorkerExecutionParameters workerExecutionParameters, Stopwatch stopwatch, ICodeModelWriter codeModelWriter, ICodeModelReader codeModelReader, ILogger codeProcessorLogger, Guid codeProcessorExecutionId)
	{
		codeProcessorWorker.Logger = codeProcessorLogger;
		dependencies.ControllerLogger.LogDebug("Executing the worker: " + codeProcessorWorker.Name);
		dependencies.ControllerMonitor.ReportExecutionStartedEvent(codeProcessorExecutionId.ToString(), codeProcessorWorker.GetDescriptor());
		if (codeProcessorWorker is IIsolatedCodeProcessor isolatedCodeProcessor)
		{
			isolatedCodeProcessor.ExecutionId = codeProcessorExecutionId;
		}
		ModifyExecutionParametersIfRequired(ref workerExecutionParameters);
		CodeProcessorExecutionResult codeProcessorExecutionResult = codeProcessorWorker.Execute(workerExecutionParameters, codeModelWriter, codeModelReader);
		dependencies.ControllerLogger.LogDebug("Finished executing the worker: " + codeProcessorWorker.Name);
		dependencies.ControllerMonitor.ReportExecutionFinishedEvent(codeProcessorExecutionId.ToString(), codeProcessorWorker.GetDescriptor(), stopwatch.ElapsedMilliseconds, codeProcessorExecutionResult.ExecutionStatus);
		if (!(codeProcessorWorker is IIsolatedCodeProcessor { Disposed: not false }))
		{
			codeProcessorWorker.Logger = dependencies.ControllerLogger;
		}
		return codeProcessorExecutionResult;
	}

	private void ModifyExecutionParametersIfRequired(ref WorkerExecutionParameters executionParameters)
	{
		if (executionParameters.ExecutionMode == ExecutionMode.Assessment)
		{
			executionParameters.AdditionalParameters["trialModeValue"] = "5";
			executionParameters.AdditionalParameters["TrialModeEnabled"] = "true";
		}
		if (executionParameters.ExecutionMode == ExecutionMode.Assessment && dependencies.TrialModeManager.ShouldEncryptedFilesBeGenerated)
		{
			executionParameters.AdditionalParameters["OutputEncryptionKey"] = Convert.ToBase64String(dependencies.TrialModeManager.TrialModePrivateKey);
			executionParameters.AdditionalParameters["outputEncryptionKey"] = Convert.ToBase64String(dependencies.TrialModeManager.TrialModePrivateKey);
		}
	}

	private ControllerExecutionResult CreateControllerExecutionResult(TimeSpan executionTime, List<CodeProcessorExecutionResult> codeProcessorExecutionsResult)
	{
		int files = codeDescriptor.ProjectDescriptors.Sum((ProjectDescriptor x) => x.FileDescriptors.Count());
		long units = codeDescriptor.Units;
		string unitsType = codeDescriptor.UnitsType;
		int errorCount = errorHandler.ErrorCount;
		long allFileBytes = codeDescriptor.AllFileBytes;
		return new ControllerExecutionResult(files, (int)units, unitsType, errorCount, executionTime, allFileBytes, codeProcessorExecutionsResult);
	}
}
