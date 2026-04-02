using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.AiVerification.Models.Job;

[Serializable]
[ExcludeFromCodeCoverage]
public class JobLoadingInfo : JobInfo
{
	[JsonProperty(Required = Required.Always, PropertyName = "jobId")]
	public required string JobId { get; set; }
}
