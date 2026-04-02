using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Snowflake.AiVerification.Models;

namespace Snowflake.AiVerification.Utils;

public static class FileSystemUtils
{
	private const string TopLevelCodeUnitsReportPattern = "TopLevelCodeUnits.*.*.csv";

	private const string ObjectReferencesReportPattern = "ObjectReferences.*.*.csv";

	public const string SnowConvertToolName = "SnowConvert";

	public const string OutputDirectoryName = "Output";

	public static void CreateParentDirectoryIfNotExists(string path)
	{
		Directory.GetParent(path)?.Create();
	}

	public static string FormatStagePathFragment(string pathFragment)
	{
		return pathFragment.Replace("\\", "/");
	}

	public static string FormatWindowsPathFragment(string pathFragment)
	{
		return pathFragment.Replace("/", "\\");
	}

	public static string CombineStagePath(params string[] fragments)
	{
		return FormatStagePathFragment(Path.Combine(fragments));
	}

	public static string? FindTopLevelCodeUnitsReport(string convertedCodeDirectoryPath)
	{
		return Directory.EnumerateFiles(Path.Combine(convertedCodeDirectoryPath, "Reports"), "TopLevelCodeUnits.*.*.csv", SearchOption.AllDirectories).FirstOrDefault();
	}

	public static string? FindObjectReferencesReport(string convertedCodeDirectoryPath)
	{
		return Directory.EnumerateFiles(Path.Combine(convertedCodeDirectoryPath, "Reports"), "ObjectReferences.*.*.csv", SearchOption.AllDirectories).FirstOrDefault();
	}

	public static string GenerateTempWorkingDirectoryPath(string jobId)
	{
		string text = Path.Combine(Path.GetTempPath(), "ai-verification", jobId);
		Directory.CreateDirectory(text);
		return text;
	}

	public static string? ComputeFullSourcePath(CodePaths? codePaths, string? relativePath)
	{
		if (!codePaths.HasValue || relativePath == null)
		{
			return null;
		}
		return Path.Join(codePaths.Value.SourceDirectoryPath, FormatPathFragmentIfNeeded(relativePath));
	}

	public static string? ComputeFullConvertedPath(CodePaths? codePaths, string? relativePath)
	{
		if (!codePaths.HasValue || relativePath == null)
		{
			return null;
		}
		return Path.Join(codePaths.Value.ConvertedDirectoryPath, "Output", "SnowConvert", FormatPathFragmentIfNeeded(relativePath));
	}

	public static string? ComputeFullSourcePath(CodePaths codePaths, string? relativePath)
	{
		if (relativePath == null)
		{
			return null;
		}
		return Path.Join(codePaths.SourceDirectoryPath, FormatPathFragmentIfNeeded(relativePath));
	}

	public static string? ComputeFullConvertedPath(CodePaths codePaths, string? relativePath)
	{
		if (relativePath == null)
		{
			return null;
		}
		return Path.Join(codePaths.ConvertedDirectoryPath, "Output", "SnowConvert", FormatPathFragmentIfNeeded(relativePath));
	}

	public static string FormatPathFragmentIfNeeded(string pathFragment)
	{
		if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			return pathFragment;
		}
		return FormatWindowsPathFragment(pathFragment);
	}
}
