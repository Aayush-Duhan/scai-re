using CsvHelper.Configuration.Attributes;

namespace Snowflake.SnowConvert.Cli.Services.Reports;

public class DataValidationReportRow
{
	[Name("VALIDATION_TYPE")]
	public string ValidationType { get; set; } = string.Empty;

	[Name("TABLE")]
	public string Table { get; set; } = string.Empty;

	[Name("COLUMN_VALIDATED")]
	public string ColumnValidated { get; set; } = string.Empty;

	[Name("EVALUATION_CRITERIA")]
	public string EvaluationCriteria { get; set; } = string.Empty;

	[Name("SOURCE_VALUE")]
	public string SourceValue { get; set; } = string.Empty;

	[Name("SNOWFLAKE_VALUE")]
	public string SnowflakeValue { get; set; } = string.Empty;

	[Name("STATUS")]
	public string Status { get; set; } = string.Empty;

	[Name("COMMENTS")]
	public string Comments { get; set; } = string.Empty;
}
