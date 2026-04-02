using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.AiVerification.Models.Status.Raw;

[Serializable]
[ExcludeFromCodeCoverage]
public class RawStatementExecutionResults
{
	[JsonProperty(PropertyName = "statement", Required = Required.Always)]
	public string Statement { get; set; } = string.Empty;

	[JsonProperty(PropertyName = "output", Required = Required.AllowNull)]
	public string? Output { get; set; }

	[JsonProperty(PropertyName = "error_msg", Required = Required.AllowNull)]
	public string? ErrorMessage { get; set; }
}
