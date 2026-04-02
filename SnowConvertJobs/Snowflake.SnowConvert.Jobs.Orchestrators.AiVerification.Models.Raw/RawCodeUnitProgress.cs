using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models.Raw;

[Serializable]
[ExcludeFromCodeCoverage]
public class RawCodeUnitProgress
{
	[JsonProperty(PropertyName = "status", Required = Required.Always)]
	public required string Status { get; set; }

	[JsonProperty(PropertyName = "json_file_path")]
	public string? JsonFilePath { get; set; }

	[JsonProperty(PropertyName = "explicitly_selected")]
	public bool ExplicitlySelected { get; set; }

	[JsonProperty(PropertyName = "exception")]
	public string? Exception { get; set; }
}
