using System.Threading.Tasks;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Services.Project.Models;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Cli.Services.Connection;

public interface IConnectionResolver
{
	Task<Result<string>> ResolveConnectionIdAsync(string? connectionName, DbType dbType);

	Task<Result<string>> ResolveSnowflakeConnectionAsync(string? connectionName);

	Task<Result<(string CredentialsId, DbType DbType)>> ResolveSourceConnectionAsync(string? connectionName, SourceDialect? sourceDialect);

	Task<Result> TestConnectionAsync(string connectionId, DbType dbType);

	Task<Result<string>> ResolveAndTestConnectionAsync(string? connectionName, DbType dbType);

	Task<Result<SnowflakeConnectionInfo>> ResolveAndTestSnowflakeConnectionAsync(string? connectionName);

	Task<Result<SnowflakeConnectionInfo>> ResolveAndTestSnowflakeConnectionAsync<TSettings>(TSettings settings, ProjectMetadata? projectMetadata);
}
