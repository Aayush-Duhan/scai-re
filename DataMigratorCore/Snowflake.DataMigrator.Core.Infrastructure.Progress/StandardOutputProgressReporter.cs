using Snowflake.DataMigrator.Core.Infrastructure.IO;

namespace Snowflake.DataMigrator.Core.Infrastructure.Progress;

public abstract class StandardOutputProgressReporter<TProgressMetadata> : ProgressReporter<TProgressMetadata>
{
	private readonly IStandardInputOutputService _standardInputOutputService;

	protected StandardOutputProgressReporter(IStandardInputOutputService standardInputOutputService)
	{
		_standardInputOutputService = standardInputOutputService;
	}

	protected override void HandleProgressReport(TProgressMetadata progressMetadata)
	{
		string value = SerializeProgressMetadata(progressMetadata);
		_standardInputOutputService.WriteLine(value);
	}

	protected abstract string SerializeProgressMetadata(TProgressMetadata progressMetadata);
}
