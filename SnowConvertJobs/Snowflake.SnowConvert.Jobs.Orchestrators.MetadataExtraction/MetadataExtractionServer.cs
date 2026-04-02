using System.Diagnostics.CodeAnalysis;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeExtraction.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.MetadataExtraction.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.MetadataExtraction;

[ExcludeFromCodeCoverage]
public class MetadataExtractionServer : JobServerBase<MetadataExtractionOptions, MetadataExtractionResult, MetadataExtractionStateData>
{
	public override string Prefix => "metadataExtraction";

	public MetadataExtractionServer(IMetadataExtractionOrchestrator metadataExtractionOrchestrator)
		: base((IJobOrchestrator<MetadataExtractionOptions, MetadataExtractionResult, MetadataExtractionStateData>)metadataExtractionOrchestrator)
	{
	}
}
