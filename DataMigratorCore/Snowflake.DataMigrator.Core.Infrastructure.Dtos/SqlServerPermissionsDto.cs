namespace Snowflake.DataMigrator.Core.Infrastructure.Dtos;

public class SqlServerPermissionsDto
{
	public required string Name { get; init; }

	public bool HasPermission { get; init; }
}
