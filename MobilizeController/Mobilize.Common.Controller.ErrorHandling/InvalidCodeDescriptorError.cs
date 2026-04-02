using System.Reflection;
using Mobilize.Common.Contracts.Controller;

namespace Mobilize.Common.Controller.ErrorHandling;

[Obfuscation(Exclude = true, ApplyToMembers = true)]
public class InvalidCodeDescriptorError : IError
{
	public ErrorKind Kind { get; }

	public ErrorSeverity Severity { get; }

	public string Message { get; set; }

	public InvalidCodeDescriptorError(string message)
	{
		Kind = ErrorKind.InvalidCodeDescriptor;
		Severity = ErrorSeverity.Warning;
		Message = message;
	}
}
