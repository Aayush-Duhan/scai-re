using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Snowflake.SnowConvert.Results;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Terms;

[Description("Display terms and conditions and prompt for acceptance.\n\nFor CI/CD environments, set SCAI_ACCEPT_TERMS=true to accept automatically.")]
public class TermsAcceptCommand : SimpleCommandBase<TermsAcceptSettings>
{
	protected override string CommandName => "TermsAccept";

	protected override bool RequiresProject => false;

	protected override bool RequiresSnowflakeAuthentication => false;

	protected override bool RequiresTermsAcceptance => false;

	protected override bool SupportsOfflineMode => true;

	public TermsAcceptCommand(CommandDependencies dependencies)
		: base(dependencies)
	{
	}

	protected override bool HandleOfflineMode()
	{
		return true;
	}

	protected override Task<Result> ExecuteCommandAsync(CommandContext context, TermsAcceptSettings settings, CancellationToken cancellationToken)
	{
		if (TermsConditionsService.IsAccepted())
		{
			Console.Success("Terms and conditions (v3.0.0) have already been accepted.");
			return Task.FromResult(Result.Success());
		}
		Console.ShowTerms();
		Console.Spacing();
		if (!Console.ConfirmRequired("Do you accept the terms and conditions?"))
		{
			return Task.FromResult(Result.Failure("TRM0002"));
		}
		Result result = TermsConditionsService.RecordAcceptance();
		if (!result.Ok)
		{
			return Task.FromResult(result);
		}
		Console.Spacing();
		Console.Success("Terms and conditions (v3.0.0) accepted.");
		return Task.FromResult(Result.Success());
	}
}
