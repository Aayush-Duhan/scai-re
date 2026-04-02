using System.Threading;
using System.Threading.Tasks;
using Snowflake.SnowConvert.Results;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Connection;

public class AddRedshiftConnectionCommand : SimpleCommandBase<AddRedshiftConnectionSettings>
{
	private readonly RedshiftCredentialsHandler _handler;

	protected override string CommandName => "connection-add-redshift";

	protected override bool RequiresProject => false;

	protected override object GetTelemetryPayloadForStartedEvent(AddRedshiftConnectionSettings settings)
	{
		return new
		{
			IsInteractive = string.IsNullOrEmpty(settings.Auth)
		};
	}

	public AddRedshiftConnectionCommand(CommandDependencies dependencies, RedshiftCredentialsHandler handler)
		: base(dependencies)
	{
		_handler = handler;
	}

	protected override async Task<Result> ExecuteCommandAsync(CommandContext context, AddRedshiftConnectionSettings settings, CancellationToken cancellationToken)
	{
		return (!string.IsNullOrEmpty(settings.Auth)) ? (await _handler.ExecuteInlineAsync(settings)) : (await _handler.ExecuteInteractiveAsync(settings));
	}
}
