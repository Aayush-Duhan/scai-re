namespace Snowflake.SnowConvert.Databases.Abstractions.Operations;

public interface ISourceDatabaseOperations : IDatabaseOperations, IOperationsContext
{
	IMetadataOperations Metadata { get; }

	IDataMigrationOperations DataMigration { get; }

	IObjectDefinitionOperations ObjectDefinitions { get; }
}
