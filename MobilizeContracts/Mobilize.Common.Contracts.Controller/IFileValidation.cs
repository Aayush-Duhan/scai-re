namespace Mobilize.Common.Contracts.Controller;

public interface IFileValidation
{
	FileValidationState State { get; set; }

	string Message { get; set; }
}
