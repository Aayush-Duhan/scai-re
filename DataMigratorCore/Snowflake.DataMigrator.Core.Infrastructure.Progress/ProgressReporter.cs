namespace Snowflake.DataMigrator.Core.Infrastructure.Progress;

public abstract class ProgressReporter<TProgressMetadata> : IProgressReporter<TProgressMetadata>
{
	private readonly object reporterLock = new object();

	protected abstract string MessageCode { get; }

	public void ReportProgress(TProgressMetadata progressMetadata)
	{
		lock (reporterLock)
		{
			HandleProgressReport(progressMetadata);
		}
	}

	protected abstract void HandleProgressReport(TProgressMetadata progressMetadata);
}
