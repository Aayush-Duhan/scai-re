using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Cli.Console.Writers;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Models.CloudDataMigration;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration.Cloud;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration.Cloud.Models;
using Snowflake.SnowConvert.Results;
using Spectre.Console;
using Spectre.Console.Rendering;
using YamlDotNet.Core;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Snowflake.SnowConvert.Cli.Commands.Data.CloudDataMigration;

public class CloudDataMigrateCommand : AsyncJobCommandBase<CloudDataMigrationOptions, CloudDataMigrationLoadingOptions, CloudDataMigrationState, CloudDataMigrationState, CloudDataMigrateCommandSettings>
{
	private bool watch;

	private LiveDisplayContext? liveContext;

	protected override bool ShouldWatch => watch;

	protected override bool ShowProgressBar => ShouldWatch;

	public CloudDataMigrateCommand(CommandDependencies dependencies, CloudDataMigrationOrchestrator orchestrator, IResultWriter<CloudDataMigrationOptions, CloudDataMigrationState> writer)
		: base((IAsyncJobOrchestrator<CloudDataMigrationOptions, CloudDataMigrationLoadingOptions, CloudDataMigrationState, CloudDataMigrationState>)orchestrator, writer, dependencies)
	{
	}

	private static Result ValidateConfigPath(string configPath)
	{
		if (string.IsNullOrWhiteSpace(configPath))
		{
			return Result.Failure("DMG0001");
		}
		if (!File.Exists(configPath))
		{
			return Result.Failure("DMG0002", ("path", configPath));
		}
		string text = Path.GetExtension(configPath).ToLowerInvariant();
		if (text != ".yaml" && text != ".yml")
		{
			return Result.Failure("DMG0003", ("path", configPath));
		}
		return Result.Success();
	}

	private static Result ValidateComputePool(string computePool)
	{
		if (!string.IsNullOrWhiteSpace(computePool))
		{
			return Result.Success();
		}
		return Result.Failure("DMG0004");
	}

	internal static Result<CloudDataMigrationConfigDto> ValidateConfigContent(string configContent)
	{
		List<string> list = new List<string>();
		CloudDataMigrationConfigDto cloudDataMigrationConfigDto = null;
		try
		{
			cloudDataMigrationConfigDto = new DeserializerBuilder().WithNamingConvention(CamelCaseNamingConvention.Instance).Build().Deserialize<CloudDataMigrationConfigDto>(configContent);
		}
		catch (YamlException ex)
		{
			list.Add(ex.InnerException?.Message ?? ex.Message);
		}
		if (cloudDataMigrationConfigDto == null)
		{
			list.Add("Configuration file is empty or could not be parsed");
		}
		else
		{
			ValidateConfigSemantics(list, cloudDataMigrationConfigDto);
		}
		if (list.Count > 0)
		{
			string item = string.Join("", list.Select((string error) => "\n  - " + error));
			return Result<CloudDataMigrationConfigDto>.Failure("DMG0006", ("errors", item));
		}
		return Result<CloudDataMigrationConfigDto>.Success(cloudDataMigrationConfigDto);
	}

	private static void ValidateConfigSemantics(List<string> errors, CloudDataMigrationConfigDto config)
	{
		if (config.Tables == null || config.Tables.Length == 0)
		{
			errors.Add("The 'tables' array must contain at least one table configuration");
			return;
		}
		for (int i = 0; i < config.Tables.Length; i++)
		{
			ValidateTableConfig(errors, config, i);
		}
		ValidateColumnTypeMappings(errors, config.ColumnTypeMappings, "columnTypeMappings", allowSourceColumnName: false);
	}

	private static void ValidateTableConfig(List<string> errors, CloudDataMigrationConfigDto config, int tableIndex)
	{
		if (config.Tables != null)
		{
			TableMigrationConfigDto tableMigrationConfigDto = config.Tables[tableIndex];
			ValidateTableIdentifier(errors, tableMigrationConfigDto.Source, $"tables[{tableIndex}].source");
			ValidateTableIdentifier(errors, tableMigrationConfigDto.Target, $"tables[{tableIndex}].target");
			ValidateColumnTypeMappings(errors, tableMigrationConfigDto.ColumnTypeMappings, $"tables[{tableIndex}].columnTypeMappings", allowSourceColumnName: true);
			if (tableMigrationConfigDto.ColumnNamesToPartitionBy == null || tableMigrationConfigDto.ColumnNamesToPartitionBy.Length == 0)
			{
				errors.Add($"tables[{tableIndex}].columnNamesToPartitionBy is null or empty");
			}
			else if (tableMigrationConfigDto.ColumnNamesToPartitionBy.Length > 1)
			{
				errors.Add($"tables[{tableIndex}].columnNamesToPartitionBy must have exactly one value (multiple columns will be supported in the future)");
			}
		}
	}

	private static void ValidateTableIdentifier(List<string> errors, TableIdentifierDto? identifier, string path)
	{
		if (identifier == null)
		{
			errors.Add(path + " must be provided");
			return;
		}
		if (string.IsNullOrWhiteSpace(identifier.DatabaseName))
		{
			errors.Add(path + ".databaseName must not be blank");
		}
		if (string.IsNullOrWhiteSpace(identifier.SchemaName))
		{
			errors.Add(path + ".schemaName must not be blank");
		}
		if (string.IsNullOrWhiteSpace(identifier.TableName))
		{
			errors.Add(path + ".tableName must not be blank");
		}
	}

	private static void ValidateColumnTypeMappings(List<string> errors, ColumnTypeMappingDto[]? columnTypeMappings, string path, bool allowSourceColumnName)
	{
		if (columnTypeMappings == null)
		{
			return;
		}
		for (int i = 0; i < columnTypeMappings.Length; i++)
		{
			ColumnTypeMappingDto columnTypeMappingDto = columnTypeMappings[i];
			if (string.IsNullOrWhiteSpace(columnTypeMappingDto.TargetType))
			{
				errors.Add($"{path}[{i}] must have the 'targetType' property");
			}
			if (allowSourceColumnName)
			{
				bool num = string.IsNullOrWhiteSpace(columnTypeMappingDto.SourceColumnName) && string.IsNullOrWhiteSpace(columnTypeMappingDto.SourceType);
				bool flag = columnTypeMappingDto.SourceColumnName != null && columnTypeMappingDto.SourceType != null;
				if (num || flag)
				{
					errors.Add($"{path}[{i}] must have either the 'sourceColumnName' property or the 'sourceType' property (but not both)");
				}
				continue;
			}
			if (columnTypeMappingDto.SourceColumnName != null)
			{
				errors.Add($"{path}[{i}] must not have the 'sourceColumnName' property");
			}
			if (string.IsNullOrWhiteSpace(columnTypeMappingDto.SourceType))
			{
				errors.Add($"{path}[{i}] must have the 'sourceType' property");
			}
		}
	}

	protected override Task<Result> PrepareExecutionAsync(CloudDataMigrateCommandSettings settings)
	{
		watch = settings.Watch;
		return Task.FromResult(Result.Success());
	}

	protected override Result<CloudDataMigrationOptions> BuildOptions(CloudDataMigrateCommandSettings settings)
	{
		SourceDialect sourceDialect = base.ProjectMetadata.SourceDialect;
		Result result = ValidateConfigPath(settings.ConfigPath);
		if (!result.Ok)
		{
			Logger.LogError("Configuration error: {ErrorCode} - {Message}", result.Error.Code, result.Error.Message);
			return Result<CloudDataMigrationOptions>.Failure(result.Error);
		}
		Result result2 = ValidateComputePool(settings.ComputePool);
		if (!result2.Ok)
		{
			Logger.LogError("Configuration error: {ErrorCode} - {Message}", result2.Error.Code, result2.Error.Message);
			return Result<CloudDataMigrationOptions>.Failure(result2.Error);
		}
		Logger.LogInformation("Loading data migration configuration from: {ConfigPath}, compute pool: {ComputePool}", settings.ConfigPath, settings.ComputePool);
		Result<CloudDataMigrationConfigDto> result3 = ValidateConfigContent(File.ReadAllText(settings.ConfigPath));
		if (!result3.Ok)
		{
			Logger.LogError("Configuration error: {ErrorCode} - {Message}", result3.Error.Code, result3.Error.Message);
			return Result<CloudDataMigrationOptions>.Failure(result3.Error);
		}
		return Result<CloudDataMigrationOptions>.Success(new CloudDataMigrationOptions
		{
			CredentialsId = base.ResolvedSnowflakeConnectionId,
			ComputePool = settings.ComputePool,
			WorkflowConfiguration = result3.Data,
			SourcePlatform = sourceDialect,
			Warehouse = settings.Warehouse,
			Watch = false
		});
	}

	protected override bool IsRemoteJobCreated(JobState<CloudDataMigrationState> state)
	{
		return state.Data.WorkflowName != null;
	}

	protected override string GetRemoteJobId(JobState<CloudDataMigrationState> state)
	{
		return state.Data.WorkflowName ?? throw new InvalidOperationException("Workflow Name not found in state");
	}

	protected override CloudDataMigrationLoadingOptions CreateLoadingOptions(CloudDataMigrationOptions options, string remoteJobId)
	{
		return new CloudDataMigrationLoadingOptions
		{
			CredentialsId = options.CredentialsId,
			WorkflowName = remoteJobId
		};
	}

	protected override void OnJobInfoAvailable(string remoteJobId, CloudDataMigrationState initialState)
	{
		if (Writer is CloudDataMigrationWriter cloudDataMigrationWriter)
		{
			cloudDataMigrationWriter.WriteStatusHeader(remoteJobId);
		}
	}

	protected override async Task<JobResult<CloudDataMigrationState>> ExecuteWithProgressAsync(CloudDataMigrationOptions jobOptions)
	{
		JobResult<CloudDataMigrationState> result = null;
		IResultWriter<CloudDataMigrationOptions, CloudDataMigrationState> writer = Writer;
		if (writer is CloudDataMigrationWriter concreteWriter)
		{
			await concreteWriter.WriteLiveUpdates(async delegate(LiveDisplayContext ctx)
			{
				liveContext = ctx;
				result = await RunJobAsync(base.ProjectMetadata.ProjectId, jobOptions);
				liveContext = null;
			});
			if (result?.Data != null)
			{
				concreteWriter.WriteStatus(result.Data);
			}
		}
		else
		{
			result = await RunJobAsync(base.ProjectMetadata.ProjectId, jobOptions);
			Writer.WriteProgressStatus("Data Migration job is finished.");
		}
		return result;
	}

	protected override void ProcessStateChanged(JobState<CloudDataMigrationState> state)
	{
		CloudDataMigrationState data = state.Data;
		if (liveContext != null)
		{
			IRenderable target = CloudDataMigrationWriter.BuildPartitionProgressDisplay(data);
			liveContext.UpdateTarget(target);
		}
	}
}
