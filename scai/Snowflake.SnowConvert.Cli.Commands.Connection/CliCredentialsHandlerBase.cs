using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Services.Credentials;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Snowflake.SnowConvert.Results;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Connection;

public abstract class CliCredentialsHandlerBase<TSettings> : ICliCredentialsHandler<TSettings> where TSettings : CommandSettings
{
	protected readonly IAnsiConsole Console;

	protected readonly ITomlCredentialsManager CredentialsManager;

	protected readonly DbType DbType;

	protected TSettings Settings;

	protected abstract IReadOnlyDictionary<string, AuthDefinition<TSettings>> Auths { get; }

	protected abstract string HeaderTitle { get; }

	protected CliCredentialsHandlerBase(IAnsiConsole console, ITomlCredentialsManager credentialsManager, DbType dbType)
	{
		Console = console;
		CredentialsManager = credentialsManager;
		DbType = dbType;
	}

	protected abstract string? Get(TSettings settings, string name);

	protected abstract void Set(TSettings settings, string name, string? value);

	protected abstract string? GetConnectionName(TSettings settings);

	protected abstract void SetConnectionName(TSettings settings, string value);

	protected abstract string? GetAuthMethod(TSettings settings);

	protected static int ParseIntOrDefault(string? value, int fallback)
	{
		if (!int.TryParse(value, out var result) || result <= 0)
		{
			return fallback;
		}
		return result;
	}

	protected static int ParseIntOrDefault(int value, int fallback)
	{
		if (value <= 0)
		{
			return fallback;
		}
		return value;
	}

	public async Task<Result> ExecuteInteractiveAsync(TSettings settings)
	{
		Settings = settings;
		Console.Header(HeaderTitle);
		string key = Console.Prompt(new SelectionPrompt<string>().Title("Select authentication method:").PageSize(10).AddChoices(Auths.Keys)
			.UseConverter((string key2) => Auths[key2].DisplayName));
		Console.Spacing();
		AuthDefinition<TSettings> authDefinition = Auths[key];
		FieldDescriptor[] fields = authDefinition.Fields;
		foreach (FieldDescriptor fieldDescriptor in fields)
		{
			string promptLabel = GetPromptLabel(fieldDescriptor);
			TextPrompt<string> textPrompt = new TextPrompt<string>(promptLabel + ":");
			if (!fieldDescriptor.Required)
			{
				textPrompt.AllowEmpty();
			}
			if (!string.IsNullOrEmpty(fieldDescriptor.DefaultValue))
			{
				textPrompt = new TextPrompt<string>(fieldDescriptor.Name ?? "");
				textPrompt.DefaultValue(fieldDescriptor.DefaultValue);
				textPrompt.ShowDefaultValue();
			}
			if (fieldDescriptor.Required)
			{
				textPrompt.ValidationErrorMessage(promptLabel + " is required");
			}
			if (fieldDescriptor.Secret)
			{
				textPrompt.Secret();
			}
			string value = Console.Prompt(textPrompt);
			Set(settings, fieldDescriptor.Name, value);
		}
		return await SaveAsync(authDefinition);
	}

	public async Task<Result> ExecuteInlineAsync(TSettings settings)
	{
		Settings = settings;
		if (string.IsNullOrEmpty(GetConnectionName(settings)))
		{
			return Result.Failure("CNX0001");
		}
		string authMethod = GetAuthMethod(settings);
		if (string.IsNullOrEmpty(authMethod))
		{
			return Result.Failure("CNX0003");
		}
		string key = authMethod.ToLowerInvariant();
		if (!Auths.TryGetValue(key, out AuthDefinition<TSettings> value))
		{
			return Result.Failure("CNX0004", ("AuthMethod", authMethod));
		}
		string[] source = (from f in value.Fields
			where f.Required && IsNullOrEmpty(Get(settings, f.Name))
			select f.Flag).ToArray();
		if (source.Any())
		{
			return Result.Failure("CNX0005", ("AuthMethod", value.DisplayName), ("Required", string.Join(", ", source.Select((string m) => m))));
		}
		return await SaveAsync(value);
	}

	public DbCredentialsToSave? CreateCredentials(string authMethod)
	{
		string key = authMethod.ToLowerInvariant();
		if (!Auths.TryGetValue(key, out AuthDefinition<TSettings> value))
		{
			return null;
		}
		string connectionName = GetConnectionName(Settings);
		if (string.IsNullOrEmpty(connectionName))
		{
			return null;
		}
		return new DbCredentialsToSave
		{
			Id = connectionName,
			Credentials = (DbCredentials)value.CreateModel(Settings)
		};
	}

	private async Task<Result> SaveAsync(AuthDefinition<TSettings> auth)
	{
		string connectionName = GetConnectionName(Settings);
		if (string.IsNullOrEmpty(connectionName))
		{
			Console.Spacing();
			string text = Console.Prompt(new TextPrompt<string>("Connection name:").ValidationErrorMessage("Connection name is required"));
			SetConnectionName(Settings, text);
			connectionName = text;
		}
		if ((await CredentialsManager.ListCredentialsAsync(DbType)).ContainsKey(connectionName))
		{
			return Result.Failure("CNX0002", ("ConnectionName", connectionName));
		}
		DbCredentialsToSave toSave = new DbCredentialsToSave
		{
			Id = connectionName,
			Credentials = (DbCredentials)auth.CreateModel(Settings)
		};
		if (!(await CredentialsManager.CreateOrEditCredentials(toSave)).Ok)
		{
			return Result.Failure("CNX0006");
		}
		Console.Spacing();
		Console.Success("Connection '" + connectionName + "' added successfully");
		Console.InfoLine("Credentials saved at", CredentialsManager.GetConfigPathForDbType(toSave.Credentials.DbType));
		return Result.Success();
	}

	private static bool IsNullOrEmpty(string? value)
	{
		return string.IsNullOrWhiteSpace(value);
	}

	private static string ToKebabCase(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return value;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < value.Length; i++)
		{
			if (char.IsUpper(value[i]) && i > 0)
			{
				stringBuilder.Append('-');
			}
			stringBuilder.Append(char.ToLowerInvariant(value[i]));
		}
		return stringBuilder.ToString();
	}

	private static string GetPromptLabel(FieldDescriptor field)
	{
		if (!string.IsNullOrWhiteSpace(field.PromptLabel))
		{
			return field.PromptLabel;
		}
		string str = ToKebabCase(field.Name).Replace("-", " ");
		return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(str);
	}
}
