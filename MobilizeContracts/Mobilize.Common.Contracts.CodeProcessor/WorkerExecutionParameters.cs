using System;
using System.Collections.Generic;

namespace Mobilize.Common.Contracts.CodeProcessor;

[Serializable]
public class WorkerExecutionParameters
{
	public string InputPath { get; }

	public string OutputPath { get; }

	public string ReportsPath { get; }

	public string LogsPath { get; }

	public ExecutionMode ExecutionMode { get; }

	public Dictionary<string, string> AdditionalParameters { get; }

	public ExecutionMetadata ExecutionMetadata { get; }

	public WorkerExecutionParameters(string inputPath, string outputPath, string reportsPath, string logsPath, ExecutionMode executionMode, Dictionary<string, string> additionalParameters = null, ExecutionMetadata executionMetadata = null)
	{
		InputPath = inputPath;
		OutputPath = outputPath;
		ReportsPath = reportsPath;
		LogsPath = logsPath;
		ExecutionMode = executionMode;
		AdditionalParameters = additionalParameters ?? new Dictionary<string, string>();
		ExecutionMetadata = executionMetadata;
	}
}
