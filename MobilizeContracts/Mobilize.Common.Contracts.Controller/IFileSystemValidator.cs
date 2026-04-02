namespace Mobilize.Common.Contracts.Controller;

public interface IFileSystemValidator
{
	FileSystemValidationStatus ValidateInputPath(string inputPath);

	FileSystemValidationStatus ValidateOutputPath(string inputPath, string outputPath);

	FileSystemValidationStatus ValidatePathsOnSubmit(string inputPath, string outputPath);
}
