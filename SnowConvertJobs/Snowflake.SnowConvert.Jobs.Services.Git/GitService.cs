using System;
using System.IO;
using System.Threading.Tasks;
using CliWrap;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Jobs.Infrastructure;
using Snowflake.SnowConvert.Jobs.Services.Git.Models;
using Snowflake.SnowConvert.Jobs.Services.Project;
using Snowflake.SnowConvert.Jobs.Services.Project.Models;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Jobs.Services.Git;

public class GitService : IGitService
{
	private readonly IGitOperations _gitOperations;

	private readonly IProjectService _projectService;

	private readonly ILogger<GitService> _logger;

	public bool IsEnabled
	{
		get
		{
			string text = _projectService.FindProjectRoot();
			if (text == null)
			{
				return false;
			}
			return GetGitConfiguration(text)?.Enabled ?? false;
		}
	}

	public GitService(IGitOperations gitOperations, IProjectService projectService, ILogger<GitService> logger)
	{
		_gitOperations = gitOperations;
		_projectService = projectService;
		_logger = logger;
	}

	public async Task<Result<IGitScope>> BeginScopeAsync(GitStrategy strategy, string? projectRoot = null)
	{
		string workingDirectory = projectRoot ?? _projectService.FindProjectRoot();
		if (workingDirectory == null)
		{
			_logger.LogWarning("No project found in current directory or parent directories");
			return Result<IGitScope>.Failure("PRJ0003");
		}
		if (strategy.FlowType == GitFlowType.None || !IsEnabled)
		{
			_logger.LogDebug("Git flow disabled or None strategy - returning NoOpGitScope");
			return Result<IGitScope>.Success(new NoOpGitScope());
		}
		if (!(await _gitOperations.IsRepositoryAsync(workingDirectory)))
		{
			_logger.LogWarning("Directory is not a git repository: {Directory}", workingDirectory);
			return Result<IGitScope>.Failure("GIT0002");
		}
		if (await _gitOperations.HasPendingChangesAsync(workingDirectory))
		{
			_logger.LogWarning("Working directory has uncommitted changes");
			return Result<IGitScope>.Failure("GIT0001");
		}
		string originalBranch = await _gitOperations.GetCurrentBranchAsync(workingDirectory);
		_logger.LogDebug("Starting git scope from branch: {Branch}", originalBranch);
		string baselineBranch = null;
		if (strategy.FlowType == GitFlowType.VendorBranchUpdate)
		{
			baselineBranch = strategy.BaselineBranch ?? GetGitConfiguration(workingDirectory)?.BaselineBranch ?? GitConfiguration.Default.BaselineBranch;
			if (!(await _gitOperations.BranchExistsAsync(workingDirectory, baselineBranch)))
			{
				_logger.LogError("Baseline branch '{Branch}' does not exist", baselineBranch);
				return Result<IGitScope>.Failure("GIT0003", ("branch", baselineBranch));
			}
			await _gitOperations.CheckoutAsync(workingDirectory, baselineBranch);
			_logger.LogDebug("Checked out baseline branch: {Branch}", baselineBranch);
		}
		return Result<IGitScope>.Success(new GitScope(_gitOperations, workingDirectory, strategy, originalBranch, baselineBranch, _logger));
	}

	public async Task<Result> EnableGitFlowAsync(string baselineBranch, string? projectRoot = null)
	{
		string workingDirectory = projectRoot ?? _projectService.FindProjectRoot();
		if (workingDirectory == null)
		{
			_logger.LogWarning("No project root found in current directory or parent directories");
			return Result.Failure("PRJ0003");
		}
		try
		{
			bool isNewRepo = !(await _gitOperations.IsRepositoryAsync(workingDirectory));
			if (isNewRepo)
			{
				await _gitOperations.InitializeAsync(workingDirectory);
				_logger.LogInformation("Initialized git repository");
			}
			GitConfiguration gitConfiguration = GetGitConfiguration(workingDirectory) ?? GitConfiguration.Default;
			gitConfiguration.BaselineBranch = baselineBranch;
			gitConfiguration.Enabled = true;
			Result result = SaveGitConfiguration(workingDirectory, gitConfiguration);
			if (!result.Ok)
			{
				return result;
			}
			if (!isNewRepo)
			{
				await _gitOperations.StageAsync(workingDirectory, ProjectPaths.ProjectYaml);
				await _gitOperations.CommitAsync(workingDirectory, "Enable git workflow");
			}
			else
			{
				await _gitOperations.StageAllAsync(workingDirectory);
				await _gitOperations.CommitAsync(workingDirectory, "Initial commit - SnowConvert project (git workflow enabled)");
				_logger.LogInformation("Created initial commit");
			}
			if (!(await _gitOperations.BranchExistsAsync(workingDirectory, baselineBranch)))
			{
				await _gitOperations.CreateBranchAsync(workingDirectory, baselineBranch);
				_logger.LogInformation("Created baseline branch: {Branch}", baselineBranch);
			}
			_logger.LogInformation("Git workflow enabled successfully");
			return Result.Success();
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "Failed to enable git workflow");
			return Result.Failure("GIT0008");
		}
	}

	public async Task<Result<string>> GetUnifiedDiffAsync(string sourcePath, string targetPath)
	{
		try
		{
			string gitWorkingDirectory = GetGitWorkingDirectory();
			var (num, value, text) = await _gitOperations.GetNoIndexUnifiedDiffAsync(gitWorkingDirectory, targetPath, sourcePath);
			if ((uint)num <= 1u)
			{
				return Result<string>.Success(value);
			}
			_logger.LogWarning("git diff --no-index failed (exit={ExitCode}). stderr: {StdErr}", num, text);
			return Result<string>.Failure("GIT0009", ("exitCode", num), ("stderr", text));
		}
		catch (Exception ex)
		{
			_logger.LogWarning(ex, "Failed to run git diff command");
			return Result<string>.Failure("GIT0009", ("error", ex.Message));
		}
	}

	public async Task<Result> OpenDiffToolAsync(string sourcePath, string targetPath)
	{
		_logger.LogInformation("Opening diff - Source: {SourcePath}, Target: {TargetPath}", sourcePath, targetPath);
		Result gitResult = await TryOpenWithGitDiffToolAsync(sourcePath, targetPath);
		if (gitResult.Ok)
		{
			return Result.Success();
		}
		_logger.LogDebug("Git difftool failed, trying VS Code as fallback");
		if (await TryOpenWithVsCodeAsync(sourcePath, targetPath))
		{
			return Result.Success();
		}
		_logger.LogError("No diff tool available. Configure git difftool or install VS Code.");
		return gitResult;
	}

	private async Task<Result> TryOpenWithGitDiffToolAsync(string sourcePath, string targetPath)
	{
		string workingDirectory = GetGitWorkingDirectory();
		if (!(await _gitOperations.IsGitAvailableAsync(workingDirectory)))
		{
			_logger.LogDebug("Git is not installed or not available");
			return Result.Failure("GIT0007");
		}
		try
		{
			if (string.IsNullOrWhiteSpace(await _gitOperations.GetConfigValueAsync(workingDirectory, "diff.tool")))
			{
				_logger.LogDebug("No git difftool configured");
				return Result.Failure("GIT0010");
			}
			var (num, text) = await _gitOperations.OpenNoIndexDiffToolAsync(workingDirectory, targetPath, sourcePath);
			if (num == 0 || (num == 1 && string.IsNullOrWhiteSpace(text)))
			{
				_logger.LogInformation("Opened git difftool: {Source} vs {Target}", sourcePath, targetPath);
				return Result.Success();
			}
			_logger.LogDebug("git difftool failed (exit={ExitCode}). stderr: {StdErr}", num, text);
			return Result.Failure("GIT0009", ("exitCode", num), ("stderr", text));
		}
		catch (Exception ex)
		{
			_logger.LogDebug(ex, "Failed to run git difftool command");
			return Result.Failure("GIT0009", ("error", ex.Message));
		}
	}

	protected virtual async Task<bool> TryOpenWithVsCodeAsync(string sourcePath, string targetPath)
	{
		try
		{
			CommandResult commandResult = await Cli.Wrap("code").WithArguments(new global::_003C_003Ez__ReadOnlyArray<string>(new string[4] { "--diff", "--wait", sourcePath, targetPath })).WithValidation(CommandResultValidation.None)
				.ExecuteAsync();
			if (commandResult.ExitCode == 0)
			{
				_logger.LogInformation("Opened VS Code diff: {Source} vs {Target}", sourcePath, targetPath);
				return true;
			}
			_logger.LogDebug("VS Code diff failed with exit code {ExitCode}", commandResult.ExitCode);
			return false;
		}
		catch (Exception exception)
		{
			_logger.LogDebug(exception, "VS Code not available");
			return false;
		}
	}

	private string GetGitWorkingDirectory()
	{
		return _projectService.FindProjectRoot() ?? Directory.GetCurrentDirectory();
	}

	private GitConfiguration? GetGitConfiguration(string projectRoot)
	{
		Result<ProjectMetadata> result = _projectService.LoadProjectMetadata(projectRoot);
		if (!result.Ok || result.Data == null)
		{
			return null;
		}
		return result.Data.Git ?? GitConfiguration.Default;
	}

	private Result SaveGitConfiguration(string projectRoot, GitConfiguration config)
	{
		Result<ProjectMetadata> result = _projectService.LoadProjectMetadata(projectRoot);
		if (!result.Ok || result.Data == null)
		{
			return Result.Failure("PRJ0011");
		}
		ProjectMetadata data = result.Data;
		data.Git = config;
		return _projectService.UpdateProjectMetadata(projectRoot, data);
	}
}
