using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Snowflake.SnowConvert.Databases.Abstractions.Models;

public class ObjectMetadataDto
{
	[JsonProperty(PropertyName = "name", Required = Required.Always)]
	public string Name { get; set; } = string.Empty;

	[JsonProperty(PropertyName = "parameters", Required = Required.Always)]
	public string[] Parameters { get; set; } = Array.Empty<string>();

	[JsonProperty(PropertyName = "type", Required = Required.Always)]
	[JsonConverter(typeof(StringEnumConverter))]
	public required TopLevelObjectType Type { get; set; }

	[JsonProperty(PropertyName = "parentDatabase")]
	public string? ParentDatabase { get; set; }

	[JsonProperty(PropertyName = "parentSchema")]
	public string? ParentSchema { get; set; }

	public string PrettyPrintName()
	{
		return string.Concat((string.IsNullOrWhiteSpace(ParentDatabase) ? string.Empty : ("[" + ParentDatabase + "].")) + (string.IsNullOrWhiteSpace(ParentSchema) ? string.Empty : ("[" + ParentSchema + "].")), Name);
	}
}
