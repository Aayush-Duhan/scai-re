using System;
using System.Threading.Tasks;

namespace Snowflake.SnowConvert.Jobs.Infrastructure;

public interface IGitScope : IAsyncDisposable
{
	bool IsCompleted { get; }

	bool HasPendingChanges { get; }

	bool HasMergeInProgress { get; }

	string? OriginalBranch { get; }

	string? BaselineBranch { get; }

	Task CompleteAsync(string? commitMessage = null);
}
