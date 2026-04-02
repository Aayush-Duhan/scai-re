using System;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Databases.Snowflake.Models;

[Serializable]
public readonly struct SnowflakeIdentifier
{
	[JsonProperty(PropertyName = "database")]
	public string Database { get; }

	[JsonProperty(PropertyName = "schema")]
	public string Schema { get; }

	[JsonProperty(PropertyName = "name")]
	public string Name { get; }

	public string AsIdentifierForStage => $"@{Database}.{Schema}.{Name}";

	public string AsFullyQualifiedName => $"{Database}.{Schema}.{Name}";

	public SnowflakeIdentifier(string database, string schema, string name)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(database, "database");
		ArgumentException.ThrowIfNullOrWhiteSpace(schema, "schema");
		ArgumentException.ThrowIfNullOrWhiteSpace(name, "name");
		Database = database;
		Schema = schema;
		Name = name;
	}
}
