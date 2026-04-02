using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Queries;
using Snowflake.SnowConvert.Databases.Core.Queries;

namespace Snowflake.SnowConvert.Databases.Redshift.Queries;

public class RedshiftQueryProvider : IQueryProvider
{
	public IMetadataQueries MetadataQueries { get; } = new RedshiftMetadataQueries();

	public IDeploymentQueries DeploymentQueries { get; } = new NotSupportedDeploymentQueries();

	public IObjectDefinitionQueries ObjectDefinitionQueries { get; } = new RedshiftObjectDefinitionQueries();

	public string TestConnectionQuery => "SELECT 1;";

	public DbType SupportedDatabaseType => DbType.Redshift;
}
