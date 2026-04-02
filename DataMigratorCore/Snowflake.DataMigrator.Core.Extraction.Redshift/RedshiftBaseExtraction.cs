using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Snowflake.DataMigrator.Core.Infrastructure;
using Snowflake.DataMigrator.Core.Infrastructure.Configuration;

namespace Snowflake.DataMigrator.Core.Extraction.Redshift;

public abstract class RedshiftBaseExtraction : IExtractionStrategy
{
	protected readonly TimeoutConfiguration _timeoutConfiguration;

	public abstract string Name { get; }

	protected RedshiftBaseExtraction(TimeoutConfiguration timeoutConfiguration)
	{
		_timeoutConfiguration = timeoutConfiguration;
	}

	public virtual bool Qualifies(TableMetadata tableMetadata)
	{
		return tableMetadata.Columns.Any();
	}

	public abstract Task<ExtractionResult> ExtractAsync(TableMetadata tableMetadata, CancellationToken cancellationToken = default(CancellationToken));
}
