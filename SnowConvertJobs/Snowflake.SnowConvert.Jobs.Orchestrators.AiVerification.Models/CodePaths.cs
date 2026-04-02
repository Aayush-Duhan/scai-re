namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;

public struct CodePaths
{
	public string SourceDirectoryPath { get; set; }

	public string ConvertedDirectoryPath { get; set; }

	public string AiVerificationOutputPath { get; set; }
}
