using System;
using System.Threading;
using System.Threading.Tasks;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Snowflake.SnowConvert.Jobs.Infrastructure;
using Snowflake.SnowConvert.Results;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Git;

public class GitEnableCommand : SimpleCommandBase<GitEnableSettings>
{
	private readonly IGitService _gitService;

	protected override string CommandName => "GitEnable";

	protected override object GetTelemetryPayloadForStartedEvent(GitEnableSettings settings)
	{
		return new { settings.BaselineBranch };
	}

	public GitEnableCommand(CommandDependencies dependencies)
		: base(dependencies)
	{
		_gitService = dependencies.GitService;
	}

	protected override async Task<Result> ExecuteCommandAsync(CommandContext context, GitEnableSettings settings, CancellationToken cancellationToken)
	{
		if (_gitService.IsEnabled)
		{
			Console.Warning("Git workflow is already enabled for this project.");
			return Result.Success();
		}
		Result result = await _gitService.EnableGitFlowAsync(settings.BaselineBranch);
		if (!result.Ok)
		{
			TelemetryService.TrackException(new Exception(result.Error.Message), result.Error.Code);
			return result;
		}
		Console.Success("Git repository initialized on branch '" + settings.BaselineBranch + "'");
		Console.Success("Git workflow enabled in project configuration");
		TelemetryService.TrackEvent("GitFlowEnabled", new { settings.BaselineBranch });
		return Result.Success();
	}
}
