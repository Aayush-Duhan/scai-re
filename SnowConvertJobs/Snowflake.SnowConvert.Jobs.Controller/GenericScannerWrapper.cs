using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Mobilize.Common.AssessmentModel.Writer;
using Mobilize.Common.Contracts.AssessmentModel;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Utils.LoggerUtils;
using Mobilize.Common.Utils.Progress;
using Mobilize.GenericScanner.Assessment;
using Snowflake.SnowConvertDesktop.Common.Utils;

namespace Snowflake.SnowConvert.Jobs.Controller;

public sealed class GenericScannerWrapper : ICodeProcessorWorker, IAsyncDisposable
{
	private static readonly ISet<string> ExtensionsThatWillBeIgnored = new SortedSet<string> { "snowct" };

	private readonly ICodeProcessorWorker internalWorker;

	private string? currentCodeModelPath;

	private bool disposed;

	public string Name => internalWorker.Name;

	public IEnumerable<string> SupportedExtensions => internalWorker.SupportedExtensions;

	public IProgressDescriptor ProgressDescriptor => internalWorker.ProgressDescriptor;

	public IProgressDescriptor ScopeValidationProgressDescriptor => internalWorker.ScopeValidationProgressDescriptor;

	public ILogger Logger
	{
		get
		{
			return internalWorker.Logger;
		}
		set
		{
			internalWorker.Logger = value;
		}
	}

	public bool MustValidateScope => internalWorker.MustValidateScope;

	public GenericScannerWrapper()
	{
		internalWorker = new GenericScanner(ExtensionsThatWillBeIgnored);
		disposed = false;
	}

	public void Cancel()
	{
		internalWorker.Cancel();
	}

	public CodeProcessorExecutionResult Execute(WorkerExecutionParameters workerExecutionParameters, ICodeModelWriter codeModelWriter, ICodeModelReader codeModelReader)
	{
		if (codeModelWriter is CodeModelWriter codeModelWriter2)
		{
			currentCodeModelPath = codeModelWriter2.OutputPath;
		}
		WorkerExecutionParameters workerExecutionParameters2 = UpdateInputPath(workerExecutionParameters);
		CodeProcessorExecutionResult result = internalWorker.Execute(workerExecutionParameters2, codeModelWriter, codeModelReader);
		PostProcessing(workerExecutionParameters2);
		return result;
	}

	public IScopeValidationResult ValidateScope(WorkerExecutionParameters workerExecutionParameters)
	{
		return internalWorker.ValidateScope(workerExecutionParameters);
	}

	private static void PostProcessing(WorkerExecutionParameters workerExecutionParameters)
	{
		FileSystemUtils.GenericScannerFolderOrganizer(workerExecutionParameters.OutputPath, workerExecutionParameters.ReportsPath);
	}

	public ValueTask DisposeAsync()
	{
		if (disposed)
		{
			return ValueTask.CompletedTask;
		}
		if (currentCodeModelPath != null && Directory.Exists(currentCodeModelPath))
		{
			Directory.Delete(currentCodeModelPath, recursive: true);
		}
		disposed = true;
		return ValueTask.CompletedTask;
	}

	private WorkerExecutionParameters UpdateInputPath(WorkerExecutionParameters parameters)
	{
		if (!parameters.AdditionalParameters.TryGetValue("Arrange", out string value) || value.Equals("False"))
		{
			return parameters;
		}
		return new WorkerExecutionParameters(parameters.InputPath + "_Processed", parameters.OutputPath, parameters.ReportsPath, parameters.LogsPath, parameters.ExecutionMode, parameters.AdditionalParameters, parameters.ExecutionMetadata);
	}
}
