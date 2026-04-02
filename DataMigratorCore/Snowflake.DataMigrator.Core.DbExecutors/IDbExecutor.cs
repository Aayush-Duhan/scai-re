using System.Collections.Generic;
using System.Threading.Tasks;

namespace Snowflake.DataMigrator.Core.DbExecutors;

public interface IDbExecutor
{
	Task<int> ExecuteNonQueryAsync(string sql, Dictionary<string, object>? parameters = null);

	Task<int> ExecuteNonQueryAsync(string sql, Dictionary<string, object>? parameters, int? timeoutSeconds);

	Task<T?> ExecuteScalarAsync<T>(string sql, Dictionary<string, object>? parameters = null);

	Task<T?> ExecuteScalarAsync<T>(string sql, Dictionary<string, object>? parameters, int? timeoutSeconds);

	Task<List<Dictionary<string, object?>>> ExecuteQueryAsync(string sql, Dictionary<string, object>? parameters = null);

	Task<List<Dictionary<string, object?>>> ExecuteQueryAsync(string sql, Dictionary<string, object>? parameters, int? timeoutSeconds);

	Task<List<Dictionary<string, object?>>> ExecuteQuery(string sql, Dictionary<string, object>? parameters = null);

	Task<List<Dictionary<string, object?>>> ExecuteQuery(string sql, Dictionary<string, object>? parameters, int? timeoutSeconds);
}
