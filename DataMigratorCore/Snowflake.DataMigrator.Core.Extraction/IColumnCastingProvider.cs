using System.Collections.Generic;
using Snowflake.DataMigrator.Core.Infrastructure;

namespace Snowflake.DataMigrator.Core.Extraction;

public interface IColumnCastingProvider
{
	List<string> GetCastExpressions(IReadOnlyCollection<ColumnMetadata> columns);
}
