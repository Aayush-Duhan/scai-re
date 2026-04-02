namespace Snowflake.DataMigrator.Core.Infrastructure.Dtos;

public class SnowflakeSettingsDto
{
	public required string ConnectionString { get; init; }

	public SnowflakeStageDto? Stage { get; init; }
}
