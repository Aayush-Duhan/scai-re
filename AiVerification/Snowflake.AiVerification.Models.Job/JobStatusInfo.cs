using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace Snowflake.AiVerification.Models.Job;

[Serializable]
[ExcludeFromCodeCoverage]
public class JobStatusInfo
{
	[JsonPropertyName("jobId")]
	public required string JobId { get; set; }

	[JsonPropertyName("projectGuid")]
	public required string ProjectGuid { get; set; }
}
