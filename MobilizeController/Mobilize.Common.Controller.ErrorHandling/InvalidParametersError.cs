using System.Reflection;
using Mobilize.Common.Contracts.Controller;

namespace Mobilize.Common.Controller.ErrorHandling;

[Obfuscation(Exclude = true, ApplyToMembers = true)]
public class InvalidParametersError : IError
{
	public ErrorKind Kind { get; }

	public ErrorSeverity Severity { get; }

	public string Message { get; set; }

	public InvalidParametersError(string message)
	{
		Message = message;
		Kind = ErrorKind.InvalidParameters;
		Severity = ErrorSeverity.Warning;
	}
}
