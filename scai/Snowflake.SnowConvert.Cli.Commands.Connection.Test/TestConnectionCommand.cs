using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Services.Credentials;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Snowflake.SnowConvert.Results;
using Snowflake.SnowConvertDesktop.Common.Utils;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Connection.Test;

public class TestConnectionCommand : SimpleCommandBase<TestConnectionSettings>
{
	private readonly ITomlCredentialsManager _credentialsManager;

	protected override string CommandName => "test";

	protected override bool RequiresProject => false;

	public TestConnectionCommand(CommandDependencies dependencies, ITomlCredentialsManager credentialsManager)
		: base(dependencies)
	{
		_credentialsManager = credentialsManager;
	}

	protected override object GetTelemetryPayloadForStartedEvent(TestConnectionSettings settings)
	{
		return new
		{
			SourceLanguage = settings.SourceLanguage,
			UsingDefaultConnection = string.IsNullOrEmpty(settings.ConnectionName)
		};
	}

	private static (string key, object value)[] BuildContextKeys(DbType dbType, string? connectionName, params (string key, object value)[] extraKeys)
	{
		List<(string, object)> list = new List<(string, object)> { ("dbType", dbType.ToString()) };
		if (!string.IsNullOrEmpty(connectionName))
		{
			list.Add(("connectionName", connectionName));
		}
		list.AddRange(extraKeys);
		return list.ToArray();
	}

	protected override async Task<Result> ExecuteCommandAsync(CommandContext context, TestConnectionSettings settings, CancellationToken cancellationToken)
	{
		if (string.IsNullOrEmpty(settings.SourceLanguage))
		{
			return Result.Failure("CNX0018");
		}
		if (!ConnectionCommandUtils.TryParseAndValidateDbType(settings.SourceLanguage, out var dbType))
		{
			return Result.Failure("CNX0019", ("sourceLanguage", settings.SourceLanguage));
		}
		DbCredentials credentials;
		if (string.IsNullOrEmpty(settings.ConnectionName))
		{
			credentials = await _credentialsManager.GetDefaultCredentials(dbType);
			if (credentials == null)
			{
				return Result.Failure("CNX0014", ("dbType", dbType));
			}
			Console.MarkupLine(ConsoleFormatters.Bold($"Using default connection {credentials.Id} for {dbType}"));
		}
		else
		{
			credentials = await _credentialsManager.LoadCredentialsAsync(new QualifiedCredentialsId
			{
				DbType = dbType,
				Id = settings.ConnectionName
			});
		}
		if (credentials == null)
		{
			return Result.Failure("CNX0013", BuildContextKeys(dbType, settings.ConnectionName));
		}
		MaybeError<string> testResult = default(MaybeError<string>);
		await Console.Status().Spinner(Spinner.Known.Default).StartAsync("Testing connection...", async delegate
		{
			testResult = await _credentialsManager.TestCredentialsAsync(credentials);
		});
		Table table = ConsoleFormatters.CreateTable();
		table.AddColumn("Key");
		table.AddColumn("Value");
		table.AddRow("Connection name", settings.ConnectionName ?? credentials.Id);
		table.AddEmptyRow();
		table.AddRow("Credentials", ConnectionCommandUtils.SerializeCredentialsToJsonWithMaskedSecrets(credentials));
		table.AddEmptyRow();
		table.AddRow("Status", testResult.Ok ? "Success" : "Failed");
		if (!testResult.Ok)
		{
			table.AddEmptyRow();
			table.AddRow("Error", testResult.Error);
		}
		Console.Write(table);
		return Result.Success();
	}
}
