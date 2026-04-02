using System;
using System.Threading;
using System.Threading.Tasks;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Services.Credentials;
using Snowflake.SnowConvert.Results;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Connection.SetDefault;

public class SetDefaultConnectionCommand : SimpleCommandBase<SetDefaultConnectionSettings>
{
	private readonly ITomlCredentialsManager _credentialsManager;

	protected override string CommandName => "set-default";

	protected override bool RequiresProject => false;

	public SetDefaultConnectionCommand(CommandDependencies dependencies, ITomlCredentialsManager credentialsManager)
		: base(dependencies)
	{
		_credentialsManager = credentialsManager;
	}

	protected override object GetTelemetryPayloadForStartedEvent(SetDefaultConnectionSettings settings)
	{
		return new { settings.SourceLanguage };
	}

	protected override async Task<Result> ExecuteCommandAsync(CommandContext context, SetDefaultConnectionSettings settings, CancellationToken cancellationToken)
	{
		if (string.IsNullOrEmpty(settings.SourceLanguage))
		{
			return Result.Failure("CNX0018");
		}
		if (!TryParseAndValidateDbType(settings.SourceLanguage, out var dbType))
		{
			return Result.Failure("CNX0019", ("sourceLanguage", settings.SourceLanguage));
		}
		Result result = await _credentialsManager.SetDefaultCredentials(dbType, settings.ConnectionName);
		if (!result.Ok)
		{
			return result;
		}
		Console.Success($"Default connection for {dbType} set to '{settings.ConnectionName}'");
		return Result.Success();
	}

	private static bool TryParseAndValidateDbType(string value, out DbType dbType)
	{
		if (Enum.TryParse<DbType>(value, ignoreCase: true, out dbType))
		{
			return DatabaseCapabilities.IsSourceDatabase(dbType);
		}
		return false;
	}
}
