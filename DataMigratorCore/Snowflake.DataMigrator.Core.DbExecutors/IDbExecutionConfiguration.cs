namespace Snowflake.DataMigrator.Core.DbExecutors;

public interface IDbExecutionConfiguration
{
	int DefaultCommandTimeoutSeconds { get; }

	bool EnableMultiStatementCount { get; }
}
