using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;
using YamlDotNet.Serialization;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.ApiModels;

[Serializable]
[YamlSerializable]
[ExcludeFromCodeCoverage]
public class ConnectionParams
{
	[JsonProperty(PropertyName = "hostname")]
	[YamlMember(Alias = "hostname")]
	public string? Hostname { get; set; }

	[JsonProperty(PropertyName = "port")]
	[YamlMember(Alias = "port")]
	public int? Port { get; set; }

	[JsonProperty(PropertyName = "username")]
	[YamlMember(Alias = "username")]
	public string? Username { get; set; }

	[JsonProperty(PropertyName = "password")]
	[YamlMember(Alias = "password")]
	public string? Password { get; set; }

	[JsonProperty(PropertyName = "additional_params")]
	[YamlMember(Alias = "additional_params")]
	public AdditionalConnectionParams? AdditionalParams { get; set; }
}
