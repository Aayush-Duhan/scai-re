using Snowflake.DataMigrator.Core.Infrastructure.Dtos;
using Snowflake.DataMigrator.Core.Infrastructure.IO;

namespace Snowflake.DataMigrator.Core.Infrastructure.Progress;

public class TableDataMigrationProgressReporter : JsonStandardOutputProgressReporter<TableDataMigrationProgressDto>
{
	protected override string MessageCode => "TableDataMigrationProgress";

	public TableDataMigrationProgressReporter(IStandardInputOutputService standardInputOutputService)
		: base(standardInputOutputService)
	{
	}
}
