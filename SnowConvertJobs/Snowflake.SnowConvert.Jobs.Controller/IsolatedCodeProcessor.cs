using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using H.Pipes;
using H.Pipes.Args;
using Mobilize.Common.Contracts.AssessmentModel;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Controller.Interfaces;
using Mobilize.Common.Controller.Model;
using Mobilize.Common.Utils.LoggerUtils;
using Mobilize.Common.Utils.Progress;
using Mobilize.Product.Licensing.Manager.DTOs;
using Snowflake.SnowConvert.Jobs.Controller.Utils;
using Snowflake.SnowConvertDesktop.Common.Requests;
using Snowflake.SnowConvertDesktop.Common.Responses;
using Snowflake.SnowConvertDesktop.Common.Utils;
using Snowflake.SnowConvertDesktop.Common.Wrappers;

namespace Snowflake.SnowConvert.Jobs.Controller;

public class IsolatedCodeProcessor : IIsolatedCodeProcessor, ICodeProcessor, ICodeProcessorProduct, ICodeProcessorWorker, IAsyncDisposable
{
	private const string DotMobilizeDirectoryName = ".mobilize";

	private readonly PipeClient<CodeProcessorMessage> client;

	private readonly IsolatedProgressDescriptor progressDescriptor;

	private readonly IsolatedProgressDescriptor scopeValidationProgressDescriptor;

	private readonly string environment;

	private readonly Action<string>? postProcessor;

	private ILogger? logger;

	private Process? isolatedProcess;

	private bool isCurrentlyBeingExecuted;

	private string? currentCodeModelPath;

	private bool disposed;

	private readonly bool ignoreLicense;

	private readonly bool throwCodeProcessorExceptions;

	private readonly bool runningFromCli;

	private readonly VersionInfoProvider versionInfoProvider;

	private readonly string pipeName;

	private string? nameFromIsolatedCodeProcessor;

	public bool Disposed => disposed;

	public Guid ExecutionId { get; set; }

	public IsolatedCodeProcessorType IsolatedCodeProcessorType { get; }

	public IEnumerable<string> SupportedExtensions => from element in ((JsonElement)SendMessageAndWaitForResponse(new CodeProcessorMessage("supportedExtensions"), "supportedExtensionsResponse").Result.Payload).EnumerateArray()
		select element.GetString();

	public IProgressDescriptor ProgressDescriptor => progressDescriptor;

	public IProgressDescriptor ScopeValidationProgressDescriptor => scopeValidationProgressDescriptor;

	ILogger? ICodeProcessorWorker.Logger
	{
		get
		{
			return logger;
		}
		set
		{
			SetLogger(value);
		}
	}

	public bool MustValidateScope => ((JsonElement)SendMessageAndWaitForResponse(new CodeProcessorMessage("mustValidateScope"), "mustValidateScopeResponse").Result.Payload).GetBoolean();

	private string NameFromIsolatedCodeProcessor => nameFromIsolatedCodeProcessor ?? (nameFromIsolatedCodeProcessor = ((JsonElement)SendMessageAndWaitForResponse(new CodeProcessorMessage("getName"), "getNameResponse").Result.Payload).GetString());

	string ICodeProcessorProduct.Name => NameFromIsolatedCodeProcessor;

	string ICodeProcessorWorker.Name => NameFromIsolatedCodeProcessor;

	ILogger? ICodeProcessorProduct.Logger
	{
		get
		{
			return logger;
		}
		set
		{
			SetLogger(value);
		}
	}

	public bool RequiresLicense
	{
		get
		{
			if (!ignoreLicense)
			{
				return ((JsonElement)SendMessageAndWaitForResponse(new CodeProcessorMessage("requiresLicense"), "requiresLicenseResponse").Result.Payload).GetBoolean();
			}
			return false;
		}
	}

	public bool IsAssessmentAutomaticallyUploaded
	{
		get
		{
			return ((JsonElement)SendMessageAndWaitForResponse(new CodeProcessorMessage("isAssessmentAutomaticallyUploaded"), "isAssessmentAutomaticallyUploadedResponse").Result.Payload).GetBoolean();
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public LicenseSettings LicenseSettings { get; }

	public IScopeValidationResult ValidateScope(WorkerExecutionParameters workerExecutionParameters)
	{
		AppendAppVersion(ref workerExecutionParameters);
		CodeProcessorMessage request = new CodeProcessorMessage("validateScope", workerExecutionParameters);
		return ((JsonElement)SendMessageAndWaitForResponse(request, "validateScopeResponse").Result.Payload).Deserialize<ScopeValidationResultWrapper>();
	}

	private void SetLogger(ILogger? newLogger)
	{
		logger = newLogger;
		if (newLogger != null)
		{
			SendMessageAndWaitForResponse(new CodeProcessorMessage("setLogger", newLogger.LogFilePath), "ok");
		}
	}

	private void DisposeCurrentLogger()
	{
		logger?.Dispose();
	}

	public IsolatedCodeProcessor(IsolatedCodeProcessorType isolatedCodeProcessorType, LicenseSettings licenseSettings, string environment, bool ignoreLicense, bool throwCodeProcessorExceptions = true, Action<string>? postProcessor = null, bool runningFromCli = false, string pipeName = "scd")
	{
		versionInfoProvider = new VersionInfoProvider();
		this.pipeName = pipeName;
		this.environment = environment;
		client = InitializePipeClient(this.pipeName);
		IsolatedCodeProcessorType = isolatedCodeProcessorType;
		LicenseSettings = licenseSettings;
		progressDescriptor = InitializeProgressDescriptor();
		scopeValidationProgressDescriptor = InitializeScopeValidationProgressDescriptor();
		isCurrentlyBeingExecuted = false;
		currentCodeModelPath = null;
		this.postProcessor = postProcessor;
		this.ignoreLicense = ignoreLicense;
		this.throwCodeProcessorExceptions = throwCodeProcessorExceptions;
		this.runningFromCli = runningFromCli;
	}

	private static PipeClient<CodeProcessorMessage> InitializePipeClient(string pipeName)
	{
		return new PipeClient<CodeProcessorMessage>(pipeName);
	}

	private IsolatedProgressDescriptor InitializeProgressDescriptor()
	{
		CodeProcessorMessage readProgressDescriptorMessage = new CodeProcessorMessage("readProgressDescriptor");
		return new IsolatedProgressDescriptor(ReadActualProgressDescriptor);
		async Task<IProgressDescriptor> ReadActualProgressDescriptor()
		{
			return ((JsonElement)(await SendMessageAndWaitForResponse(readProgressDescriptorMessage, "progressDescriptorResponse")).Payload).Deserialize<ProgressDescriptorWrapper>();
		}
	}

	private IsolatedProgressDescriptor InitializeScopeValidationProgressDescriptor()
	{
		CodeProcessorMessage readProgressDescriptorMessage = new CodeProcessorMessage("readScopeValidationProgressDescriptor");
		return new IsolatedProgressDescriptor(ReadActualProgressDescriptor);
		async Task<IProgressDescriptor> ReadActualProgressDescriptor()
		{
			return ((JsonElement)(await SendMessageAndWaitForResponse(readProgressDescriptorMessage, "scopeValidationProgressDescriptorResponse")).Payload).Deserialize<ProgressDescriptorWrapper>();
		}
	}

	public async Task StartConnection()
	{
		StartRemoteProcess();
		client.MessageReceived += MessageHandler;
		if (!(await ErrorManagement.Retry(async delegate
		{
			if (isolatedProcess == null || isolatedProcess.HasExited)
			{
				return false;
			}
			await client.ConnectAsync();
			return client.Connection != null && client.Connection.IsConnected;
		})) && throwCodeProcessorExceptions)
		{
			throw new CodeProcessorException("Unable to start connection to code processor process.");
		}
	}

	private void MessageHandler(object? o, ConnectionMessageEventArgs<CodeProcessorMessage?> args)
	{
		if (args.Message != null)
		{
			switch (args.Message.Tag)
			{
			case "progressDescriptorUpdate":
				progressDescriptor.Update(((JsonElement)args.Message.Payload).Deserialize<ProgressDescriptorWrapper>());
				break;
			case "scopeValidationProgressDescriptorUpdate":
				scopeValidationProgressDescriptor.Update(((JsonElement)args.Message.Payload).Deserialize<ProgressDescriptorWrapper>());
				break;
			case "finishWritingToOriginalLog":
				DisposeCurrentLogger();
				break;
			}
		}
	}

	private void StartRemoteProcess()
	{
		StartProcess(GetRemoteProcessAbsolutePath(), PrepareRemoteProcessArguments());
	}

	private void StartProcess(string? executablePath, string arguments)
	{
		if (executablePath == null)
		{
			throw new NotSupportedException("An executable path for the corresponding code processor type was not found");
		}
		isolatedProcess = new Process
		{
			StartInfo = new ProcessStartInfo
			{
				FileName = executablePath,
				Arguments = arguments,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				RedirectStandardInput = true,
				WindowStyle = ProcessWindowStyle.Hidden,
				CreateNoWindow = true
			}
		};
		if (runningFromCli)
		{
			isolatedProcess.OutputDataReceived += delegate
			{
			};
		}
		isolatedProcess.EnableRaisingEvents = true;
		isolatedProcess.Start();
		isolatedProcess.BeginOutputReadLine();
		isolatedProcess.BeginErrorReadLine();
	}

	private string? GetRemoteProcessAbsolutePath()
	{
		IsolatedCodeProcessorType isolatedCodeProcessorType = IsolatedCodeProcessorType;
		return DynamicPathCalculator.GetAbsolutePathForFile(IsolatedCodeProcessorType, isolatedCodeProcessorType switch
		{
			IsolatedCodeProcessorType.Dummy => "Snowflake.SnowConvertDesktop.Dummy", 
			IsolatedCodeProcessorType.Python => "Snowflake.SnowConvertDesktop.Python", 
			_ => "Snowflake.SnowConvertDesktop.Sql", 
		}, isExecutable: true);
	}

	private string PrepareRemoteProcessArguments()
	{
		return IsolatedCodeProcessorType switch
		{
			IsolatedCodeProcessorType.Oracle => $"{environment} Oracle {runningFromCli} {pipeName}", 
			IsolatedCodeProcessorType.Teradata => $"{environment} Teradata {runningFromCli} {pipeName}", 
			IsolatedCodeProcessorType.SqlServer => $"{environment} Transact {runningFromCli} {pipeName}", 
			IsolatedCodeProcessorType.Redshift => $"{environment} Redshift {runningFromCli} {pipeName}", 
			IsolatedCodeProcessorType.BigQuery => $"{environment} BigQuery {runningFromCli} {pipeName}", 
			IsolatedCodeProcessorType.AzureSynapse => $"{environment} Synapse {runningFromCli} {pipeName}", 
			IsolatedCodeProcessorType.Sybase => $"{environment} Sybase {runningFromCli} {pipeName}", 
			IsolatedCodeProcessorType.Greenplum => $"{environment} Greenplum {runningFromCli} {pipeName}", 
			IsolatedCodeProcessorType.Databricks => $"{environment} Databricks {runningFromCli} {pipeName}", 
			IsolatedCodeProcessorType.Spark => $"{environment} Spark {runningFromCli} {pipeName}", 
			IsolatedCodeProcessorType.Postgresql => $"{environment} Postgresql {runningFromCli} {pipeName}", 
			IsolatedCodeProcessorType.Netezza => $"{environment} Netezza {runningFromCli} {pipeName}", 
			IsolatedCodeProcessorType.Vertica => $"{environment} Vertica {runningFromCli} {pipeName}", 
			IsolatedCodeProcessorType.Hive => $"{environment} Hive {runningFromCli} {pipeName}", 
			IsolatedCodeProcessorType.Db2 => $"{environment} Db2 {runningFromCli} {pipeName}", 
			IsolatedCodeProcessorType.Python => $"{environment} {runningFromCli} {pipeName}", 
			IsolatedCodeProcessorType.Dummy => $"{runningFromCli} {pipeName}", 
			_ => environment, 
		};
	}

	public async Task<bool> Disconnect(bool isCancelling = false)
	{
		if (isCurrentlyBeingExecuted && !isCancelling)
		{
			return false;
		}
		DeleteCodeModelIfNecessary();
		if (client.Connection != null && client.Connection.IsConnected)
		{
			await client.DisconnectAsync();
		}
		isolatedProcess?.Dispose();
		isCurrentlyBeingExecuted = false;
		return true;
	}

	private void DeleteCodeModelIfNecessary()
	{
		if (currentCodeModelPath != null && Directory.Exists(currentCodeModelPath))
		{
			Directory.Delete(currentCodeModelPath, recursive: true);
		}
	}

	private async Task<CodeProcessorMessage> SendMessageAndWaitForResponse(CodeProcessorMessage request, string expectedTag)
	{
		TaskCompletionSource<CodeProcessorMessage> responseSource = new TaskCompletionSource<CodeProcessorMessage>();
		client.MessageReceived += ResultListener;
		isolatedProcess.ErrorDataReceived += ErrorListener;
		await client.WriteAsync(request);
		CodeProcessorMessage result = await responseSource.Task;
		isolatedProcess.ErrorDataReceived -= ErrorListener;
		client.MessageReceived -= ResultListener;
		return result;
		void ErrorListener(object? sender, DataReceivedEventArgs args)
		{
			if (args.Data != null || isolatedProcess.HasExited)
			{
				string text = (string.IsNullOrWhiteSpace(args.Data) ? "EMPTY" : args.Data);
				if (isolatedProcess.HasExited)
				{
					responseSource.TrySetException(new CodeProcessorException($"Isolated process has unexpectedly finished. Exit code: [{isolatedProcess.ExitCode}]. Error message: [{text}]."));
				}
				else
				{
					responseSource.TrySetException(new CodeProcessorException("An exception occurs when communicating with code processor server: [" + text + "]. "));
				}
			}
		}
		void ResultListener(object? sender, ConnectionMessageEventArgs<CodeProcessorMessage?> args)
		{
			if (args.Message?.Tag == expectedTag)
			{
				responseSource.TrySetResult(args.Message);
			}
		}
	}

	public async ValueTask DisposeAsync()
	{
		if (!disposed)
		{
			GC.SuppressFinalize(this);
			await Disconnect(isCancelling: true);
			await client.DisposeAsync();
			disposed = true;
		}
	}

	public CodeDescriptor GetCodeDescriptor(string inputFolder)
	{
		CodeProcessorMessage request = new CodeProcessorMessage("getCodeDescriptor", inputFolder);
		return ((JsonElement)SendMessageAndWaitForResponse(request, "getCodeDescriptorResponse").Result.Payload).Deserialize<CodeDescriptor>();
	}

	public bool ValidateParameters(ProductExecutionParameters productExecutionParameters, ref string errorMessage)
	{
		ValidateParametersResponsePayload validateParametersResponsePayload = ((JsonElement)SendMessageAndWaitForResponse(new CodeProcessorMessage("validateParameters", new ValidateParametersRequestPayload(productExecutionParameters, errorMessage)), "validateParametersResponse").Result.Payload).Deserialize<ValidateParametersResponsePayload>();
		errorMessage = validateParametersResponsePayload.ErrorMessage;
		OverwriteAdditionalParameters(productExecutionParameters.AdditionalParameters, validateParametersResponsePayload.ProductExecutionParameters.AdditionalParameters);
		RemoveDotMobilizeDirectoryIfItWasCreated(productExecutionParameters.OutputPath);
		return validateParametersResponsePayload.ValidationResult;
	}

	private static void RemoveDotMobilizeDirectoryIfItWasCreated(string outputPath)
	{
		string path = Path.Combine(outputPath, ".mobilize");
		if (Directory.Exists(path))
		{
			Directory.Delete(path, recursive: true);
		}
	}

	private static void OverwriteAdditionalParameters(IDictionary<string, string> originalParameters, Dictionary<string, string> updatedParameters)
	{
		foreach (KeyValuePair<string, string> updatedParameter in updatedParameters)
		{
			originalParameters[updatedParameter.Key] = updatedParameter.Value;
		}
	}

	public void Cancel()
	{
		Disconnect(isCancelling: true).Wait();
	}

	public CodeProcessorExecutionResult Execute(WorkerExecutionParameters workerExecutionParameters, ICodeModelWriter codeModelWriter, ICodeModelReader codeModelReader)
	{
		isCurrentlyBeingExecuted = true;
		currentCodeModelPath = codeModelWriter.Path;
		AppendAppVersion(ref workerExecutionParameters);
		CodeProcessorMessage request = new CodeProcessorMessage("execute", new ExecuteCodeProcessorRequestPayload(ExecutionId, currentCodeModelPath, workerExecutionParameters));
		try
		{
			if (!((JsonElement)SendMessageAndWaitForResponse(request, "executeResponse").Result.Payload).Deserialize<ExecuteCodeProcessorResponsePayload>().TryReadResult(out CodeProcessorExecutionResult result, out Exception exception))
			{
				throw exception;
			}
			postProcessor?.Invoke(GetRealOutputPath(workerExecutionParameters));
			return result;
		}
		finally
		{
			isCurrentlyBeingExecuted = false;
		}
	}

	private void AppendAppVersion(ref WorkerExecutionParameters executionParameters)
	{
		executionParameters.AdditionalParameters["AppVersion"] = versionInfoProvider.GetVersionInfo().AppVersion;
	}

	private static string GetRealOutputPath(WorkerExecutionParameters executionParameters)
	{
		if (executionParameters.AdditionalParameters.TryGetValue("Root", out string value))
		{
			return value;
		}
		return executionParameters.OutputPath;
	}
}
