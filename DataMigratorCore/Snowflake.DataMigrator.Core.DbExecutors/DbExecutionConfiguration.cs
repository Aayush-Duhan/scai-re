namespace Snowflake.DataMigrator.Core.DbExecutors;

public class DbExecutionConfiguration : IDbExecutionConfiguration
{
	public const int DefaultTimeoutSeconds = 60;

	public int DefaultCommandTimeoutSeconds { get; }

	public bool EnableMultiStatementCount { get; }

	public DbExecutionConfiguration(int defaultCommandTimeoutSeconds = 60, bool enableMultiStatementCount = false)
	{
		DefaultCommandTimeoutSeconds = defaultCommandTimeoutSeconds;
		EnableMultiStatementCount = enableMultiStatementCount;
	}
}
