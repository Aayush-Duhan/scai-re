using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Interfaces;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.MetadataExtraction.Models;

public class MetadataExtractionStateData : ICloneable<MetadataExtractionStateData>
{
	[JsonProperty(PropertyName = "extractedDatabases")]
	public required int ExtractedDatabases { get; set; }

	[JsonProperty(PropertyName = "extractedSchemas")]
	public required int ExtractedSchemas { get; set; }

	[JsonProperty(PropertyName = "extractedTables")]
	public required int ExtractedTables { get; set; }

	[JsonProperty(PropertyName = "extractedViews")]
	public required int ExtractedViews { get; set; }

	[JsonProperty(PropertyName = "extractedMaterializedViews")]
	public required int ExtractedMaterializedViews { get; set; }

	[JsonProperty(PropertyName = "extractedProcedures")]
	public required int ExtractedProcedures { get; set; }

	[JsonProperty(PropertyName = "extractedFunctions")]
	public required int ExtractedFunctions { get; set; }

	[ExcludeFromCodeCoverage]
	public MetadataExtractionStateData Clone()
	{
		return new MetadataExtractionStateData
		{
			ExtractedDatabases = ExtractedDatabases,
			ExtractedSchemas = ExtractedSchemas,
			ExtractedTables = ExtractedTables,
			ExtractedViews = ExtractedViews,
			ExtractedMaterializedViews = ExtractedMaterializedViews,
			ExtractedProcedures = ExtractedProcedures,
			ExtractedFunctions = ExtractedFunctions
		};
	}
}
