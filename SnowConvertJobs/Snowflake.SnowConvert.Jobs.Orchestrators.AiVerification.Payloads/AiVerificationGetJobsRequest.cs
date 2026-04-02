using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Payloads;

[Serializable]
[ExcludeFromCodeCoverage]
public class AiVerificationGetJobsRequest
{
	[JsonProperty(PropertyName = "projectRootPath", Required = Required.Always)]
	public required string ProjectRootPath { get; set; }

	[JsonProperty(PropertyName = "migrationProjectId", Required = Required.Always)]
	public required string MigrationProjectId { get; set; }
}
