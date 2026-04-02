using System;
using System.Threading.Tasks;
using CliWrap;
using CliWrap.Buffered;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Jobs.Infrastructure;

namespace Snowflake.SnowConvert.Jobs.Services.Git;

public class GitOperations(ILogger<GitOperations> logger) : IGitOperations
{
	public async Task<bool> IsGitAvailableAsync(string workingDirectory)
	{
		try
		{
			return (await RunGitAsync(workingDirectory, new string[1] { "--version" })).ExitCode == 0;
		}
		catch
		{
			return false;
		}
	}

	public async Task<string?> GetConfigValueAsync(string workingDirectory, string key)
	{
		BufferedCommandResult bufferedCommandResult = await RunGitAsync(workingDirectory, new string[3] { "config", "--get", key });
		if (bufferedCommandResult.ExitCode != 0)
		{
			return null;
		}
		string text = bufferedCommandResult.StandardOutput?.Trim();
		return string.IsNullOrWhiteSpace(text) ? null : text;
	}

	public async Task<bool> IsRepositoryAsync(string workingDirectory)
	{
		return (await RunGitAsync(workingDirectory, new string[2] { "rev-parse", "--git-dir" })).ExitCode == 0;
	}

	public async Task<string> GetCurrentBranchAsync(string workingDirectory)
	{
		return (await RunGitAsyncWithAssert(workingDirectory, new string[3] { "rev-parse", "--abbrev-ref", "HEAD" })).StandardOutput.Trim();
	}

	public async Task<bool> HasPendingChangesAsync(string workingDirectory)
	{
		return !string.IsNullOrWhiteSpace((await RunGitAsync(workingDirectory, new string[2] { "status", "--porcelain" })).StandardOutput);
	}

	public async Task CheckoutAsync(string workingDirectory, string branchName)
	{
		await RunGitAsyncWithAssert(workingDirectory, new string[2] { "checkout", branchName });
		logger.LogDebug("Checked out branch: {BranchName}", branchName);
	}

	public async Task CreateBranchAsync(string workingDirectory, string branchName)
	{
		await RunGitAsyncWithAssert(workingDirectory, new string[2] { "branch", branchName });
		logger.LogDebug("Created branch: {BranchName}", branchName);
	}

	public async Task<bool> BranchExistsAsync(string workingDirectory, string branchName)
	{
		return (await RunGitAsync(workingDirectory, new string[3] { "rev-parse", "--verify", branchName })).ExitCode == 0;
	}

	public async Task<bool> HasMergeInProgressAsync(string workingDirectory)
	{
		return (await RunGitAsync(workingDirectory, new string[3] { "rev-parse", "--verify", "MERGE_HEAD" })).ExitCode == 0;
	}

	public async Task StageAllAsync(string workingDirectory)
	{
		await RunGitAsyncWithAssert(workingDirectory, new string[2] { "add", "-A" });
		logger.LogDebug("Staged all changes");
	}

	public async Task StageAsync(string workingDirectory, string path)
	{
		await RunGitAsyncWithAssert(workingDirectory, new string[3] { "add", "--", path });
		logger.LogDebug("Staged: {Path}", path);
	}

	public async Task CommitAsync(string workingDirectory, string message)
	{
		await RunGitAsyncWithAssert(workingDirectory, new string[3] { "commit", "-m", message });
		logger.LogDebug("Committed changes: {Message}", message);
	}

	public async Task MergeAsync(string workingDirectory, string branchName)
	{
		BufferedCommandResult result = await RunGitAsync(workingDirectory, new string[2] { "merge", branchName });
		if (result.ExitCode == 0)
		{
			logger.LogDebug("Merged branch: {BranchName}", branchName);
			return;
		}
		if (!string.IsNullOrWhiteSpace((await RunGitAsync(workingDirectory, new string[2] { "ls-files", "-u" })).StandardOutput))
		{
			logger.LogWarning("Merge conflicts with branch {BranchName} require manual resolution", branchName);
			throw new MergeConflictException(branchName);
		}
		ThrowGitError(result);
	}

	public async Task ResetAsync(string workingDirectory, bool hard = false)
	{
		await RunGitAsyncWithAssert(workingDirectory, (!hard) ? new string[1] { "reset" } : new string[2] { "reset", "--hard" });
		logger.LogDebug("Reset working directory (hard: {Hard})", hard);
	}

	public async Task InitializeAsync(string workingDirectory)
	{
		await RunGitAsyncWithAssert(workingDirectory, new string[1] { "init" });
		logger.LogDebug("Initialized git repository");
	}

	public async Task<string> GetDiffAsync(string workingDirectory, string? path = null)
	{
		BufferedCommandResult bufferedCommandResult = ((!string.IsNullOrEmpty(path)) ? (await RunGitAsyncWithAssert(workingDirectory, new string[3] { "diff", "--", path })) : (await RunGitAsyncWithAssert(workingDirectory, new string[1] { "diff" })));
		return bufferedCommandResult.StandardOutput;
	}

	public async Task<string> GetBranchDiffAsync(string workingDirectory, string baseBranch, string compareBranch)
	{
		return (await RunGitAsyncWithAssert(workingDirectory, new string[2]
		{
			"diff",
			baseBranch + ".." + compareBranch
		})).StandardOutput;
	}

	public async Task<(int ExitCode, string StandardOutput, string StandardError)> GetNoIndexUnifiedDiffAsync(string workingDirectory, string targetPath, string sourcePath)
	{
		BufferedCommandResult bufferedCommandResult = await RunGitAsync(workingDirectory, new string[5] { "diff", "--no-index", "--", targetPath, sourcePath });
		return (ExitCode: bufferedCommandResult.ExitCode, StandardOutput: bufferedCommandResult.StandardOutput ?? string.Empty, StandardError: bufferedCommandResult.StandardError ?? string.Empty);
	}

	public async Task<(int ExitCode, string StandardError)> OpenNoIndexDiffToolAsync(string workingDirectory, string targetPath, string sourcePath)
	{
		BufferedCommandResult bufferedCommandResult = await RunGitAsync(workingDirectory, new string[6] { "difftool", "--no-index", "--no-prompt", "--", targetPath, sourcePath });
		return (ExitCode: bufferedCommandResult.ExitCode, StandardError: bufferedCommandResult.StandardError ?? string.Empty);
	}

	private async Task<BufferedCommandResult> RunGitAsync(string workingDirectory, string[] arguments)
	{
		logger.LogTrace("Executing: git {Arguments} in {WorkingDirectory}", string.Join(" ", arguments), workingDirectory);
		return await Cli.Wrap("git").WithArguments(arguments).WithWorkingDirectory(workingDirectory)
			.WithValidation(CommandResultValidation.None)
			.ExecuteBufferedAsync();
	}

	private async Task<BufferedCommandResult> RunGitAsyncWithAssert(string workingDirectory, string[] arguments)
	{
		BufferedCommandResult bufferedCommandResult = await RunGitAsync(workingDirectory, arguments);
		if (bufferedCommandResult.ExitCode != 0)
		{
			ThrowGitError(bufferedCommandResult);
		}
		return bufferedCommandResult;
	}

	private void ThrowGitError(BufferedCommandResult result)
	{
		string text = ((!string.IsNullOrWhiteSpace(result.StandardError)) ? result.StandardError.Trim() : $"Command failed with exit code {result.ExitCode}");
		logger.LogWarning("Git command failed: {Error}", text);
		throw new InvalidOperationException("Git command failed: " + text);
	}
}
