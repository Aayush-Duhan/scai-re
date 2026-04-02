using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.ApiModels.LoginResponse;

[Serializable]
[ExcludeFromCodeCoverage]
public class LoginResponse
{
	[JsonProperty(PropertyName = "data", Required = Required.Always)]
	public required LoginData Data { get; set; }

	[JsonProperty(PropertyName = "code")]
	public string? Code { get; set; }

	[JsonProperty(PropertyName = "message")]
	public string? Message { get; set; }

	[JsonProperty(PropertyName = "success", Required = Required.Always)]
	public bool Success { get; set; }
}
