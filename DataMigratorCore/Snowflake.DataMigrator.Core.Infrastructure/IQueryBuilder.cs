using System.Collections.Generic;
using System.Threading.Tasks;

namespace Snowflake.DataMigrator.Core.Infrastructure;

public interface IQueryBuilder
{
	Task<(string Query, Dictionary<string, object> Parameters)> BuildCompleteQueryAsync(string queryTemplate, string tableEntries);
}
