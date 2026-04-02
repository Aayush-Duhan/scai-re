namespace Snowflake.SnowConvert.Cli.Commands.State;

public class StateEnableCommand : StateToggleCommandBase
{
	protected override string CommandName => "StateEnable";

	protected override bool TargetState => true;

	protected override string AlreadyInStateMessage => "State management is already enabled.";

	protected override string SuccessMessage => "State management enabled in project configuration.";

	public StateEnableCommand(CommandDependencies dependencies)
		: base(dependencies)
	{
	}
}
