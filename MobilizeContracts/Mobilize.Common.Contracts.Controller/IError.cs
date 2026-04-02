namespace Mobilize.Common.Contracts.Controller;

public interface IError
{
	ErrorKind Kind { get; }

	ErrorSeverity Severity { get; }

	string Message { get; set; }
}
