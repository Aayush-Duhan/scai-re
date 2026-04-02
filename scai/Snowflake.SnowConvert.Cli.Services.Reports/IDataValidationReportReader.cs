namespace Snowflake.SnowConvert.Cli.Services.Reports;

public interface IDataValidationReportReader
{
	DataValidationReportData? ReadReportRows(string outputPath);
}
