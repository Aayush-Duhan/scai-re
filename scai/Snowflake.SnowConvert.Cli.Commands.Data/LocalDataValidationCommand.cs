using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Cli.Console.Writers;
using Snowflake.SnowConvert.Cli.Services.Connection;
using Snowflake.SnowConvert.Cli.Services.Reports;
using Snowflake.SnowConvert.Cli.Services.Selectors;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation.Models;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Snowflake.SnowConvert.Jobs.Services.Selectors.Models;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Cli.Commands.Data;

public class LocalDataValidationCommand : JobCommandBase<DataValidationOptions, DataValidationStateData, DataValidationResult, LocalDataValidationCommandSettings>
{
	private readonly IConnectionResolver _connectionResolver;

	private readonly ITableSelectorResolver _tableSelectorResolver;

	private readonly IDataValidationConfigFileReader _configFileReader;

	private string? _sourceCredentialsId;

	private DbType? _sourceDbType;

	protected override SnowflakeConnectionRequirements SnowflakeRequirements
	{
		get
		{
			SnowflakeConnectionRequirements snowflakeConnectionRequirements = new SnowflakeConnectionRequirements();
			snowflakeConnectionRequirements.IsRequired = true;
			snowflakeConnectionRequirements.RequiredFieldsByAuthMethod = SnowflakeConnectionRequirements.BuildRequiredFieldsByAuthMethod(new global::_003C_003Ez__ReadOnlyArray<SnowflakeAuthMethod>(new SnowflakeAuthMethod[3]
			{
				SnowflakeAuthMethod.Standard,
				SnowflakeAuthMethod.ProgrammaticAccessToken,
				SnowflakeAuthMethod.KeyPair
			}), new global::_003C_003Ez__ReadOnlyArray<SnowflakeCredentialField>(new SnowflakeCredentialField[2]
			{
				SnowflakeCredentialField.Account,
				SnowflakeCredentialField.Username
			}), SnowflakeConnectionRequirements.DefaultAuthMethodFields());
			return snowflakeConnectionRequirements;
		}
	}

	public LocalDataValidationCommand(IDataValidationOrchestrator orchestrator, IResultWriter<DataValidationOptions, DataValidationResult> writer, ITableSelectorResolver tableSelectorResolver, IConnectionResolver connectionResolver, IDataValidationConfigFileReader configFileReader, CommandDependencies dependencies)
		: base((IJobOrchestrator<DataValidationOptions, DataValidationResult, DataValidationStateData>)orchestrator, writer, dependencies)
	{
		_connectionResolver = connectionResolver;
		_tableSelectorResolver = tableSelectorResolver;
		_configFileReader = configFileReader;
	}

	protected override async Task<Result> PrepareExecutionAsync(LocalDataValidationCommandSettings settings)
	{
		Result<(string, DbType)> result = await _connectionResolver.ResolveSourceConnectionAsync(settings.SourceConnection, base.ProjectMetadata?.SourceDialect);
		if (!result.Ok)
		{
			return Result.Failure(result.Error);
		}
		(string, DbType) data = result.Data;
		DbType? sourceDbType = data.Item2;
		_sourceCredentialsId = data.Item1;
		_sourceDbType = sourceDbType;
		return Result.Success();
	}

	protected override Result<DataValidationOptions> BuildOptions(LocalDataValidationCommandSettings settings)
	{
		if (string.IsNullOrEmpty(_sourceCredentialsId) || !_sourceDbType.HasValue)
		{
			return Result<DataValidationOptions>.Failure("CNX0008", ("Connection Type", "Source"));
		}
		if (!string.IsNullOrWhiteSpace(settings.ConfigFile))
		{
			Result<DataValidationConfigData> result = _configFileReader.ReadConfig(settings.ConfigFile);
			if (!result.Ok)
			{
				return Result<DataValidationOptions>.Failure(result.Error);
			}
			DataValidationConfigData data = result.Data;
			return Result<DataValidationOptions>.Success(new DataValidationOptions
			{
				SourceCredentialsId = new QualifiedCredentialsId(_sourceDbType.Value, _sourceCredentialsId),
				TargetCredentialsId = new QualifiedCredentialsId(DbType.Snowflake, base.ResolvedSnowflakeConnectionId),
				OutputPath = data.OutputDirectoryPath,
				DbMappings = ParseMappings(settings.DbMappings),
				SchemaMappings = ParseMappings(settings.SchemaMappings),
				Selectors = Array.Empty<DataValidationTableSelector>(),
				TargetDatabase = settings.TargetDatabase,
				ConfigFilePath = settings.ConfigFile,
				ConfigFileTableCount = data.TableCount
			});
		}
		string text = DateTime.UtcNow.ToString("yyyy-MM-dd-HH-mm-ss");
		string outputPath = Path.Combine(base.ProjectRoot, "results", "data-validation", "run-" + text);
		Result<IReadOnlyList<SelectorObject>> result2 = _tableSelectorResolver.ResolveTableSelectors(base.ProjectRoot, settings.Selector);
		if (!result2.Ok)
		{
			return Result<DataValidationOptions>.Failure(result2.Error);
		}
		IReadOnlyList<SelectorObject> data2 = result2.Data;
		if (data2.Count == 0)
		{
			return Result<DataValidationOptions>.Failure("DVL0001");
		}
		DataValidationTableSelector[] selectors = data2.Select(ConvertToValidationSelector).ToArray();
		return Result<DataValidationOptions>.Success(new DataValidationOptions
		{
			SourceCredentialsId = new QualifiedCredentialsId(_sourceDbType.Value, _sourceCredentialsId),
			TargetCredentialsId = new QualifiedCredentialsId(DbType.Snowflake, base.ResolvedSnowflakeConnectionId),
			OutputPath = outputPath,
			DbMappings = ParseMappings(settings.DbMappings),
			SchemaMappings = ParseMappings(settings.SchemaMappings),
			Selectors = selectors,
			TargetDatabase = settings.TargetDatabase
		});
	}

	protected override void ProcessStateChanged(JobState<DataValidationStateData> state)
	{
		if (state.Status.IsTerminal())
		{
			if (state.Status == JobStatus.Failed && !string.IsNullOrEmpty(state.Data?.ErrorMessage))
			{
				Logger.LogError("Data validation failed: {ErrorMessage}", state.Data.ErrorMessage);
			}
			int value = state.Data?.TotalTables ?? 0;
			UpdateProgress(100.0, $"Validating tables ({value}/{value})...");
			return;
		}
		DataValidationStateData data = state.Data;
		if (data == null)
		{
			if (!string.IsNullOrEmpty(state.Message))
			{
				Logger.LogDebug("Job state: {Message}", state.Message);
			}
			return;
		}
		int startedTables = data.StartedTables;
		int totalTables = data.TotalTables;
		int num = Math.Max(0, startedTables - 1);
		double percentage = ((totalTables > 0) ? ((double)num / (double)totalTables) : 0.0);
		UpdateProgress(percentage, $"Validating tables ({num}/{totalTables})...");
	}

	protected override int HandleJobResult(JobResult<DataValidationResult> result)
	{
		if (!result.Ok)
		{
			string text = result.Error?.Message ?? "Unknown error occurred";
			DisplayAndLogError(Writer.JobTitle + " failed: " + text, Writer.JobTitle);
			return 1;
		}
		if (result.Data == null)
		{
			DisplayAndLogError("Data validation completed but returned no result data.", Writer.JobTitle);
			return 1;
		}
		DataValidationResult data = result.Data;
		if (!string.IsNullOrWhiteSpace(data.UserFriendlyError))
		{
			DisplayAndLogError(data.UserFriendlyError, Writer.JobTitle);
			return 1;
		}
		if (!data.Status.IsFinished())
		{
			DisplayAndLogError($"Data validation ended with status {data.Status}. Please check the execution logs at: {data.OutputPath}", Writer.JobTitle);
			return 1;
		}
		Logger.LogInformation("Data validation completed. Units: {Units}, Errors: {Errors}, Status: {Status}, Output: {OutputPath}", data.Units, data.Errors, data.Status, data.OutputPath);
		Writer.WriteResults(data);
		return (data.Errors > 0) ? 1 : 0;
	}

	private Dictionary<string, string> ParseMappings(string[]? mappings)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		if (mappings == null)
		{
			return dictionary;
		}
		for (int i = 0; i < mappings.Length; i++)
		{
			string[] array = mappings[i].Split(':', 2);
			if (array.Length != 2)
			{
				continue;
			}
			string text = array[0].Trim();
			string text2 = array[1].Trim();
			if (text.Length > 0 && text2.Length > 0)
			{
				if (dictionary.ContainsKey(text))
				{
					Logger.LogWarning("Duplicate mapping found for key {Key}, with original value {OriginalValue}. Overwriting with new value {NewValue}.", text, dictionary[text], text2);
				}
				dictionary[text] = text2;
			}
		}
		return dictionary;
	}

	private static DataValidationTableSelector ConvertToValidationSelector(SelectorObject selector)
	{
		string fullyQualifiedName = (string.IsNullOrEmpty(selector.Source.Database) ? (selector.Source.Schema + "." + selector.Source.Name) : $"{selector.Source.Database}.{selector.Source.Schema}.{selector.Source.Name}");
		return new DataValidationTableSelector
		{
			FullyQualifiedName = fullyQualifiedName,
			ShortTargetName = selector.Target.Name
		};
	}
}
