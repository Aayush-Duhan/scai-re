using System.IO;

namespace Snowflake.SnowConvert.Jobs.Services.Project;

public static class ProjectPaths
{
	public const string SnowCtRoot = ".scai";

	public const string Settings = "settings";

	public const string Source = "source";

	public const string Converted = "converted";

	public const string Results = "results";

	public const string AiVerification = "ai-converted";

	public const string DataValidation = "data-validation";

	public const string Output = "Output";

	public const string Reports = "Reports";

	public const string SnowConvert = "SnowConvert";

	public static readonly string Config = Path.Combine(".scai", "config");

	public static readonly string State = Path.Combine(".scai", "state");

	public static readonly string Versions = Path.Combine(".scai", "versions");

	public static readonly string UseCases = Path.Combine(".scai", "use-cases");

	public static readonly string Filters = Path.Combine(".scai", "filters");

	public static readonly string ConversionContext = Path.Combine(".scai", "conversion-context");

	public static readonly string ProjectYaml = Path.Combine(".scai", "config", "project.yml");

	public static readonly string ProjectLocalYaml = Path.Combine(".scai", "config", "project.local.yml");

	public static readonly string ManifestCache = Path.Combine(".scai", "manifest-cache.yml");

	public const string GitIgnore = ".gitignore";

	public static readonly string ExtractionSettings = Path.Combine("settings", "extraction.yml");

	public static readonly string DeploymentSettings = Path.Combine("settings", "deployment.yml");

	public static readonly string AiVerificationSettings = Path.Combine("settings", "ai-verification.yml");

	public static readonly string Selectors = Path.Combine("settings", "selectors");

	public static readonly string AiVerificationJobsDirectory = Path.Combine(".scai", "jobs", "ai-verification");

	public static readonly string EtlVerificationJobsDirectory = Path.Combine(".scai", "jobs", "etl-verification");

	public static readonly string StateObjects = Path.Combine(".scai", "state", "objects");

	public static readonly string StateScripts = Path.Combine(".scai", "state", "scripts");

	public static readonly string StateSemantic = Path.Combine(".scai", "state", "semantic");

	public static readonly string[] InitialDirectories = new string[5] { Config, "settings", "source", "converted", "results" };

	public static CodePaths GetAiVerificationPaths(string projectRoot)
	{
		string sourceCodePath = Path.Combine(projectRoot, "source");
		string convertedCodePath = Path.Combine(projectRoot, "converted");
		string aiVerificationOutputPath = Path.Combine(projectRoot, "ai-converted");
		return new CodePaths(sourceCodePath, convertedCodePath, aiVerificationOutputPath);
	}

	public static string GetConvertedOutputPath(string projectRoot)
	{
		return Path.Combine(projectRoot, "converted", "Output", "SnowConvert");
	}

	public static string GetConvertedReportsPath(string projectRoot)
	{
		return Path.Combine(projectRoot, "converted", "Reports", "SnowConvert");
	}
}
