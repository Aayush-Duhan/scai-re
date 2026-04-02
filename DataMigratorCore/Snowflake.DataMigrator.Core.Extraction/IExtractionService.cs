using System.Collections.Generic;
using System.Threading;
using Snowflake.DataMigrator.Core.Infrastructure.Dtos;

namespace Snowflake.DataMigrator.Core.Extraction;

public interface IExtractionService
{
	IAsyncEnumerable<ExtractionResult> ExtractTablesAsync(IReadOnlyCollection<TableDto> tables, CancellationToken cancellationToken = default(CancellationToken));
}
