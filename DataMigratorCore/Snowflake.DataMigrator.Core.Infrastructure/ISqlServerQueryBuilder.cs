using System.Collections.Generic;
using System.Threading.Tasks;

namespace Snowflake.DataMigrator.Core.Infrastructure;

public interface ISqlServerQueryBuilder : IQueryBuilder
{
	Task<string> BuildQueryAsync(string queryTemplate);

	Task<Dictionary<string, object>> BuildParameters(string tableEntries);
}
