using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.AiVerification.Models.SnowApiResponse;

[Serializable]
[ExcludeFromCodeCoverage]
public class BaseSnowApiResponse
{
	[JsonProperty("code")]
	public string? Code { get; set; }

	[JsonProperty("message")]
	public string? Message { get; set; }

	[JsonProperty("request_id")]
	public string? RequestId { get; set; }

	[JsonProperty("error_code")]
	public string? ErrorCode { get; set; }

	public bool Success
	{
		get
		{
			if (Code == null && Message == null && RequestId == null)
			{
				return ErrorCode == null;
			}
			return false;
		}
	}
}
