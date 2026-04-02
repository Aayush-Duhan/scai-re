using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;
using YamlDotNet.Serialization;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.ApiModels;

[Serializable]
[YamlSerializable]
[ExcludeFromCodeCoverage]
public class AdditionalConnectionParams
{
	[JsonProperty(PropertyName = "encrypt")]
	[YamlMember(Alias = "encrypt")]
	public bool? Encrypt { get; set; }

	[JsonProperty(PropertyName = "trust_server_certificate")]
	[YamlMember(Alias = "trust_server_certificate")]
	public bool? TrustServerCertificate { get; set; }
}
