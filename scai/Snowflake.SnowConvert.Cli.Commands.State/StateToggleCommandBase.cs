using System.Threading;
using System.Threading.Tasks;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Snowflake.SnowConvert.Results;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.State;

public abstract class StateToggleCommandBase : SimpleCommandBase<EmptySettings>
{
	protected abstract bool TargetState { get; }

	protected abstract string AlreadyInStateMessage { get; }

	protected abstract string SuccessMessage { get; }

	protected StateToggleCommandBase(CommandDependencies dependencies)
		: base(dependencies)
	{
	}

	protected override object GetTelemetryPayloadForStartedEvent(EmptySettings settings)
	{
		return new { TargetState };
	}

	protected override Task<Result> ExecuteCommandAsync(CommandContext context, EmptySettings settings, CancellationToken cancellationToken)
	{
		if (base.ProjectMetadata.StateManagement == TargetState)
		{
			Console.Warning(AlreadyInStateMessage);
			return Task.FromResult(Result.Success());
		}
		base.ProjectMetadata.StateManagement = TargetState;
		Result result = ProjectService.UpdateProjectMetadata(base.ProjectRoot, base.ProjectMetadata);
		if (result.Ok)
		{
			Console.Success(SuccessMessage);
		}
		return Task.FromResult(result);
	}
}
