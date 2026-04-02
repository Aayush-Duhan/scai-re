using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.AiVerification.Models.SnowApiResponse;

[Serializable]
[ExcludeFromCodeCoverage]
public class StatusResponse
{
	[JsonProperty(PropertyName = "status", Required = Required.Always)]
	public required string Status { get; set; }
}
