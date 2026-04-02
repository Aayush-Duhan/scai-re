namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration.Models;

public enum DataMigrationPhase
{
	Initializing,
	Discovery,
	SchemaCreation,
	DataTransfer,
	Validation,
	Finalization,
	Completed,
	Failed
}
