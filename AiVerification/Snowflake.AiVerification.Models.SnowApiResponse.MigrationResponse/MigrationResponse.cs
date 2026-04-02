using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.AiVerification.Models.SnowApiResponse.MigrationResponse;

[Serializable]
[ExcludeFromCodeCoverage]
public class MigrationResponse : BaseSnowApiResponse
{
	[JsonProperty(PropertyName = "status", Required = Required.Always)]
	public required string Status { get; set; }
}
