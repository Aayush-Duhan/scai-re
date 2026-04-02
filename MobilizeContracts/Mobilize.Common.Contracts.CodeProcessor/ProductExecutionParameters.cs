using System;
using System.Collections.Generic;

namespace Mobilize.Common.Contracts.CodeProcessor;

[Serializable]
public class ProductExecutionParameters
{
	public string InputPath { get; }

	public string OutputPath { get; }

	public ExecutionMode ExecutionMode { get; }

	public Dictionary<string, string> AdditionalParameters { get; }

	public ProductExecutionParameters(string inputPath, string outputPath, ExecutionMode executionMode, Dictionary<string, string> additionalParameters = null)
	{
		InputPath = inputPath;
		OutputPath = outputPath;
		ExecutionMode = executionMode;
		AdditionalParameters = additionalParameters ?? new Dictionary<string, string>();
	}
}
