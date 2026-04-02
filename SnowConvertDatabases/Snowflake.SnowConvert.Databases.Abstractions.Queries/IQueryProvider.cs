namespace Snowflake.SnowConvert.Databases.Abstractions.Queries;

public interface IQueryProvider
{
	IMetadataQueries MetadataQueries { get; }

	IDeploymentQueries DeploymentQueries { get; }

	IObjectDefinitionQueries ObjectDefinitionQueries { get; }

	string TestConnectionQuery { get; }

	DbType SupportedDatabaseType { get; }
}
