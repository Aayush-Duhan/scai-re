using Snowflake.DataMigrator.Core.Infrastructure.Dtos;
using Snowflake.DataMigrator.Core.Infrastructure.IO;

namespace Snowflake.DataMigrator.Core.Infrastructure.Progress;

public class PreMigrationTasksProgressReporter : JsonStandardOutputProgressReporter<PreMigrationTaskProgressDto>
{
	protected override string MessageCode => "PreMigrationTaskProgress";

	public PreMigrationTasksProgressReporter(IStandardInputOutputService standardInputOutputService)
		: base(standardInputOutputService)
	{
	}
}
