namespace Snowflake.DataMigrator.Core.Infrastructure.Dtos;

public class StageDetailsDto
{
	public required string FileFormat { get; init; }

	public required string Type { get; init; }
}
