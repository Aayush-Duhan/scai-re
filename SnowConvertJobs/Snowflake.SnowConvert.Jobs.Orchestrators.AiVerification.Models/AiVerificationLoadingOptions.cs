using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;

[Serializable]
[ExcludeFromCodeCoverage]
public class AiVerificationLoadingOptions : AiVerificationJobInfo
{
	[JsonProperty(PropertyName = "jobId", Required = Required.Always)]
	public required string JobId { get; set; }

	[JsonIgnore]
	public bool DownloadDetailedResults { get; set; } = true;
}
