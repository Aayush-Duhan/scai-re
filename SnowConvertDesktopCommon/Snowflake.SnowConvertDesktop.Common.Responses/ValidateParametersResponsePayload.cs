using System;
using Mobilize.Common.Contracts.CodeProcessor;

namespace Snowflake.SnowConvertDesktop.Common.Responses;

[Serializable]
public class ValidateParametersResponsePayload
{
	public ProductExecutionParameters ProductExecutionParameters { get; set; }

	public bool ValidationResult { get; set; }

	public string ErrorMessage { get; set; }

	public ValidateParametersResponsePayload(ProductExecutionParameters productExecutionParameters, bool validationResult, string errorMessage)
	{
		ProductExecutionParameters = productExecutionParameters;
		ValidationResult = validationResult;
		ErrorMessage = errorMessage;
	}
}
