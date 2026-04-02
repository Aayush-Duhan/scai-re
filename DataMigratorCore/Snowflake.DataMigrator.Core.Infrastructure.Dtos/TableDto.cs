using System;
using System.Text.Json.Serialization;

namespace Snowflake.DataMigrator.Core.Infrastructure.Dtos;

public class TableDto
{
	public string Database { get; }

	public string Schema { get; }

	public string Name { get; }

	public string TargetDatabase { get; }

	public string TargetSchema { get; }

	public string TargetName { get; }

	[JsonConstructor]
	public TableDto(string database, string schema, string name, string? targetDatabase = null, string? targetSchema = null, string? targetName = null)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(database, "database");
		ArgumentException.ThrowIfNullOrWhiteSpace(schema, "schema");
		ArgumentException.ThrowIfNullOrWhiteSpace(name, "name");
		Database = database.Trim();
		Schema = schema.Trim();
		Name = name.Trim();
		TargetDatabase = (string.IsNullOrWhiteSpace(targetDatabase) ? Database : targetDatabase.Trim());
		TargetSchema = (string.IsNullOrWhiteSpace(targetSchema) ? Schema : targetSchema.Trim());
		TargetName = (string.IsNullOrWhiteSpace(targetName) ? Name : targetName.Trim());
	}
}
