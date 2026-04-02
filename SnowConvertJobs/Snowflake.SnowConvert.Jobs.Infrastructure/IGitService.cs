using System.Threading.Tasks;
using Snowflake.SnowConvert.Jobs.Services.Git.Models;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Jobs.Infrastructure;

public interface IGitService
{
	bool IsEnabled { get; }

	Task<Result<IGitScope>> BeginScopeAsync(GitStrategy strategy, string? projectRoot = null);

	Task<Result> EnableGitFlowAsync(string baselineBranch, string? projectRoot = null);

	Task<Result<string>> GetUnifiedDiffAsync(string sourcePath, string targetPath);

	Task<Result> OpenDiffToolAsync(string sourcePath, string targetPath);
}
