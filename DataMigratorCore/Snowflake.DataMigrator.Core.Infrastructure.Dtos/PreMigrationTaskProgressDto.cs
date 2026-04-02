using Snowflake.DataMigrator.Core.PreMigration;

namespace Snowflake.DataMigrator.Core.Infrastructure.Dtos;

public class PreMigrationTaskProgressDto
{
	public string Name { get; }

	public string Status { get; }

	public string ErrorMessage { get; }

	public PreMigrationTaskProgressDto(string name, PreMigrationHandlerStatus status, string? errorMessage = "")
	{
		Name = name;
		Status = status.ToString();
		ErrorMessage = errorMessage ?? string.Empty;
	}
}
