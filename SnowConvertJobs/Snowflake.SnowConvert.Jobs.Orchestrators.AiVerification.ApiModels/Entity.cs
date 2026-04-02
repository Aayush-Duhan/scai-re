using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;
using YamlDotNet.Serialization;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.ApiModels;

[Serializable]
[YamlSerializable]
[ExcludeFromCodeCoverage]
public class Entity
{
	[JsonProperty(PropertyName = "name")]
	[YamlMember(Alias = "name")]
	public string? Name { get; set; }

	[JsonProperty(PropertyName = "database")]
	[YamlMember(Alias = "database")]
	public string? Database { get; set; }

	[JsonProperty(PropertyName = "schema")]
	[YamlMember(Alias = "schema")]
	public string? Schema { get; set; }
}
