using System.Diagnostics.CodeAnalysis;
using System.IO;
using Mobilize.Common.Contracts.CodeProcessor;

namespace Snowflake.SnowConvertDesktop.Common.Utils;

[ExcludeFromCodeCoverage]
public class SparkExecutionParametersProcessor : IExecutionParametersProcessor
{
	public ProductExecutionParameters ProcessBeforeValidation(ProductExecutionParameters executionParameters)
	{
		if (executionParameters.ExecutionMode == ExecutionMode.Assessment)
		{
			executionParameters.AdditionalParameters["ConfidentialMode"] = "true";
		}
		return executionParameters;
	}

	public WorkerExecutionParameters ProcessBeforeExecution(WorkerExecutionParameters executionParameters)
	{
		executionParameters.AdditionalParameters["Root"] = executionParameters.AdditionalParameters["Root"].TrimEnd(Path.DirectorySeparatorChar);
		return executionParameters;
	}
}
