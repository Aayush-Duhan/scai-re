using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Snowflake.SnowConvert.Results;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Terms;

[Description("Display terms and conditions.")]
public class TermsShowCommand : SimpleCommandBase<TermsShowSettings>
{
	protected override string CommandName => "TermsShow";

	protected override bool RequiresProject => false;

	protected override bool RequiresSnowflakeAuthentication => false;

	protected override bool RequiresTermsAcceptance => false;

	protected override bool SupportsOfflineMode => true;

	public TermsShowCommand(CommandDependencies dependencies)
		: base(dependencies)
	{
	}

	protected override bool HandleOfflineMode()
	{
		return true;
	}

	protected override Task<Result> ExecuteCommandAsync(CommandContext context, TermsShowSettings settings, CancellationToken cancellationToken)
	{
		Console.ShowTerms();
		return Task.FromResult(Result.Success());
	}
}
