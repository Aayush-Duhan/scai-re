using System;
using System.Collections.Generic;
using System.Linq;

namespace Snowflake.SnowConvert.Cli.Services.Reports;

public class DataValidationReportData
{
	public required string ReportFileName { get; init; }

	public required IReadOnlyList<DataValidationReportRow> Rows { get; init; }

	public int SuccessCount => Rows.Count((DataValidationReportRow r) => r.Status.Equals("SUCCESS", StringComparison.OrdinalIgnoreCase));

	public int WarningCount => Rows.Count((DataValidationReportRow r) => r.Status.Equals("WARNING", StringComparison.OrdinalIgnoreCase));

	public int FailureCount => Rows.Count((DataValidationReportRow r) => r.Status.Equals("FAILURE", StringComparison.OrdinalIgnoreCase));
}
