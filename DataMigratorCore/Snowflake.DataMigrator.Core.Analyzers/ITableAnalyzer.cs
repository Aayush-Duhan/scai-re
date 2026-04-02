using System.Collections.Generic;
using System.Threading.Tasks;
using Snowflake.DataMigrator.Core.Infrastructure;
using Snowflake.DataMigrator.Core.Infrastructure.Dtos;

namespace Snowflake.DataMigrator.Core.Analyzers;

public interface ITableAnalyzer
{
	IDictionary<(string schema, string name), TableMetadata> Cache { get; }

	Task AnalyzeTablesAsync(IReadOnlyCollection<TableDto> tables);

	TableMetadata? GetTable(string schema, string name);
}
