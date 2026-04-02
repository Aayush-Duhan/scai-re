using Mobilize.Common.Contracts.CodeProcessor;

namespace Snowflake.SnowConvertDesktop.Common.Utils;

public class DefaultExecutionParametersProcessor : IExecutionParametersProcessor
{
	public ProductExecutionParameters ProcessBeforeValidation(ProductExecutionParameters executionParameters)
	{
		return executionParameters;
	}

	public WorkerExecutionParameters ProcessBeforeExecution(WorkerExecutionParameters executionParameters)
	{
		return executionParameters;
	}
}
