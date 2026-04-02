using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.CodeExtraction.Models;

public class MetadataExtractionOptions : BaseExtractionOptions
{
	[JsonProperty(PropertyName = "databaseFilterCriteria")]
	public string? DatabaseFilterCriteria { get; set; }

	public static MetadataExtractionOptions FromCodeExtraction(CodeExtractionOptions codeOptions)
	{
		return new MetadataExtractionOptions
		{
			CredentialsId = codeOptions.CredentialsId,
			DatabaseType = codeOptions.DatabaseType,
			SchemaFilters = codeOptions.SchemaFilters,
			ObjectTypes = codeOptions.ObjectTypes
		};
	}
}
