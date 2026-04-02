using System.Collections.Generic;

namespace Snowflake.SnowConvert.Cli.Services.Reports;

public class TopLevelCodeUnitsReport
{
	public required string ReportFileName { get; init; }

	public required IReadOnlyList<TopLevelCodeUnitRow> CodeUnits { get; init; }
}
