using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;
using YamlDotNet.Serialization;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.ApiModels;

[Serializable]
[YamlSerializable]
[ExcludeFromCodeCoverage]
public class SourceTestDatabase
{
	[JsonProperty(PropertyName = "connection_params")]
	[YamlMember(Alias = "connection_params")]
	public ConnectionParams? ConnectionParams { get; set; }

	[JsonProperty(PropertyName = "connection_metadata")]
	[YamlMember(Alias = "connection_metadata")]
	public ConnectionMetadata? ConnectionMetadata { get; set; }
}
