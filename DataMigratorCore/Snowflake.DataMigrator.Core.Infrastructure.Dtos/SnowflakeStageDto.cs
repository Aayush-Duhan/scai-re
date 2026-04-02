using System;
using System.Text.Json.Serialization;

namespace Snowflake.DataMigrator.Core.Infrastructure.Dtos;

public class SnowflakeStageDto
{
	public string Database { get; }

	public string Schema { get; }

	public string Name { get; }

	[JsonConstructor]
	public SnowflakeStageDto(string database, string schema, string name)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(database, "database");
		ArgumentException.ThrowIfNullOrWhiteSpace(schema, "database");
		ArgumentException.ThrowIfNullOrWhiteSpace(name, "database");
		Database = database.Trim();
		Schema = schema.Trim();
		Name = name.Trim();
	}
}
