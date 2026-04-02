using System;
using System.Collections.Generic;
using System.IO;
using Mobilize.Common.Contracts.Controller;
using Mobilize.Common.Controller.Interfaces;
using Mobilize.Common.ElectronCGIAdapter;
using Mobilize.Common.Utils.FileSystemUtils;
using Mobilize.Common.Utils.FileSystemUtils.Interfaces;
using Newtonsoft.Json.Linq;

namespace Snowflake.SnowConvert.Jobs.Services.PathValidation;

public class PathValidationServer(IIsolationController controller) : ICgiServer
{
	private readonly IFileSystem fileSystem = FileSystem.CreateInstance();

	private const int AverageLengthOfRelativeDbPath = 70;

	private const int MaxSqliteDbPathLength = 504;

	private static readonly string[] EtlSupportedExtensions = new string[4] { ".dtsx", ".conmgr", ".pbit", ".xml" };

	private static readonly string[] SourceInputSupportedExtensions = new string[1] { ".sql" };

	public string Prefix => "path-validation";

	public void SubscribeConnection(IExecutionConnection connection)
	{
		connection.On<string, FileSystemValidationStatus>("validateInputPath", ValidateInputPath);
		connection.On("validateOutputPath", delegate(JObject parameters)
		{
			string inputPath = parameters["input"]?.Value<string>();
			string outputPath = parameters["output"]?.Value<string>();
			return ValidateOutputPath(outputPath, inputPath);
		});
		connection.On("validatePathsOnSubmit", delegate(JObject parameters)
		{
			string inputPath = parameters["input"]?.Value<string>();
			string outputPath = parameters["output"].Value<string>();
			return controller.FileSystemValidator.ValidatePathsOnSubmit(inputPath, outputPath);
		});
		connection.On("validateEtlInputPath", delegate(JObject parameters)
		{
			string etlInputPath = parameters["etlInputPath"]?.Value<string>();
			string input = parameters["inputPath"].Value<string>();
			return ValidateEtlInputPath(etlInputPath, input);
		});
	}

	private FileSystemValidationStatus ValidateInputPath(string input)
	{
		FileSystemValidationStatus fileSystemValidationStatus = controller.FileSystemValidator.ValidateInputPath(input);
		if (fileSystemValidationStatus != FileSystemValidationStatus.OK)
		{
			return fileSystemValidationStatus;
		}
		if (!PathHasFilesWithExtensions(input, SourceInputSupportedExtensions))
		{
			return FileSystemValidationStatus.EMPTY_DIRECTORY;
		}
		return FileSystemValidationStatus.OK;
	}

	private FileSystemValidationStatus ValidateEtlInputPath(string etlInputPath, string input)
	{
		FileSystemValidationStatus fileSystemValidationStatus = controller.FileSystemValidator.ValidateInputPath(etlInputPath);
		if (fileSystemValidationStatus != FileSystemValidationStatus.OK)
		{
			return fileSystemValidationStatus;
		}
		if (!string.IsNullOrWhiteSpace(input) && ArePathsEquivalentOrNested(input, etlInputPath))
		{
			return FileSystemValidationStatus.EQUIVALENT_PATHS;
		}
		if (!PathHasFilesWithExtensions(etlInputPath, EtlSupportedExtensions))
		{
			return FileSystemValidationStatus.EMPTY_DIRECTORY;
		}
		return FileSystemValidationStatus.OK;
	}

	private static string NormalizePathForComparison(string path)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			return path;
		}
		try
		{
			return Path.TrimEndingDirectorySeparator(Path.GetFullPath(path)).Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar);
		}
		catch
		{
			return path;
		}
	}

	private bool ArePathsEquivalentOrNested(string basePath, string pathToCheck)
	{
		if (fileSystem.ArePathsEqual(basePath, pathToCheck))
		{
			return true;
		}
		string text = NormalizePathForComparison(basePath);
		return NormalizePathForComparison(pathToCheck).StartsWith(string.Concat(str1: new ReadOnlySpan<char>(Path.DirectorySeparatorChar), str0: text), StringComparison.Ordinal);
	}

	private FileSystemValidationStatus ValidateOutputPath(string outputPath, string? inputPath)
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
		if (!string.IsNullOrWhiteSpace(inputPath) && fileSystem.ArePathsEqual(inputPath, outputPath))
		{
			return FileSystemValidationStatus.EQUIVALENT_PATHS;
		}
		if (AccessibleDirectoryIsEmpty(outputPath))
		{
			return FileSystemValidationStatus.OK;
		}
		return FileSystemValidationStatus.DIRECTORY_IS_NOT_EMPTY;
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

	private static string NormalizeForPrefixChecks(string path)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			return path;
		}
		return Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
	}

	public bool PathHasFilesWithExtensions(string path, IEnumerable<string> extensions)
	{
		try
		{
			if (!Directory.Exists(path))
			{
				return false;
			}
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (string extension2 in extensions)
			{
				if (!string.IsNullOrWhiteSpace(extension2))
				{
					hashSet.Add(extension2);
				}
			}
			foreach (string item in Directory.EnumerateFiles(path, "*", SearchOption.AllDirectories))
			{
				string extension = Path.GetExtension(item);
				if (!string.IsNullOrEmpty(extension) && hashSet.Contains(extension))
				{
					return true;
				}
			}
			return false;
		}
		catch (Exception)
		{
			return false;
		}
	}
}
