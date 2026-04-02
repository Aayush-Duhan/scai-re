using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.AiVerification.Models;

[Serializable]
[ExcludeFromCodeCoverage]
public class CapabilitiesInfo
{
	[JsonProperty(Required = Required.Always, PropertyName = "credentialsId")]
	public required string CredentialsId { get; set; }
}
