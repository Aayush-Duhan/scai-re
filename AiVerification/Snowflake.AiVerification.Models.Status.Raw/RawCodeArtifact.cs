using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.AiVerification.Models.Status.Raw;

[Serializable]
[ExcludeFromCodeCoverage]
public class RawCodeArtifact
{
	[JsonProperty("file_path")]
	public string? FilePath { get; set; }

	[JsonProperty("dependencies")]
	[JsonConverter(typeof(SingleOrArrayConverter<string>))]
	public List<string>? Dependencies { get; set; }

	[JsonProperty("object")]
	public string? ObjectDefinition { get; set; }
}
