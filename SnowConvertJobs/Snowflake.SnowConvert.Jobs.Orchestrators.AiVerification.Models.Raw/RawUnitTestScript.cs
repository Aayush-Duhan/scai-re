using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models.Raw;

[Serializable]
[ExcludeFromCodeCoverage]
public class RawUnitTestScript
{
	[JsonProperty(PropertyName = "dialect", Required = Required.Always)]
	public required string Dialect { get; set; }

	[JsonProperty(PropertyName = "dependencies")]
	public List<string>? Dependencies { get; set; }

	[JsonProperty(PropertyName = "object")]
	public string? Object { get; set; }

	[JsonProperty(PropertyName = "inserts")]
	public List<string>? Inserts { get; set; }

	[JsonProperty(PropertyName = "calls")]
	public List<string>? Calls { get; set; }
}
