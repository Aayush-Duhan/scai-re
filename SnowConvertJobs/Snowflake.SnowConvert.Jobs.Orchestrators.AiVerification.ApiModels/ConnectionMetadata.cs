using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;
using YamlDotNet.Serialization;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.ApiModels;

[Serializable]
[YamlSerializable]
[ExcludeFromCodeCoverage]
public class ConnectionMetadata
{
	[JsonProperty(PropertyName = "type")]
	[YamlMember(Alias = "type")]
	public string? Type { get; set; }

	[JsonProperty(PropertyName = "eai")]
	[YamlMember(Alias = "eai")]
	public string? Eai { get; set; }

	[JsonProperty(PropertyName = "spcs_service")]
	[YamlMember(Alias = "spcs_service")]
	public Entity? SpcsService { get; set; }
}
