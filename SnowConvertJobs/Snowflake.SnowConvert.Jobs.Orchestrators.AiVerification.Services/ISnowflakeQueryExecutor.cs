using System.Collections.Generic;
using System.Threading.Tasks;
using Snowflake.DataMigrator.Core.Connectors.ConnectionStringBuilders;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Services;

public interface ISnowflakeQueryExecutor
{
	Task<List<Dictionary<string, object?>>> ExecuteQueryAsync(SnowflakeConnectionStringBuilder connectionStringBuilder, string query);
}
