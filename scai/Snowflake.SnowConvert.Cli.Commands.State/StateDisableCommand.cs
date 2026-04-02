namespace Snowflake.SnowConvert.Cli.Commands.State;

public class StateDisableCommand : StateToggleCommandBase
{
	protected override string CommandName => "StateDisable";

	protected override bool TargetState => false;

	protected override string AlreadyInStateMessage => "State management is already disabled.";

	protected override string SuccessMessage => "State management disabled in project configuration.";

	public StateDisableCommand(CommandDependencies dependencies)
		: base(dependencies)
	{
	}
}
