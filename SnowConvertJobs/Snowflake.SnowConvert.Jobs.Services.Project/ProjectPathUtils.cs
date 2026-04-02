using System;
using System.IO;
using System.Linq;
using Snowflake.SnowConvert.Jobs.Controller.Configuration;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Jobs.Services.Project;

public static class ProjectPathUtils
{
	private const char ForwardSlash = '/';

	private const char Backslash = '\\';

	public const string ScaiConfigDir = ".scai";

	public const string LogsDir = "logs";

	private const string JobsLogName = "scai_run_{0}.log";

	public static bool ContainsParentTraversal(string path)
	{
		return path.Split(new char[2] { '/', '\\' }, StringSplitOptions.RemoveEmptyEntries).Contains("..");
	}

	public static bool IsRootedPath(string? path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return false;
		}
		if (!path.StartsWith('/') && !path.StartsWith('\\'))
		{
			return Path.IsPathRooted(path);
		}
		return true;
	}

	public static Result<string> ResolveTargetDirectory(string? pathArg)
	{
		try
		{
			return Result<string>.Success(string.IsNullOrWhiteSpace(pathArg) ? Directory.GetCurrentDirectory() : Path.GetFullPath(pathArg));
		}
		catch (Exception ex)
		{
			return Result<string>.Failure("PRJ0002", ("Exception", ex.Message));
		}
	}

	public static string? TryInferProjectNameFromDirectory(string directoryPath)
	{
		string text = directoryPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
		if (string.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		string pathRoot = Path.GetPathRoot(text);
		if (!string.IsNullOrWhiteSpace(pathRoot))
		{
			string b = pathRoot.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
			if (string.Equals(text, b, StringComparison.OrdinalIgnoreCase))
			{
				return null;
			}
		}
		string fileName = Path.GetFileName(text);
		if (!string.IsNullOrWhiteSpace(fileName))
		{
			return fileName;
		}
		return null;
	}

	public static string ToPosixPath(string path)
	{
		string text = path.Trim().Replace('\\', '/');
		if (!text.StartsWith("./"))
		{
			return text;
		}
		string text2 = text;
		return text2.Substring(2, text2.Length - 2);
	}

	public static Result ValidateDirectoryExists(string? path)
	{
		if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
		{
			return Result.Failure("PRJ0010", ("Path", path ?? "(null)"));
		}
		return Result.Success();
	}

	public static Result ValidateRelativePath(string path, string? paramName = null)
	{
		string text = paramName ?? "Path";
		if (IsRootedPath(path))
		{
			return Result.Failure("PRJ0014", ("Parameter", text + " must be project-root-relative"), ("Path", path));
		}
		if (ContainsParentTraversal(path))
		{
			return Result.Failure("PRJ0014", ("Parameter", text + " must not contain '..' segments"), ("Path", path));
		}
		return Result.Success();
	}

	public static Result<string> ToRelativePosixPath(string projectRoot, string absolutePath)
	{
		string relativePath = Path.GetRelativePath(projectRoot, absolutePath);
		if (ContainsParentTraversal(relativePath))
		{
			return Result<string>.Failure("PRJ0014", ("Path", absolutePath), ("ProjectRoot", projectRoot));
		}
		return Result<string>.Success(ToPosixPath(relativePath));
	}

	public static string ResolveLogFilePath(StartupOptions options)
	{
		if (string.IsNullOrWhiteSpace(options.LogFilesDirectory))
		{
			return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".scai", "logs", $"scai_run_{options.ExecutionTimestamp}.log");
		}
		return Path.Combine(options.LogFilesDirectory, $"scai_run_{options.ExecutionTimestamp}.log");
	}
}
