using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Cli.Services.Reports;

public interface IAssessmentReportReader
{
	Result<EwiSummary> GetEwiSummary(string outputPath);
}
