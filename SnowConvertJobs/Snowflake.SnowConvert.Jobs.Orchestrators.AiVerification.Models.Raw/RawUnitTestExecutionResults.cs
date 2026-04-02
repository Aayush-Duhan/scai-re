using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models.Raw;

[Serializable]
[ExcludeFromCodeCoverage]
public class RawUnitTestExecutionResults
{
	[JsonProperty(PropertyName = "dependencies", Required = Required.AllowNull)]
	public List<RawStatementExecutionResults>? Dependencies { get; set; }

	[JsonProperty(PropertyName = "object", Required = Required.AllowNull)]
	public List<RawStatementExecutionResults>? Object { get; set; }

	[JsonProperty(PropertyName = "inserts", Required = Required.AllowNull)]
	public List<RawStatementExecutionResults>? Inserts { get; set; }

	[JsonProperty(PropertyName = "calls", Required = Required.AllowNull)]
	public List<RawStatementExecutionResults>? Calls { get; set; }
}
