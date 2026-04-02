using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using H.Pipes;
using H.Pipes.AccessControl;
using H.Pipes.Args;
using Mobilize.Common.Contracts.AssessmentModel;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Utils.LoggerUtils;
using Mobilize.Common.Utils.Progress;
using Snowflake.SnowConvertDesktop.Common.Requests;
using Snowflake.SnowConvertDesktop.Common.Responses;
using Snowflake.SnowConvertDesktop.Common.Utils;
using Snowflake.SnowConvertDesktop.Common.Wrappers;

namespace Snowflake.SnowConvertDesktop.Common;

public class CodeProcessorServer : IAsyncDisposable
{
	private const string CommonEfParameterName = "CommonEF";

	private static readonly CodeProcessorMessage CancelResponse = new CodeProcessorMessage("cancelResponse");

	private static readonly CodeProcessorMessage OkResponse = new CodeProcessorMessage("ok");

	private readonly ICodeProcessor internalCodeProcessor;

	private readonly PipeServer<CodeProcessorMessage> server;

	private readonly IExecutionParametersProcessor executionParametersProcessor;

	private readonly bool runningFromCli;

	private readonly CodeProcessorMessage finishWritingToOriginalLogMessage = new CodeProcessorMessage("finishWritingToOriginalLog");

	private CodeProcessorMessage Name { get; }

	private CodeProcessorMessage IsAssessmentAutomaticallyUploaded { get; }

	private CodeProcessorMessage MustValidateScope { get; }

	private CodeProcessorMessage RequireLicense { get; }

	private CodeProcessorMessage SupportedExtensions { get; }

	public CodeProcessorServer(ICodeProcessor codeProcessor, bool runningFromCli, IExecutionParametersProcessor? executionParametersProcessor = null, string pipeName = "scd")
	{
		this.executionParametersProcessor = executionParametersProcessor ?? new DefaultExecutionParametersProcessor();
		this.runningFromCli = runningFromCli;
		server = InitializePipeServer(pipeName);
		internalCodeProcessor = codeProcessor;
		Name = new CodeProcessorMessage("getNameResponse", ((ICodeProcessorProduct)internalCodeProcessor).Name);
		IsAssessmentAutomaticallyUploaded = new CodeProcessorMessage("isAssessmentAutomaticallyUploadedResponse", internalCodeProcessor.IsAssessmentAutomaticallyUploaded);
		MustValidateScope = new CodeProcessorMessage("mustValidateScopeResponse", internalCodeProcessor.MustValidateScope);
		RequireLicense = new CodeProcessorMessage("requiresLicenseResponse", internalCodeProcessor.RequiresLicense);
		SupportedExtensions = new CodeProcessorMessage("supportedExtensionsResponse", internalCodeProcessor.SupportedExtensions);
	}

	private static PipeServer<CodeProcessorMessage> InitializePipeServer(string pipeName)
	{
		PipeServer<CodeProcessorMessage> result = new PipeServer<CodeProcessorMessage>(pipeName);
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			result.AllowUsersReadWrite();
		}
		return result;
	}

	public async Task Start()
	{
		server.ClientDisconnected += async delegate
		{
			await DisposeAsync();
		};
		server.MessageReceived += async delegate(object? _, ConnectionMessageEventArgs<CodeProcessorMessage?> args)
		{
			await HandleClientMessage(args);
		};
		ListenToProgressUpdates();
		await server.StartAsync();
		await Task.Delay(Timeout.InfiniteTimeSpan);
	}

	private void ListenToProgressUpdates()
	{
		if (internalCodeProcessor.ProgressDescriptor != null)
		{
			internalCodeProcessor.ProgressDescriptor.ProgressChanged += async delegate(object _, ProgressChangedEventArgs args)
			{
				await SendProgressDescriptorUpdate(args.Progress);
			};
		}
		if (internalCodeProcessor.ScopeValidationProgressDescriptor != null)
		{
			internalCodeProcessor.ScopeValidationProgressDescriptor.ProgressChanged += async delegate(object _, ProgressChangedEventArgs args)
			{
				await SendScopeValidationProgressDescriptorUpdate(args.Progress);
			};
		}
	}

	private async Task SendProgressDescriptorUpdate(IProgressDescriptor progressDescriptor)
	{
		await server.WriteAsync(ProgressDescriptorWrapper.CreateProgressDescriptorMessage(progressDescriptor, isResponse: false, isScopeValidationProgress: false));
	}

	private async Task SendScopeValidationProgressDescriptorUpdate(IProgressDescriptor progressDescriptor)
	{
		await server.WriteAsync(ProgressDescriptorWrapper.CreateProgressDescriptorMessage(progressDescriptor, isResponse: false, isScopeValidationProgress: true));
	}

	private async Task HandleClientMessage(ConnectionMessageEventArgs<CodeProcessorMessage?> args)
	{
		string text = args.Message?.Tag ?? string.Empty;
		PipeConnection<CodeProcessorMessage> connection = args.Connection;
		if (text == null)
		{
			return;
		}
		switch (text.Length)
		{
		case 7:
			switch (text[0])
			{
			case 'g':
				if (text == "getName")
				{
					await connection.WriteAsync(Name);
				}
				break;
			case 'e':
				if (text == "execute")
				{
					await connection.WriteAsync(Convert(args.Message));
				}
				break;
			}
			break;
		case 17:
			switch (text[0])
			{
			case 'g':
				if (text == "getCodeDescriptor")
				{
					await connection.WriteAsync(GetCodeDescriptor(args.Message));
				}
				break;
			case 'm':
				if (text == "mustValidateScope")
				{
					await connection.WriteAsync(MustValidateScope);
				}
				break;
			}
			break;
		case 33:
			if (text == "isAssessmentAutomaticallyUploaded")
			{
				await connection.WriteAsync(IsAssessmentAutomaticallyUploaded);
			}
			break;
		case 15:
			if (text == "requiresLicense")
			{
				await connection.WriteAsync(RequireLicense);
			}
			break;
		case 19:
			if (text == "supportedExtensions")
			{
				await connection.WriteAsync(SupportedExtensions);
			}
			break;
		case 18:
			if (text == "validateParameters")
			{
				await connection.WriteAsync(ValidateParameters(args.Message));
			}
			break;
		case 13:
			if (text == "validateScope")
			{
				await connection.WriteAsync(ValidateScope(args.Message));
			}
			break;
		case 6:
			if (text == "cancel")
			{
				await connection.WriteAsync(CancelResponse);
			}
			break;
		case 9:
			if (text == "setLogger")
			{
				await connection.WriteAsync(SetLogger(args.Message));
			}
			break;
		case 22:
			if (text == "readProgressDescriptor")
			{
				await connection.WriteAsync(GetProgressDescriptorResponse(isScopeValidationProgress: false));
			}
			break;
		case 37:
			if (text == "readScopeValidationProgressDescriptor")
			{
				await connection.WriteAsync(GetProgressDescriptorResponse(isScopeValidationProgress: true));
			}
			break;
		}
	}

	private CodeProcessorMessage GetProgressDescriptorResponse(bool isScopeValidationProgress)
	{
		if (isScopeValidationProgress)
		{
			return ProgressDescriptorWrapper.CreateProgressDescriptorMessage(internalCodeProcessor.ScopeValidationProgressDescriptor, isResponse: true, isScopeValidationProgress: true);
		}
		return ProgressDescriptorWrapper.CreateProgressDescriptorMessage(internalCodeProcessor.ProgressDescriptor, isResponse: true, isScopeValidationProgress: false);
	}

	private CodeProcessorMessage GetCodeDescriptor(CodeProcessorMessage request)
	{
		CodeDescriptor codeDescriptor = internalCodeProcessor.GetCodeDescriptor(((JsonElement)request.Payload).GetString());
		return new CodeProcessorMessage("getCodeDescriptorResponse", codeDescriptor);
	}

	private CodeProcessorMessage ValidateParameters(CodeProcessorMessage request)
	{
		ValidateParametersRequestPayload? validateParametersRequestPayload = ((JsonElement)request.Payload).Deserialize<ValidateParametersRequestPayload>();
		string errorMessage = validateParametersRequestPayload.ErrorMessage;
		ProductExecutionParameters productExecutionParameters = validateParametersRequestPayload.ProductExecutionParameters;
		productExecutionParameters = executionParametersProcessor.ProcessBeforeValidation(productExecutionParameters);
		bool validationResult = internalCodeProcessor.ValidateParameters(productExecutionParameters, ref errorMessage);
		FileSystemUtils.TryDeleteEmptyDirectories(productExecutionParameters.OutputPath);
		return new CodeProcessorMessage("validateParametersResponse", new ValidateParametersResponsePayload(productExecutionParameters, validationResult, errorMessage));
	}

	private CodeProcessorMessage SetLogger(CodeProcessorMessage setLoggerRequest)
	{
		LoggerWrapper logger = new LoggerWrapper(((JsonElement)setLoggerRequest.Payload).GetString(), autoFlush: true, LogLevel.Info, FinishWritingToOriginalLog, requiresTimestamp: true, runningFromCli);
		((ICodeProcessorWorker)internalCodeProcessor).Logger = logger;
		return OkResponse;
	}

	private void FinishWritingToOriginalLog()
	{
		server.WriteAsync(finishWritingToOriginalLogMessage).Wait();
	}

	private CodeProcessorMessage ValidateScope(CodeProcessorMessage request)
	{
		WorkerExecutionParameters workerExecutionParameters = ((JsonElement)request.Payload).Deserialize<WorkerExecutionParameters>();
		IScopeValidationResult result = internalCodeProcessor.ValidateScope(workerExecutionParameters);
		return new CodeProcessorMessage("validateScopeResponse", new ScopeValidationResultWrapper(result));
	}

	private CodeProcessorMessage Convert(CodeProcessorMessage request)
	{
		ExecuteCodeProcessorRequestPayload executeCodeProcessorRequestPayload = ((JsonElement)request.Payload).Deserialize<ExecuteCodeProcessorRequestPayload>();
		try
		{
			using ICodeModelWriter codeModelWriter = executeCodeProcessorRequestPayload.CreateCodeModelWriter(internalCodeProcessor);
			ICodeModelReader codeModelReader = executeCodeProcessorRequestPayload.CreateCodeModelReader();
			WorkerExecutionParameters workerExecutionParameters = executeCodeProcessorRequestPayload.WorkerExecutionParameters;
			workerExecutionParameters = executionParametersProcessor.ProcessBeforeExecution(workerExecutionParameters);
			CodeProcessorExecutionResult codeProcessorExecutionResult = internalCodeProcessor.Execute(workerExecutionParameters, codeModelWriter, codeModelReader);
			UpdateFinalProgressDescriptor(codeProcessorExecutionResult);
			return new CodeProcessorMessage("executeResponse", new ExecuteCodeProcessorResponsePayload(codeProcessorExecutionResult));
		}
		catch (Exception exception)
		{
			return new CodeProcessorMessage("executeResponse", new ExecuteCodeProcessorResponsePayload(exception));
		}
		finally
		{
			DeleteOutputInAssessmentExecutionIfExists(executeCodeProcessorRequestPayload.WorkerExecutionParameters);
			if (executeCodeProcessorRequestPayload.WorkerExecutionParameters.AdditionalParameters.TryGetValue("CommonEF", out string value))
			{
				DeleteDotMobilizeDirectoryIfExists(value);
			}
		}
	}

	private static void DeleteOutputInAssessmentExecutionIfExists(WorkerExecutionParameters workerExecutionParameters)
	{
		DirectoryInfo parent = Directory.GetParent(workerExecutionParameters.OutputPath);
		if (parent != null && workerExecutionParameters.ExecutionMode != ExecutionMode.Conversion && (!workerExecutionParameters.AdditionalParameters.TryGetValue("trialModeValue", out string _) || workerExecutionParameters.ExecutionMode != ExecutionMode.Assessment))
		{
			FileSystemUtils.TryDeleteDirectory(parent);
		}
	}

	private static void DeleteDotMobilizeDirectoryIfExists(string commonEfPath)
	{
		if (Directory.Exists(commonEfPath))
		{
			FileSystemUtils.TryDeleteDirectory(Directory.GetParent(commonEfPath));
		}
	}

	private void UpdateFinalProgressDescriptor(CodeProcessorExecutionResult executionResult)
	{
		ProgressDescriptorWrapper progressDescriptorWrapper = new ProgressDescriptorWrapper(internalCodeProcessor.ProgressDescriptor);
		progressDescriptorWrapper = progressDescriptorWrapper.UpdateWithFinalStatus(executionResult.ExecutionStatus.FinalResult);
		SendProgressDescriptorUpdate(progressDescriptorWrapper).Wait();
	}

	public async ValueTask DisposeAsync()
	{
		if (internalCodeProcessor is IDisposable disposable)
		{
			disposable.Dispose();
		}
		await server.StopAsync();
		await server.DisposeAsync();
		GC.SuppressFinalize(this);
		Environment.Exit(0);
	}
}
