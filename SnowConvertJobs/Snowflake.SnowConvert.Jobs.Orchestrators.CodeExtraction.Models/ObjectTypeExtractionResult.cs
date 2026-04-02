using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;
using Snowflake.SnowConvert.Databases.Abstractions.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.CodeExtraction.Models;

[ExcludeFromCodeCoverage]
public class ObjectTypeExtractionResult
{
	[JsonProperty(PropertyName = "objectType", Required = Required.Always)]
	public required TopLevelObjectType ObjectType { get; set; }

	[JsonProperty(PropertyName = "extracted", Required = Required.Always)]
	public required bool Extracted { get; set; }

	[JsonProperty(PropertyName = "extractedCount", Required = Required.Always)]
	public required int ExtractedCount { get; set; }

	[JsonProperty(PropertyName = "errorMessage", NullValueHandling = NullValueHandling.Ignore)]
	public string? ErrorMessage { get; set; }
}
