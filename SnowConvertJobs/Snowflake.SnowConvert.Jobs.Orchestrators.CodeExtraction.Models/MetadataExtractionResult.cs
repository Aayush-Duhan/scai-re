using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;
using Snowflake.SnowConvert.Databases.Abstractions.Models;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.CodeExtraction.Models;

[ExcludeFromCodeCoverage]
public class MetadataExtractionResult : JobExecutionResultBase
{
	[JsonProperty(PropertyName = "results", Required = Required.Always)]
	public List<ObjectMetadataDto> Results { get; set; } = new List<ObjectMetadataDto>();

	[JsonProperty(PropertyName = "objectTypeExtractionResults")]
	public List<ObjectTypeExtractionResult> ObjectTypeExtractionResults { get; set; } = new List<ObjectTypeExtractionResult>();
}
