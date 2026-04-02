using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.ApiModels;

[Serializable]
[ExcludeFromCodeCoverage]
public class StatusResponse
{
	[JsonProperty(PropertyName = "status", Required = Required.Always)]
	public required string Status { get; set; }
}
