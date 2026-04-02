using System.Threading;
using System.Threading.Tasks;
using Snowflake.SnowConvert.Results;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Connection;

public class AddSqlServerConnectionCommand : SimpleCommandBase<AddSqlServerConnectionSettings>
{
	private readonly SqlServerCredentialsHandler _handler;

	protected override string CommandName => "connection-add-sql-server";

	protected override bool RequiresProject => false;

	protected override object GetTelemetryPayloadForStartedEvent(AddSqlServerConnectionSettings settings)
	{
		return new
		{
			IsInteractive = string.IsNullOrEmpty(settings.Auth)
		};
	}

	public AddSqlServerConnectionCommand(CommandDependencies dependencies, SqlServerCredentialsHandler handler)
		: base(dependencies)
	{
		_handler = handler;
	}

	protected override async Task<Result> ExecuteCommandAsync(CommandContext context, AddSqlServerConnectionSettings settings, CancellationToken cancellationToken)
	{
		return (!string.IsNullOrEmpty(settings.Auth)) ? (await _handler.ExecuteInlineAsync(settings)) : (await _handler.ExecuteInteractiveAsync(settings));
	}
}
