using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace Snowflake.AiVerification.Constants;

[ExcludeFromCodeCoverage]
public static class FileSystemConstants
{
	public const string AiVerificationDirectoryName = "ai-verification";

	public const string SourceCodeDirectoryName = "source";

	public const string SourceCodeZipFileName = "source.zip";

	public const string ConvertedCodeDirectoryName = "converted";

	public const string ConvertedCodeZipFileName = "converted.zip";

	public const string FixedCodeDirectoryName = "fixed";

	public const string ProgressFileName = "progress.json";

	public const string CodeUnitJsonsDirectoryName = "code_unit_jsons";

	public const string CodeUnitReportsDirectoryName = "code_unit_reports";

	public const string SpecificationFileName = "ai-migrator-spec.yaml";

	public const string ProjectFileName = "project.yaml";

	public const string StorageFileName = "storage.sqlite3";

	public const string SnowConvertReportsDirectoryName = "Reports";

	public const string SnowConvertCodeProcessorName = "SnowConvert";

	public const string SnowConvertAiVerificationDirectoryName = "AiVerification";

	public static string ComputeSpecificationFilePathInStage(string jobId)
	{
		return Path.Combine("ai-verification", jobId, "ai-migrator-spec.yaml");
	}
}
