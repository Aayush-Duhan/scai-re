using System;
using Mobilize.Common.Contracts.CodeProcessor;

namespace Snowflake.SnowConvertDesktop.Common.Requests;

[Serializable]
public class ValidateParametersRequestPayload
{
	public ProductExecutionParameters ProductExecutionParameters { get; set; }

	public string ErrorMessage { get; set; }

	public ValidateParametersRequestPayload(ProductExecutionParameters productExecutionParameters, string errorMessage)
	{
		ProductExecutionParameters = productExecutionParameters;
		ErrorMessage = errorMessage;
	}
}
