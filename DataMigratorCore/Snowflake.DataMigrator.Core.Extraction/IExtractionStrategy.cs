using System.Threading;
using System.Threading.Tasks;
using Snowflake.DataMigrator.Core.Infrastructure;

namespace Snowflake.DataMigrator.Core.Extraction;

public interface IExtractionStrategy
{
	string Name { get; }

	bool Qualifies(TableMetadata tableMetadata);

	Task<ExtractionResult> ExtractAsync(TableMetadata tableMetadata, CancellationToken cancellationToken = default(CancellationToken));
}
