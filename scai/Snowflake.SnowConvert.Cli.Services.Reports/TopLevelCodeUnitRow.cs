using CsvHelper.Configuration.Attributes;

namespace Snowflake.SnowConvert.Cli.Services.Reports;

public class TopLevelCodeUnitRow
{
	public string FileType { get; set; } = string.Empty;

	public string Category { get; set; } = string.Empty;

	public string CodeUnit { get; set; } = string.Empty;

	public string CodeUnitId { get; set; } = string.Empty;

	[Name("CodeUnitName")]
	public string CodeUnitName { get; set; } = string.Empty;

	public string FileName { get; set; } = string.Empty;

	[Default(0)]
	public int LineNumber { get; set; }

	[Default(0)]
	public int LinesOfCode { get; set; }

	public string ConversionStatus { get; set; } = string.Empty;

	[Name("Deployment Order")]
	public string DeploymentOrder { get; set; } = string.Empty;

	[Name("SourceDatabase")]
	public string SourceDatabase { get; set; } = string.Empty;

	[Name("SourceSchema")]
	public string SourceSchema { get; set; } = string.Empty;

	[Name("SnowflakeDatabase")]
	public string SnowflakeDatabase { get; set; } = string.Empty;

	[Name("SnowflakeSchema")]
	public string SnowflakeSchema { get; set; } = string.Empty;

	[Name("SnowflakeName")]
	public string SnowflakeName { get; set; } = string.Empty;
}
