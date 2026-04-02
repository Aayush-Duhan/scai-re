using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeExtraction.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.CodeExtraction;

public interface ICodeExtractionOrchestrator : IJobOrchestrator<CodeExtractionOptions, CodeExtractionResult, CodeExtractionStateData>
{
}
