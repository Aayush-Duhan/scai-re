using System;
using System.Threading.Tasks;
using Snowflake.SnowConvert.Jobs.Infrastructure;

namespace Snowflake.SnowConvert.Jobs.Services.Git;

public class NoOpGitScope : IGitScope, IAsyncDisposable
{
	public bool IsCompleted { get; private set; }

	public bool HasPendingChanges => false;

	public bool HasMergeInProgress => false;

	public string? OriginalBranch => null;

	public string? BaselineBranch => null;

	public Task CompleteAsync(string? commitMessage = null)
	{
		IsCompleted = true;
		return Task.CompletedTask;
	}

	public ValueTask DisposeAsync()
	{
		return ValueTask.CompletedTask;
	}
}
