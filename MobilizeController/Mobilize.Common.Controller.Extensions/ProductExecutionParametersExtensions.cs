using System.Text;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Controller.Utilities;

namespace Mobilize.Common.Controller.Extensions;

internal static class ProductExecutionParametersExtensions
{
	public static string GetSummary(this ProductExecutionParameters productExecutionParameters)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (!string.IsNullOrEmpty(productExecutionParameters.ExecutionMode.ToString()))
		{
			stringBuilder.Append("\n\tExecution mode: " + productExecutionParameters.ExecutionMode);
		}
		foreach (string key in productExecutionParameters.AdditionalParameters.Keys)
		{
			if (!PersonalIdentifiableInformationValidator.FieldIsPersonalIdentifiableInformation(key))
			{
				stringBuilder.Append(string.Concat("\n\t" + key + ": ", productExecutionParameters.AdditionalParameters[key]));
			}
		}
		return stringBuilder.ToString();
	}
}
