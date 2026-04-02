using Mobilize.Common.Contracts.Controller;
using Mobilize.Common.Controller.ErrorHandling;
using Mobilize.Common.Controller.Interfaces;

namespace Mobilize.Common.Controller.Utilities;

public class ComposedFileSystemValidator : IComposedFileSystemValidator
{
	private readonly IFileSystemValidator fileSystemValidator;

	public ComposedFileSystemValidator(IFileSystemValidator fileSystemValidator)
	{
		this.fileSystemValidator = fileSystemValidator;
	}

	public bool ValidatePaths(string input, string output, out IError error)
	{
		error = null;
		bool result = true;
		FileSystemValidationStatus inputPathValidationStatus = fileSystemValidator.ValidateInputPath(input);
		FileSystemValidationStatus outputPathValidationStatus = fileSystemValidator.ValidateOutputPath(input, output);
		FileSystemValidationStatus outputPathValidationStatus2 = fileSystemValidator.ValidatePathsOnSubmit(input, output);
		if (!CreateAndReportInputErrorMessage(inputPathValidationStatus, out var errorMessage) || !CreateAndReportOutputErrorMessage(outputPathValidationStatus, out errorMessage) || !CreateAndReportOutputErrorMessage(outputPathValidationStatus2, out errorMessage))
		{
			error = new InvalidParametersError(errorMessage);
			result = false;
		}
		return result;
	}

	private bool CreateAndReportInputErrorMessage(FileSystemValidationStatus inputPathValidationStatus, out string errorMessage)
	{
		errorMessage = string.Empty;
		if (inputPathValidationStatus != FileSystemValidationStatus.OK)
		{
			switch (inputPathValidationStatus)
			{
			case FileSystemValidationStatus.HAS_INVALID_CHARACTERS:
				errorMessage = "The provided input has invalid characters.";
				break;
			case FileSystemValidationStatus.INCORRECT_SYNTAX:
				errorMessage = "The provided input path has incorrect syntax.";
				break;
			case FileSystemValidationStatus.PATH_TOO_LONG:
				errorMessage = "The provided input path is too long.";
				break;
			case FileSystemValidationStatus.NO_READ_PERMISSION:
				errorMessage = "The process does not have reading permissions in the input path.";
				break;
			case FileSystemValidationStatus.DOES_NOT_EXIST:
				errorMessage = "The provided input path does not exists.";
				break;
			case FileSystemValidationStatus.EMPTY_DIRECTORY:
				errorMessage = "The provided input path is an empty directory.";
				break;
			case FileSystemValidationStatus.NETWORK_PATH:
				errorMessage = "The provided input path is a network path.";
				break;
			case FileSystemValidationStatus.INVALID_EXTENSION:
				errorMessage = "The input directory does not have a valid file type.";
				break;
			}
			return false;
		}
		return true;
	}

	private bool CreateAndReportOutputErrorMessage(FileSystemValidationStatus outputPathValidationStatus, out string errorMessage)
	{
		errorMessage = null;
		if (outputPathValidationStatus != FileSystemValidationStatus.OK && outputPathValidationStatus != FileSystemValidationStatus.DIRECTORY_IS_NOT_EMPTY)
		{
			switch (outputPathValidationStatus)
			{
			case FileSystemValidationStatus.HAS_INVALID_CHARACTERS:
				errorMessage = "The provided output has invalid characters.";
				break;
			case FileSystemValidationStatus.INCORRECT_SYNTAX:
				errorMessage = "The provided output path has incorrect syntax.";
				break;
			case FileSystemValidationStatus.PATH_TOO_LONG:
				errorMessage = "The provided output path is too long.";
				break;
			case FileSystemValidationStatus.NO_READ_PERMISSION:
				errorMessage = "The process does not have reading permissions in the output directory.";
				break;
			case FileSystemValidationStatus.NO_WRITE_PERMISSION:
				errorMessage = "The process does not have writing permissions in the output directory.";
				break;
			case FileSystemValidationStatus.NETWORK_PATH:
				errorMessage = "The provided output path is a network path.";
				break;
			case FileSystemValidationStatus.PATH_IS_NOT_DIRECTORY:
				errorMessage = "The output must be a folder.";
				break;
			}
			return false;
		}
		return true;
	}
}
