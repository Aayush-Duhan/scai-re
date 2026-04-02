using System.Threading.Tasks;

namespace Snowflake.SnowConvert.Jobs.Infrastructure;

public interface IGitOperations
{
	Task<bool> IsGitAvailableAsync(string workingDirectory);

	Task<string?> GetConfigValueAsync(string workingDirectory, string key);

	Task<bool> IsRepositoryAsync(string workingDirectory);

	Task<string> GetCurrentBranchAsync(string workingDirectory);

	Task<bool> HasPendingChangesAsync(string workingDirectory);

	Task CheckoutAsync(string workingDirectory, string branchName);

	Task CreateBranchAsync(string workingDirectory, string branchName);

	Task<bool> BranchExistsAsync(string workingDirectory, string branchName);

	Task<bool> HasMergeInProgressAsync(string workingDirectory);

	Task StageAllAsync(string workingDirectory);

	Task StageAsync(string workingDirectory, string path);

	Task CommitAsync(string workingDirectory, string message);

	Task MergeAsync(string workingDirectory, string branchName);

	Task ResetAsync(string workingDirectory, bool hard = false);

	Task InitializeAsync(string workingDirectory);

	Task<string> GetDiffAsync(string workingDirectory, string? path = null);

	Task<string> GetBranchDiffAsync(string workingDirectory, string baseBranch, string compareBranch);

	Task<(int ExitCode, string StandardOutput, string StandardError)> GetNoIndexUnifiedDiffAsync(string workingDirectory, string targetPath, string sourcePath);

	Task<(int ExitCode, string StandardError)> OpenNoIndexDiffToolAsync(string workingDirectory, string targetPath, string sourcePath);
}
