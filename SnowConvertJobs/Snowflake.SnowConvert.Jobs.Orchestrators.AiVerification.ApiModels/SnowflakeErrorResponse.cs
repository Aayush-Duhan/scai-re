using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.ApiModels;

[Serializable]
[ExcludeFromCodeCoverage]
public class SnowflakeErrorResponse
{
	[JsonProperty("code")]
	public string? Code { get; set; }

	[JsonProperty("message")]
	public string? Message { get; set; }

	[JsonProperty("request_id")]
	public string? RequestId { get; set; }

	[JsonProperty("error_code")]
	public string? ErrorCode { get; set; }
}
