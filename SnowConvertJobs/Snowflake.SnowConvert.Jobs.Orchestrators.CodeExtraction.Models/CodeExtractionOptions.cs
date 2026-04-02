using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;
using Snowflake.SnowConvert.Databases.Abstractions.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.CodeExtraction.Models;

[ExcludeFromCodeCoverage]
public class CodeExtractionOptions : BaseExtractionOptions
{
	[JsonProperty(PropertyName = "objectNamePattern")]
	public string? ObjectNamePattern { get; set; }

	[JsonProperty(PropertyName = "objectDefinitionSelectors")]
	public ObjectSelector[] ObjectDefinitionSelectors { get; set; } = Array.Empty<ObjectSelector>();

	[JsonProperty(PropertyName = "search")]
	public string? Search { get; set; }

	[JsonProperty(PropertyName = "limit")]
	public int? Limit { get; set; }

	[JsonProperty(PropertyName = "offset")]
	public int? Offset { get; set; }

	[JsonProperty(PropertyName = "includeSystemObjects")]
	public bool? IncludeSystemObjects { get; set; }

	[JsonProperty(PropertyName = "outputPath")]
	public string? OutputPath { get; set; }

	[JsonProperty(PropertyName = "continueOnError")]
	public bool ContinueOnError { get; set; } = true;

	[JsonProperty(PropertyName = "includeUseDatabasePrefix")]
	public bool IncludeUseDatabasePrefix { get; set; } = true;

	[JsonProperty(PropertyName = "sourceId")]
	public string? SourceId { get; set; }
}
