using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Queries;
using Snowflake.SnowConvert.Databases.Core.Queries;

namespace Snowflake.SnowConvert.Databases.Snowflake.Queries;

public class SnowflakeQueryProvider : IQueryProvider
{
	public IMetadataQueries MetadataQueries { get; } = new SnowflakeMetadataQueries();

	public IDeploymentQueries DeploymentQueries { get; } = new SnowflakeDeploymentQueries();

	public IObjectDefinitionQueries ObjectDefinitionQueries { get; } = new NotSupportedObjectDefinitionQueries();

	public string TestConnectionQuery => "SELECT 1;";

	public DbType SupportedDatabaseType => DbType.Snowflake;
}
