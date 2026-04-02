using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Snowflake.AiVerification.Models.Status.Raw;

[Serializable]
public class LegacyRawCodeUnitStatus
{
	[JsonProperty("code_unit")]
	public LegacyRawCodeUnitStatusSummary? CodeUnit { get; set; }

	[JsonProperty("regression_tests")]
	public List<LegacyRawRegressionTest>? RegressionTests { get; set; }
}
