using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models.Raw;

[Serializable]
[ExcludeFromCodeCoverage]
public class RawRegressionTest
{
	[JsonProperty(PropertyName = "source_unit_test", Required = Required.AllowNull)]
	public RawUnitTest? SourceUnitTest { get; set; }

	[JsonProperty(PropertyName = "target_unit_test", Required = Required.AllowNull)]
	public RawUnitTest? TargetUnitTest { get; set; }

	[JsonProperty(PropertyName = "repaired_unit_test", Required = Required.AllowNull)]
	public RawUnitTest? RepairedUnitTest { get; set; }

	[JsonProperty(PropertyName = "target_test_comparison", Required = Required.AllowNull)]
	public RawTestComparison? TargetTestComparison { get; set; }

	[JsonProperty(PropertyName = "repaired_test_comparison", Required = Required.AllowNull)]
	public RawTestComparison? RepairedTestComparison { get; set; }

	[JsonProperty(PropertyName = "process_outcome", Required = Required.Always)]
	public required string ProcessOutcome { get; set; }

	[JsonProperty(PropertyName = "comment", Required = Required.AllowNull)]
	public string? Comment { get; set; }
}
