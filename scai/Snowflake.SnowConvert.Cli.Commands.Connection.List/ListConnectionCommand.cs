using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Services.Credentials;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Snowflake.SnowConvert.Results;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Connection.List;

public class ListConnectionCommand : SimpleCommandBase<ListConnectionSettings>
{
	private readonly ITomlCredentialsManager _credentialsManager;

	private readonly SnowflakeConnectionsProvider _snowflakeConnectionsProvider;

	protected override string CommandName => "list";

	protected override bool RequiresProject => false;

	protected override bool RequiresSnowflakeAuthentication => false;

	public ListConnectionCommand(CommandDependencies dependencies, ITomlCredentialsManager credentialsManager, SnowflakeConnectionsProvider snowflakeConnectionsProvider)
		: base(dependencies)
	{
		_credentialsManager = credentialsManager;
		_snowflakeConnectionsProvider = snowflakeConnectionsProvider;
	}

	protected override object GetTelemetryPayloadForStartedEvent(ListConnectionSettings settings)
	{
		return new { settings.SourceLanguage };
	}

	protected override async Task<Result> ExecuteCommandAsync(CommandContext context, ListConnectionSettings settings, CancellationToken cancellationToken)
	{
		if (string.IsNullOrEmpty(settings.SourceLanguage))
		{
			return await DisplayConnectionSummaryAsync();
		}
		return await DisplayDetailedConnectionsAsync(settings.SourceLanguage);
	}

	private async Task<Result> DisplayConnectionSummaryAsync()
	{
		bool hasAnyConnections = false;
		List<(string, string)> list = _snowflakeConnectionsProvider.ListConnectionsWithSources();
		if (list.Count > 0)
		{
			Console.WriteLine();
			hasAnyConnections = true;
			Console.MarkupLine("[bold]Snowflake connections[/]");
			Table table = ConsoleFormatters.CreateTable().AddColumn("File").AddColumn("Connection name");
			foreach (var (text, text2) in list)
			{
				table.AddRow(text2, text);
			}
			Console.Write(table);
			Console.WriteLine();
		}
		List<(DbType DbType, string ConnectionName)> sourceConnections = new List<(DbType, string)>();
		foreach (DbType dbType in DatabaseCapabilities.SourceDatabaseTypes)
		{
			foreach (KeyValuePair<string, DbCredentials> item in await _credentialsManager.ListCredentialsAsync(dbType))
			{
				sourceConnections.Add((dbType, item.Key));
			}
		}
		if (sourceConnections.Count > 0)
		{
			hasAnyConnections = true;
			Console.MarkupLine("[bold]Source database connections[/]");
			Table table2 = ConsoleFormatters.CreateTable().AddColumn("Database Type").AddColumn("Connection name");
			foreach (var (dbType2, text3) in sourceConnections)
			{
				table2.AddRow(dbType2.ToString(), text3);
			}
			Console.Write(table2);
			Console.WriteLine();
		}
		if (!hasAnyConnections)
		{
			Console.Warning("No connections found.");
			return Result.Success();
		}
		Console.WriteLine("To see connection details:");
		Console.MarkupLine("- Snowflake: " + ConsoleFormatters.Highlight("snow connection list"));
		Console.MarkupLine("- Source database: " + ConsoleFormatters.Highlight("scai connection list --source-language <LANGUAGE>"));
		return Result.Success();
	}

	private async Task<Result> DisplayDetailedConnectionsAsync(string sourceLanguage)
	{
		if (!ConnectionCommandUtils.TryParseAndValidateDbType(sourceLanguage, out var dbType))
		{
			return Result.Failure("CNX0019", ("sourceLanguage", sourceLanguage));
		}
		Dictionary<string, DbCredentials> result = await _credentialsManager.ListCredentialsAsync(dbType);
		if (result.Count == 0)
		{
			Console.MarkupLine("No connections found");
			return Result.Success();
		}
		DbCredentials obj = await _credentialsManager.GetDefaultCredentials(dbType);
		string configPathForDbType = _credentialsManager.GetConfigPathForDbType(dbType);
		string b = obj?.Id;
		Console.DimLine("Reading connections from \"" + configPathForDbType + "\"");
		Console.Spacing();
		Table table = ConsoleFormatters.CreateTable().AddColumn("Connection Name").AddColumn("Connection Type")
			.AddColumn("Credentials")
			.AddColumn("Is Default?");
		foreach (KeyValuePair<string, DbCredentials> item in result)
		{
			bool flag = string.Equals(item.Key, b, StringComparison.OrdinalIgnoreCase);
			table.AddRow(item.Key, item.Value.DbType.ToString(), ConnectionCommandUtils.SerializeCredentialsToJsonWithMaskedSecrets(item.Value), flag.ToString());
		}
		Console.Write(table);
		return Result.Success();
	}
}
