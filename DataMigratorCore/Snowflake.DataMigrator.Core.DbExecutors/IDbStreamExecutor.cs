using System.Collections.Generic;
using System.Threading;

namespace Snowflake.DataMigrator.Core.DbExecutors;

public interface IDbStreamExecutor
{
	IAsyncEnumerable<Dictionary<string, object?>> ExecuteQueryStream(string query, Dictionary<string, object>? parameters = null, CancellationToken cancellationToken = default(CancellationToken));

	IAsyncEnumerable<Dictionary<string, object?>> ExecuteQueryStream(string query, Dictionary<string, object>? parameters, int? timeoutSeconds, CancellationToken cancellationToken = default(CancellationToken));
}
