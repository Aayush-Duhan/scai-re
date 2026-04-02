using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Jobs.Infrastructure;
using Snowflake.SnowConvert.Jobs.Services.Git.Models;

namespace Snowflake.SnowConvert.Jobs.Services.Git;

public class GitScope : IGitScope, IAsyncDisposable
{
	private readonly IGitOperations _gitOperations;

	private readonly string _workingDirectory;

	private readonly GitStrategy _strategy;

	private readonly ILogger _logger;

	private bool _disposed;

	public bool IsCompleted { get; private set; }

	public bool HasPendingChanges { get; private set; }

	public bool HasMergeInProgress { get; private set; }

	public string? OriginalBranch { get; }

	public string? BaselineBranch { get; }

	public GitScope(IGitOperations gitOperations, string workingDirectory, GitStrategy strategy, string originalBranch, string? baselineBranch, ILogger logger)
	{
		if (strategy.FlowType == GitFlowType.VendorBranchUpdate)
		{
			ArgumentNullException.ThrowIfNull(originalBranch, "originalBranch");
			ArgumentNullException.ThrowIfNull(baselineBranch, "baselineBranch");
		}
		_gitOperations = gitOperations;
		_workingDirectory = workingDirectory;
		_strategy = strategy;
		OriginalBranch = originalBranch;
		BaselineBranch = baselineBranch;
		_logger = logger;
	}

	public async Task CompleteAsync(string? commitMessage = null)
	{
		ObjectDisposedException.ThrowIf(_disposed, this);
		if (IsCompleted)
		{
			_logger.LogWarning("GitScope.CompleteAsync called multiple times");
			return;
		}
		string message = commitMessage ?? _strategy.CommitMessage ?? "SnowConvert automated commit";
		message = message + " - " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
		try
		{
			_ = 4;
			try
			{
				await _gitOperations.StageAllAsync(_workingDirectory);
				if (!(await _gitOperations.HasPendingChangesAsync(_workingDirectory)))
				{
					_logger.LogInformation("No changes to commit");
					IsCompleted = true;
					return;
				}
				await _gitOperations.CommitAsync(_workingDirectory, message);
				_logger.LogInformation("Committed changes with message: {Message}", message);
				if (_strategy.FlowType == GitFlowType.VendorBranchUpdate && OriginalBranch != null && BaselineBranch != null)
				{
					await _gitOperations.CheckoutAsync(_workingDirectory, OriginalBranch);
					_logger.LogDebug("Checked out original branch: {Branch}", OriginalBranch);
					await _gitOperations.MergeAsync(_workingDirectory, BaselineBranch);
					_logger.LogInformation("Merged {BaselineBranch} into {OriginalBranch}", BaselineBranch, OriginalBranch);
				}
				IsCompleted = true;
			}
			catch (MergeConflictException ex)
			{
				_logger.LogWarning("Merge conflicts with {Branch} - user must resolve manually", ex.BranchName);
			}
			catch (Exception exception)
			{
				_logger.LogError(exception, "Failed to complete git transaction");
				throw;
			}
		}
		finally
		{
			HasPendingChanges = await _gitOperations.HasPendingChangesAsync(_workingDirectory);
			HasMergeInProgress = await _gitOperations.HasMergeInProgressAsync(_workingDirectory);
		}
	}

	public async ValueTask DisposeAsync()
	{
		if (_disposed)
		{
			return;
		}
		_disposed = true;
		try
		{
			HasPendingChanges = await _gitOperations.HasPendingChangesAsync(_workingDirectory);
			HasMergeInProgress = await _gitOperations.HasMergeInProgressAsync(_workingDirectory);
			if (!IsCompleted && !HasMergeInProgress && OriginalBranch != null && await _gitOperations.GetCurrentBranchAsync(_workingDirectory) != OriginalBranch)
			{
				try
				{
					await _gitOperations.CheckoutAsync(_workingDirectory, OriginalBranch);
					_logger.LogDebug("Restored original branch: {Branch}", OriginalBranch);
					return;
				}
				catch (Exception exception)
				{
					_logger.LogWarning(exception, "Failed to restore original branch: {Branch}", OriginalBranch);
					return;
				}
			}
		}
		catch (Exception exception2)
		{
			_logger.LogWarning(exception2, "Error during GitScope disposal");
		}
	}
}
