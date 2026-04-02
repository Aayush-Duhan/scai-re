using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Mobilize.Common.Contracts.Controller;
using Mobilize.Common.Controller.Model;
using Mobilize.Common.Utils.FileSystemUtils;
using Mobilize.Common.Utils.FileSystemUtils.Interfaces;

namespace Mobilize.Common.Controller.Utilities;

public class FileSystemValidator : IFileSystemValidator
{
	private const int MaxSqliteDbPathLength = 504;

	private const int AverageLengthOfRelativeDbPath = 70;

	private readonly IFileSystem fileSystem;

	private readonly IEnumerable<string> supportedFileExtensions;

	public FileSystemValidator(ProductSettings productSettings, IFileSystem fileSystem = null)
	{
		this.fileSystem = fileSystem ?? FileSystem.CreateInstance();
		supportedFileExtensions = productSettings.SupportedExtensions;
	}

	public FileSystemValidationStatus ValidateOutputPath(string inputPath, string outputPath)
	{
		FileSystemValidationStatus fileSystemValidationStatus = ValidatePath(outputPath, isOutputPath: true);
		if (fileSystemValidationStatus != FileSystemValidationStatus.OK)
		{
			return fileSystemValidationStatus;
		}
		if (!fileSystem.CanReadPath(outputPath))
		{
			return FileSystemValidationStatus.NO_READ_PERMISSION;
		}
		if (fileSystem.ArePathsEqual(inputPath, outputPath))
		{
			return FileSystemValidationStatus.EQUIVALENT_PATHS;
		}
		if (AccessibleDirectoryIsEmpty(outputPath))
		{
			return FileSystemValidationStatus.OK;
		}
		return FileSystemValidationStatus.DIRECTORY_IS_NOT_EMPTY;
	}

	public FileSystemValidationStatus ValidatePathsOnSubmit(string inputPath, string outputPath)
	{
		FileSystemValidationStatus fileSystemValidationStatus = ValidateOutputPathOnSubmit(outputPath);
		if (fileSystemValidationStatus != FileSystemValidationStatus.OK)
		{
			return fileSystemValidationStatus;
		}
		return ValidateDirectoryPath(inputPath);
	}

	private FileSystemValidationStatus ValidateOutputPathOnSubmit(string outputPath)
	{
		if (!fileSystem.CanWriteToPath(outputPath))
		{
			return FileSystemValidationStatus.NO_WRITE_PERMISSION;
		}
		if (!fileSystem.PathIsFolder(outputPath) && !fileSystem.TryCreateFolder(outputPath))
		{
			return FileSystemValidationStatus.PATH_IS_NOT_DIRECTORY;
		}
		return FileSystemValidationStatus.OK;
	}

	public FileSystemValidationStatus ValidateInputPath(string inputPath)
	{
		FileSystemValidationStatus fileSystemValidationStatus = ValidatePath(inputPath, isOutputPath: false);
		if (fileSystemValidationStatus != FileSystemValidationStatus.OK)
		{
			return fileSystemValidationStatus;
		}
		if (!fileSystem.CanReadPath(inputPath))
		{
			return FileSystemValidationStatus.NO_READ_PERMISSION;
		}
		if (!fileSystem.DirectoryExists(inputPath) && !fileSystem.FileExists(inputPath))
		{
			return FileSystemValidationStatus.DOES_NOT_EXIST;
		}
		if (fileSystem.PathIsFolder(inputPath))
		{
			if (!fileSystem.IsDirectoryEmpty(inputPath))
			{
				return FileSystemValidationStatus.OK;
			}
			return FileSystemValidationStatus.EMPTY_DIRECTORY;
		}
		return ValidateFilePath(inputPath);
	}

	private FileSystemValidationStatus ValidatePath(string path, bool isOutputPath)
	{
		if (path == string.Empty)
		{
			return FileSystemValidationStatus.DOES_NOT_EXIST;
		}
		if (PathExceedsMaxLength(path, isOutputPath))
		{
			return FileSystemValidationStatus.PATH_TOO_LONG;
		}
		if (fileSystem.PathHasInvalidChars(path))
		{
			return FileSystemValidationStatus.HAS_INVALID_CHARACTERS;
		}
		if (fileSystem.IsNetworkPath(path))
		{
			return FileSystemValidationStatus.NETWORK_PATH;
		}
		if (!fileSystem.PathHasCorrectSyntax(path))
		{
			return FileSystemValidationStatus.INCORRECT_SYNTAX;
		}
		return FileSystemValidationStatus.OK;
	}

	private bool PathExceedsMaxLength(string path, bool isOutputPath)
	{
		if (fileSystem.PathExceedsMaxLength(path))
		{
			return true;
		}
		if (!isOutputPath)
		{
			return false;
		}
		return path.Length + 70 > 504;
	}

	private FileSystemValidationStatus ValidateDirectoryPath(string path)
	{
		if (fileSystem.IsDirectoryEmpty(path))
		{
			return FileSystemValidationStatus.EMPTY_DIRECTORY;
		}
		try
		{
			if (supportedFileExtensions.Contains(".*") || fileSystem.FolderContainsExtension(path, supportedFileExtensions))
			{
				return FileSystemValidationStatus.OK;
			}
			return FileSystemValidationStatus.INVALID_EXTENSION;
		}
		catch (UnauthorizedAccessException)
		{
			return FileSystemValidationStatus.NO_READ_PERMISSION;
		}
	}

	private FileSystemValidationStatus ValidateFilePath(string path)
	{
		try
		{
			if (supportedFileExtensions.Contains(".*") || supportedFileExtensions.Contains<string>(Path.GetExtension(path)))
			{
				return FileSystemValidationStatus.OK;
			}
			return FileSystemValidationStatus.INVALID_EXTENSION;
		}
		catch (UnauthorizedAccessException)
		{
			return FileSystemValidationStatus.NO_READ_PERMISSION;
		}
	}

	private bool AccessibleDirectoryIsEmpty(string outputPath)
	{
		try
		{
			return fileSystem.IsDirectoryEmpty(outputPath);
		}
		catch (Exception)
		{
			return true;
		}
	}
}
