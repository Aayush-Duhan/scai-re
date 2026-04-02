using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Snowflake.DataMigrator.Core.Infrastructure;
using Snowflake.DataMigrator.Core.Infrastructure.Dtos;
using Snowflake.SnowConvert.Cli.Console.Writers;
using Snowflake.SnowConvert.Cli.Services.Connection;
using Snowflake.SnowConvert.Cli.Services.Selectors;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Core.Identifiers;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration.Models;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Snowflake.SnowConvert.Jobs.Services.Selectors.Models;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Cli.Commands.Data.LocalDataMigration;

public class LocalDataMigrationCommand : JobCommandBase<DataMigrationOptions, DataMigrationStateData, DataMigrationResult, LocalDataMigrationSettings>
{
	private readonly ITableSelectorResolver _tableSelectorResolver;

	private readonly IConnectionResolver _connectionResolver;

	private string? _sourceCredentialsId;

	private DbType? _sourceDbType;

	protected override SnowflakeConnectionRequirements SnowflakeRequirements
	{
		get
		{
			SnowflakeConnectionRequirements snowflakeConnectionRequirements = new SnowflakeConnectionRequirements();
			snowflakeConnectionRequirements.IsRequired = true;
			snowflakeConnectionRequirements.RequiredFieldsByAuthMethod = SnowflakeConnectionRequirements.BuildRequiredFieldsByAuthMethod(new global::_003C_003Ez__ReadOnlyArray<SnowflakeAuthMethod>(new SnowflakeAuthMethod[4]
			{
				SnowflakeAuthMethod.Standard,
				SnowflakeAuthMethod.ProgrammaticAccessToken,
				SnowflakeAuthMethod.KeyPair,
				SnowflakeAuthMethod.SingleSignOn
			}), new global::_003C_003Ez__ReadOnlyArray<SnowflakeCredentialField>(new SnowflakeCredentialField[4]
			{
				SnowflakeCredentialField.Account,
				SnowflakeCredentialField.Username,
				SnowflakeCredentialField.Warehouse,
				SnowflakeCredentialField.Database
			}), SnowflakeConnectionRequirements.DefaultAuthMethodFields());
			return snowflakeConnectionRequirements;
		}
	}

	public LocalDataMigrationCommand(IDataMigrationOrchestrator orchestrator, IResultWriter<DataMigrationOptions, DataMigrationResult> writer, ITableSelectorResolver tableSelectorResolver, IConnectionResolver connectionResolver, CommandDependencies dependencies)
		: base((IJobOrchestrator<DataMigrationOptions, DataMigrationResult, DataMigrationStateData>)orchestrator, writer, dependencies)
	{
		_tableSelectorResolver = tableSelectorResolver;
		_connectionResolver = connectionResolver;
	}

	protected override async Task<Result> PrepareExecutionAsync(LocalDataMigrationSettings settings)
	{
		SourceDialect? sourceDialect = base.ProjectMetadata?.SourceDialect;
		_sourceDbType = sourceDialect?.ToDbType();
		if (!_sourceDbType.HasValue || !DatabaseCapabilities.IsSourceDatabase(_sourceDbType.Value))
		{
			return Result.Failure("LDM0001", ("SourceLanguage", sourceDialect?.ToString() ?? "Unknown"), ("SupportedLanguages", DatabaseCapabilities.SourceDatabaseTypesDisplayString));
		}
		Result result = ValidatePlatformSpecificArgs(_sourceDbType.Value, settings);
		if (!result.Ok)
		{
			return result;
		}
		Result<string> result2 = await _connectionResolver.ResolveAndTestConnectionAsync(settings.SourceConnection, _sourceDbType.Value);
		if (!result2.Ok)
		{
			return Result.Failure(result2.Error);
		}
		_sourceCredentialsId = result2.Data;
		return Result.Success();
	}

	protected override Result<DataMigrationOptions> BuildOptions(LocalDataMigrationSettings settings)
	{
		if (string.IsNullOrEmpty(_sourceCredentialsId) || !_sourceDbType.HasValue)
		{
			return Result<DataMigrationOptions>.Failure("CNX0008", ("Connection Type", "Source"));
		}
		Result<IReadOnlyList<SelectorObject>> result = _tableSelectorResolver.ResolveTableSelectors(base.ProjectRoot, settings.Selector);
		if (!result.Ok)
		{
			return Result<DataMigrationOptions>.Failure(result.Error);
		}
		IReadOnlyList<SelectorObject> data = result.Data;
		if (data.Count == 0)
		{
			return Result<DataMigrationOptions>.Failure("LDM0004");
		}
		MigrationSettings migrationSettings = BuildMigrationSettings(_sourceDbType.Value, _sourceCredentialsId, base.ResolvedSnowflakeConnectionId, data, settings);
		return Result<DataMigrationOptions>.Success(new DataMigrationOptions
		{
			MigrationSettings = migrationSettings
		});
	}

	private static MigrationSettings BuildMigrationSettings(DbType sourceDbType, string sourceCredentialsId, string targetCredentialsId, IReadOnlyList<SelectorObject> tableSelectors, LocalDataMigrationSettings settings)
	{
		TableDto[] tables = tableSelectors.Select((SelectorObject s) => new TableDto(s.Source.Database, s.Source.Schema, s.Source.Name, s.Target.Database, s.Target.Schema, s.Target.Name)).ToArray();
		if (sourceDbType == DbType.Redshift)
		{
			return BuildRedshiftMigrationSettings(sourceCredentialsId, targetCredentialsId, tables, settings);
		}
		return BuildDefaultMigrationSettings(sourceDbType, sourceCredentialsId, targetCredentialsId, tables);
	}

	private static RedshiftMigrationSettings BuildRedshiftMigrationSettings(string sourceCredentialsId, string targetCredentialsId, TableDto[] tables, LocalDataMigrationSettings settings)
	{
		List<string> identifierParts = RedshiftIdentifiers.GetIdentifierParts(settings.StageFullyQualifiedName);
		return new RedshiftMigrationSettings
		{
			Platform = "redshift",
			SourceConnectionString = sourceCredentialsId,
			SnowflakeSettings = new SnowflakeSettingsDto
			{
				ConnectionString = targetCredentialsId,
				Stage = new SnowflakeStageDto(identifierParts[0], identifierParts[1], identifierParts[2])
			},
			Tables = (IReadOnlyCollection<TableDto>)(object)tables,
			Purge = false,
			Url = settings.BucketUri,
			IamRole = settings.IamRole
		};
	}

	private static MigrationSettings BuildDefaultMigrationSettings(DbType sourceDbType, string sourceCredentialsId, string targetCredentialsId, TableDto[] tables)
	{
		return new MigrationSettings
		{
			Platform = GetPlatformString(sourceDbType),
			SourceConnectionString = sourceCredentialsId,
			SnowflakeSettings = new SnowflakeSettingsDto
			{
				ConnectionString = targetCredentialsId
			},
			Tables = (IReadOnlyCollection<TableDto>)(object)tables,
			Purge = false
		};
	}

	private static string GetPlatformString(DbType dbType)
	{
		return dbType switch
		{
			DbType.Redshift => "redshift", 
			DbType.SqlServer => "sqlserver", 
			_ => dbType.ToString().ToLowerInvariant(), 
		};
	}

	private static Result ValidatePlatformSpecificArgs(DbType sourceDbType, LocalDataMigrationSettings settings)
	{
		return sourceDbType switch
		{
			DbType.Redshift => ValidateRedshiftArgs(settings), 
			DbType.SqlServer => Result.Success(), 
			_ => Result.Success(), 
		};
	}

	private static Result ValidateRedshiftArgs(LocalDataMigrationSettings settings)
	{
		if (string.IsNullOrWhiteSpace(settings.BucketUri))
		{
			return Result.Failure("LDM0002");
		}
		if (string.IsNullOrWhiteSpace(settings.StageFullyQualifiedName))
		{
			return Result.Failure("LDM0003");
		}
		List<string> identifierParts = RedshiftIdentifiers.GetIdentifierParts(settings.StageFullyQualifiedName);
		if (identifierParts.Count != 3 || identifierParts.Any(string.IsNullOrWhiteSpace))
		{
			return Result.Failure("LDM0006");
		}
		if (string.IsNullOrWhiteSpace(settings.IamRole))
		{
			return Result.Failure("LDM0007");
		}
		return Result.Success();
	}

	protected override void ProcessStateChanged(JobState<DataMigrationStateData> state)
	{
		int processedTables = state.Data.ProcessedTables;
		int totalTables = state.Data.TotalTables;
		double percentage = ((totalTables > 0) ? ((double)processedTables / (double)totalTables) : 0.0);
		string currentTable = state.Data.CurrentTable;
		string text = ((!string.IsNullOrEmpty(currentTable)) ? (" - " + currentTable) : string.Empty);
		UpdateProgress(percentage, state.Data.Phase switch
		{
			DataMigrationPhase.Initializing => "Initializing migration...", 
			DataMigrationPhase.Discovery => "Discovery: " + (state.Data.PreMigrationStatus ?? "discovering tables") + "...", 
			DataMigrationPhase.SchemaCreation => "Creating target schemas...", 
			DataMigrationPhase.DataTransfer => $"Migrating ({processedTables}/{totalTables}){text}", 
			DataMigrationPhase.Validation => "Validating migrated data...", 
			DataMigrationPhase.Finalization => "Finalizing migration...", 
			DataMigrationPhase.Completed => $"Migration completed ({processedTables}/{totalTables} tables)", 
			DataMigrationPhase.Failed => "Migration failed" + text, 
			_ => $"Migrating ({processedTables}/{totalTables}){text}", 
		});
	}
}
