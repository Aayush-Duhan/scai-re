namespace Snowflake.DataMigrator.Core.Infrastructure.Progress;

public interface IProgressReporter<in T>
{
	void ReportProgress(T progressMetadata);
}
