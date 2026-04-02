using System;

namespace Snowflake.DataMigrator.Core.Infrastructure.Configuration;

public class TimeoutConfiguration
{
	public int DefaultSqlServerTimeoutSeconds { get; init; } = 60;

	public int DefaultRedshiftTimeoutSeconds { get; init; } = 60;

	public int DefaultSnowflakeTimeoutSeconds { get; init; } = 1800;

	public int SqlServerExtractionBaseTimeoutSeconds { get; init; } = 60;

	public int SqlServerStreamingTimeoutSeconds { get; init; } = 600;

	public int RedshiftUnloadTimeoutSeconds { get; init; } = 1800;

	public int TableAnalysisTimeoutSeconds { get; init; } = 600;

	public int TableValidationTimeoutSeconds { get; init; } = 600;

	public int CalculateSqlServerRetryTimeout(int attempt)
	{
		return SqlServerExtractionBaseTimeoutSeconds * (int)Math.Pow(3.0, attempt - 1);
	}
}
