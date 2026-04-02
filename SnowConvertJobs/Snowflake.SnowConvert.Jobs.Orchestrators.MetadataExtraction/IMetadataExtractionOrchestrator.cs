using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeExtraction.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.MetadataExtraction.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.MetadataExtraction;

public interface IMetadataExtractionOrchestrator : IJobOrchestrator<MetadataExtractionOptions, MetadataExtractionResult, MetadataExtractionStateData>
{
}
