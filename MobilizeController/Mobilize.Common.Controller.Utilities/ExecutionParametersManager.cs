using System.IO;
using Mobilize.Common.Contracts.CodeProcessor;

namespace Mobilize.Common.Controller.Utilities;

internal static class ExecutionParametersManager
{
	public static string GetLogsPath(ICodeProcessorWorker codeProcessorWorker, ProductExecutionParameters productExecutionParameters)
	{
		return Path.Combine(productExecutionParameters.OutputPath, "Logs", codeProcessorWorker.Name);
	}

	public static string GetLogsPathForController(ProductExecutionParameters productExecutionParameters)
	{
		return Path.Combine(productExecutionParameters.OutputPath, "Logs", "GenericInfrastructureController");
	}

	public static WorkerExecutionParameters CreateCodeProcessorWorkerExecutionParameters(ICodeProcessorWorker codeProcessorWorker, ProductExecutionParameters productExecutionParameters, ExecutionMode executionMode, ExecutionMetadata executionMetadata)
	{
		string logsPath = GetLogsPath(codeProcessorWorker, productExecutionParameters);
		string text = Path.Combine(productExecutionParameters.OutputPath, "Output", codeProcessorWorker.Name);
		string text2 = Path.Combine(productExecutionParameters.OutputPath, "Reports", codeProcessorWorker.Name);
		TouchOutputDirectories(productExecutionParameters.OutputPath, text, text2, logsPath);
		return new WorkerExecutionParameters(productExecutionParameters.InputPath, text, text2, logsPath, executionMode, productExecutionParameters.AdditionalParameters, executionMetadata);
	}

	private static void TouchOutputDirectories(params string[] paths)
	{
		foreach (string path in paths)
		{
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
		}
	}
}
