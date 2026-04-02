namespace Snowflake.SnowConvert.Databases.Abstractions.Operations;

public interface ITargetDatabaseOperations : IDatabaseOperations, IOperationsContext
{
	IDeploymentOperations Deployment { get; }

	ICloudDataMigrationOperations CloudDataMigration { get; }
}
