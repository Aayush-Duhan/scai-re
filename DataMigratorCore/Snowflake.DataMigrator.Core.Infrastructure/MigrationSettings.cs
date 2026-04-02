using System.Collections.Generic;
using Snowflake.DataMigrator.Core.Infrastructure.Dtos;

namespace Snowflake.DataMigrator.Core.Infrastructure;

public class MigrationSettings
{
	public string Platform { get; init; }

	public string SourceConnectionString { get; init; }

	public SnowflakeSettingsDto SnowflakeSettings { get; init; }

	public IReadOnlyCollection<TableDto> Tables { get; init; }

	public bool Purge { get; init; } = true;

	public TelemetrySettingsDto? TelemetrySettings { get; init; }
}
