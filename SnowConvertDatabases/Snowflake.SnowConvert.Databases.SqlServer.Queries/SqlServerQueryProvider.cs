using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Queries;
using Snowflake.SnowConvert.Databases.Core.Queries;

namespace Snowflake.SnowConvert.Databases.SqlServer.Queries;

public class SqlServerQueryProvider : IQueryProvider
{
	public IMetadataQueries MetadataQueries { get; } = new SqlServerMetadataQueries();

	public IDeploymentQueries DeploymentQueries { get; } = new NotSupportedDeploymentQueries();

	public IObjectDefinitionQueries ObjectDefinitionQueries { get; } = new SqlServerObjectDefinitionQueries();

	public string TestConnectionQuery => "SELECT 1";

	public DbType SupportedDatabaseType => DbType.SqlServer;
}
