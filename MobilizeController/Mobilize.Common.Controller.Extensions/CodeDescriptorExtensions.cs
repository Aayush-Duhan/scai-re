using System.Text;
using Mobilize.Common.Contracts.CodeProcessor;

namespace Mobilize.Common.Controller.Extensions;

internal static class CodeDescriptorExtensions
{
	public static string GetSummary(this CodeDescriptor codeDescriptor)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\n\tUnits: " + codeDescriptor.Units);
		stringBuilder.Append("\n\tUnits type: " + codeDescriptor.UnitsType);
		stringBuilder.Append("\n\tAll file bytes: " + codeDescriptor.AllFileBytes);
		stringBuilder.Append("\n\tAll found extensions: " + string.Join(",", codeDescriptor.FoundExtensions));
		return stringBuilder.ToString();
	}
}
