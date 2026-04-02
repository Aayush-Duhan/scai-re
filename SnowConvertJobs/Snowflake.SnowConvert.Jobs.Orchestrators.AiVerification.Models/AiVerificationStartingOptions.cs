using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;

[Serializable]
[ExcludeFromCodeCoverage]
public class AiVerificationStartingOptions : AiVerificationJobInfo
{
	[JsonProperty(PropertyName = "sourceDialect", Required = Required.Always)]
	public required string SourceDialect { get; set; }

	[JsonProperty(PropertyName = "excludedObjects", Required = Required.Always)]
	public required List<string> ExcludedObjects { get; set; }

	[JsonProperty(PropertyName = "specificationFilePath", NullValueHandling = NullValueHandling.Ignore)]
	public string? SpecFilePath { get; set; }

	[JsonProperty(PropertyName = "watch", NullValueHandling = NullValueHandling.Ignore)]
	public bool Watch { get; set; } = true;

	[JsonProperty(PropertyName = "projectRootPath", NullValueHandling = NullValueHandling.Ignore)]
	public string? ProjectRootPath { get; set; }

	[JsonProperty(PropertyName = "mode", NullValueHandling = NullValueHandling.Ignore)]
	public AiVerificationAgentJobMode? Mode { get; set; }

	[JsonIgnore]
	public AiVerificationAgentJobMode EffectiveMode => Mode.GetValueOrDefault();

	[JsonProperty(PropertyName = "jobType", NullValueHandling = NullValueHandling.Ignore)]
	public string JobType { get; set; } = "DDL_VERIFICATION";

	[JsonProperty(PropertyName = "etlTargetDialect", NullValueHandling = NullValueHandling.Ignore)]
	public string? EtlTargetDialect { get; set; }

	[JsonProperty(PropertyName = "etlSourceDialect", NullValueHandling = NullValueHandling.Ignore)]
	public string? EtlSourceDialect { get; set; }

	[JsonProperty(PropertyName = "maxRetriesNode", NullValueHandling = NullValueHandling.Ignore)]
	public int? MaxRetriesNode { get; set; }

	[JsonProperty(PropertyName = "maxRetriesProject", NullValueHandling = NullValueHandling.Ignore)]
	public int? MaxRetriesProject { get; set; }
}
