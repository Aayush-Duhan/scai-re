using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models.Raw;

[Serializable]
[ExcludeFromCodeCoverage]
public class RawCodeUnitStatus
{
	[JsonProperty(PropertyName = "code_unit", Required = Required.Always)]
	public required RawCodeUnitStatusSummary CodeUnit { get; set; }

	[JsonProperty(PropertyName = "regression_tests", Required = Required.Always)]
	public required List<RawRegressionTest> RegressionTests { get; set; }
}
