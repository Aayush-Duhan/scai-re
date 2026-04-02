using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Mobilize.Common.TelemetryMonitor.Interfaces;
using Snowflake.DataMigrator.Core;
using Snowflake.DataMigrator.Core.Infrastructure;
using Snowflake.DataMigrator.Core.Infrastructure.Dtos;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration.Models;
using Snowflake.SnowConvert.Jobs.Services.Credentials;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration;

public class DataMigrationOrchestrator : JobOrchestratorBase<DataMigrationOptions, DataMigrationResult, DataMigrationStateData>, IDataMigrationOrchestrator, IJobOrchestrator<DataMigrationOptions, DataMigrationResult, DataMigrationStateData>
{
	private const string CompletedDataMigration = "CompleteDataMigration";

	private const string InitializedDataMigration = "InitializeDataMigration";

	public override string JobType => "Data Migration";

	public DataMigrationOrchestrator(IJobManager<DataMigrationResult, DataMigrationStateData> jobManager, ICredentialsManager credentialsManager, ITelemetryService telemetryService, ILogger<DataMigrationOrchestrator>? logger = null)
		: base(jobManager, credentialsManager, telemetryService, (ILogger<JobOrchestratorBase<DataMigrationOptions, DataMigrationResult, DataMigrationStateData>>?)logger)
	{
	}

	private async Task<MigrationSettings> TranslateCredentialsToConnectionStringsAsync(MigrationSettings settings, string? targetDatabase = null)
	{
		string translatedSourceConnectionString = settings.SourceConnectionString;
		string translatedSnowflakeConnectionString = settings.SnowflakeSettings?.ConnectionString;
		if (!string.IsNullOrEmpty(settings.SourceConnectionString))
		{
			DbType sourceDbTypeFromPlatform = GetSourceDbTypeFromPlatform(settings.Platform);
			QualifiedCredentialsId qualifiedId = new QualifiedCredentialsId
			{
				DbType = sourceDbTypeFromPlatform,
				Id = settings.SourceConnectionString
			};
			string text = await CredentialsManager.LoadConnectionStringAsync(qualifiedId);
			if (string.IsNullOrEmpty(text))
			{
				throw new InvalidOperationException("Could not load source connection string for credentials ID: " + settings.SourceConnectionString);
			}
			translatedSourceConnectionString = text;
		}
		if (!string.IsNullOrEmpty(settings.SnowflakeSettings?.ConnectionString))
		{
			QualifiedCredentialsId qualifiedId2 = new QualifiedCredentialsId
			{
				DbType = DbType.Snowflake,
				Id = settings.SnowflakeSettings.ConnectionString
			};
			string text2 = await CredentialsManager.LoadConnectionStringAsync(qualifiedId2);
			if (string.IsNullOrEmpty(text2))
			{
				throw new InvalidOperationException("Could not load Snowflake connection string for credentials ID: " + settings.SnowflakeSettings.ConnectionString);
			}
			if (!string.IsNullOrEmpty(targetDatabase))
			{
				text2 = AddOrUpdateDatabaseInConnectionString(text2, targetDatabase);
			}
			translatedSnowflakeConnectionString = text2;
		}
		if (string.IsNullOrEmpty(translatedSourceConnectionString) || string.IsNullOrEmpty(translatedSnowflakeConnectionString))
		{
			throw new InvalidOperationException("Could not load source or Snowflake connection string");
		}
		if (settings is RedshiftMigrationSettings redshiftMigrationSettings)
		{
			return new RedshiftMigrationSettings
			{
				Platform = redshiftMigrationSettings.Platform,
				SourceConnectionString = translatedSourceConnectionString,
				SnowflakeSettings = new SnowflakeSettingsDto
				{
					ConnectionString = translatedSnowflakeConnectionString,
					Stage = redshiftMigrationSettings.SnowflakeSettings?.Stage
				},
				Tables = redshiftMigrationSettings.Tables,
				Purge = redshiftMigrationSettings.Purge,
				Url = redshiftMigrationSettings.Url,
				IamRole = redshiftMigrationSettings.IamRole
			};
		}
		MigrationSettings result = new MigrationSettings
		{
			Platform = settings.Platform,
			SourceConnectionString = translatedSourceConnectionString,
			SnowflakeSettings = new SnowflakeSettingsDto
			{
				ConnectionString = translatedSnowflakeConnectionString,
				Stage = settings.SnowflakeSettings?.Stage
			},
			Tables = settings.Tables,
			Purge = settings.Purge
		};
		TelemetryService.CommonTags["Platform"] = settings.Platform;
		return result;
	}

	private static DbType GetSourceDbTypeFromPlatform(string platform)
	{
		string text = platform.ToLowerInvariant();
		if (!(text == "sqlserver"))
		{
			if (text == "redshift")
			{
				return DbType.Redshift;
			}
			throw new NotSupportedException("Unsupported migration platform: " + platform);
		}
		return DbType.SqlServer;
	}

	protected virtual IMigrationOrchestrator CreateDataMigrationOrchestrator(MigrationSettings settings, PreMigrationProgressReporter preMigrationProgressReporter, DataMigrationProgressReporter progressReporter, ITelemetryService telemetryService)
	{
		return MigrationServiceProvider.ConfigureServices(settings, preMigrationProgressReporter, progressReporter, telemetryService).GetRequiredService<IMigrationOrchestrator>();
	}

	protected override async Task<DataMigrationResult> StartJobAsync(DataMigrationOptions options, JobContext<DataMigrationStateData> jobContext)
	{
		try
		{
			DataMigrationResult result = InitializeMigrationResult(options.MigrationSettings.Tables.Count);
			jobContext.ReportProgress(delegate(JobState<DataMigrationStateData> jobState)
			{
				JobState<DataMigrationStateData> jobState2 = jobState.Clone();
				jobState2.Data.Phase = DataMigrationPhase.Initializing;
				jobState2.Data.TotalTables = options.MigrationSettings.Tables.Count;
				jobState2.Data.Timestamp = DateTime.UtcNow;
				Logger.LogInformation("Data migration phase: {Phase} - {Operation}", jobState2.Data.Phase, "Initializing data migration");
				TelemetryService.TrackEvent("InitializeDataMigration", jobState.Data, jobContext.JobTags);
				return jobState2;
			});
			MigrationSettings settings = await TranslateCredentialsToConnectionStringsAsync(options.MigrationSettings, options.TargetDatabase);
			DbType sourceDbTypeFromPlatform = GetSourceDbTypeFromPlatform(options.MigrationSettings.Platform);
			PreMigrationProgressReporter preMigrationProgressReporter = new PreMigrationProgressReporter(jobContext);
			DataMigrationProgressReporter progressReporter = new DataMigrationProgressReporter(jobContext, result, sourceDbTypeFromPlatform);
			await CreateDataMigrationOrchestrator(settings, preMigrationProgressReporter, progressReporter, TelemetryService).ExecuteAsync(settings);
			FinalizeMigrationResult(result);
			jobContext.ReportProgress(delegate(JobState<DataMigrationStateData> jobState)
			{
				JobState<DataMigrationStateData> jobState2 = jobState.Clone();
				jobState2.Data.Phase = DataMigrationPhase.Completed;
				jobState2.Data.Timestamp = DateTime.UtcNow;
				jobState2.Data.TotalTables = options.MigrationSettings.Tables.Count;
				jobState2.Data.RowsMigrated = result.TotalRowsMigrated;
				jobState2.Data.ProcessedTables = result.TableResults.Count((TableMigrationResult t) => t.Migrated);
				Logger.LogInformation("Data migration phase: {Phase} - {Operation}", jobState2.Data.Phase, "Data migration completed successfully");
				TelemetryService.TrackEvent("CompleteDataMigration", jobState.Data, jobContext.JobTags);
				return jobState2;
			});
			return result;
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			Exception ex3 = ex2;
			Logger.LogError(ex3, "Data migration failed: {ErrorMessage}", ex3.Message);
			jobContext.ReportProgress(delegate(JobState<DataMigrationStateData> jobState)
			{
				JobState<DataMigrationStateData> jobState2 = jobState.Clone();
				jobState2.Data.Phase = DataMigrationPhase.Failed;
				jobState2.Data.ErrorMessages.Add(ex3.Message);
				jobState2.Data.Timestamp = DateTime.UtcNow;
				jobState2.Data.TotalTables = options.MigrationSettings.Tables.Count;
				jobState2.Data.RowsMigrated = 0L;
				jobState2.Data.ProcessedTables = 0;
				Logger.LogInformation("Data migration phase: {Phase} - {Operation}", jobState2.Data.Phase, "Migration failed: " + ex3.Message);
				TelemetryService.TrackException(ex3, jobState2.Data, jobContext.JobTags);
				return jobState2;
			});
			jobContext.ReportFailure(ex3.Message);
			throw;
		}
	}

	protected override void OnInitializeTelemetryServiceTags(string migrationProjectId, JobContext<DataMigrationStateData> jobContext, DataMigrationOptions options)
	{
		TelemetryService.CommonTags["platform"] = options.MigrationSettings.Platform;
	}

	protected override object GetTelemetryJobCompletedStatePayload(DataMigrationResult result)
	{
		return new
		{
			TotalRowsMigrated = result.TotalRowsMigrated,
			TotalDataSizeBytes = result.TotalDataSizeBytes,
			Errors = result.Errors,
			Warning = result.Warnings.Count,
			Status = result.Status
		};
	}

	public override DataMigrationStateData CreateInitialState(DataMigrationOptions options)
	{
		return new DataMigrationStateData
		{
			Phase = DataMigrationPhase.Initializing,
			Timestamp = DateTime.UtcNow,
			TotalTables = options.MigrationSettings.Tables.Count,
			ProcessedTables = 0
		};
	}

	private static DataMigrationResult InitializeMigrationResult(int tableCount)
	{
		return new DataMigrationResult
		{
			StartTime = DateTime.UtcNow,
			Units = tableCount,
			Errors = 0,
			Status = JobStatus.InProgress,
			TotalRowsMigrated = 0L,
			TotalDataSizeBytes = 0L
		};
	}

	private static void FinalizeMigrationResult(DataMigrationResult result)
	{
		result.EndTime = DateTime.UtcNow;
		result.Status = JobStatus.Finished;
		result.TotalRowsMigrated = result.TableResults.Sum((TableMigrationResult t) => t.RowsMigrated);
		result.TotalDataSizeBytes = result.TableResults.Sum((TableMigrationResult t) => t.DataSizeBytes);
		result.Errors = result.TableResults.Count((TableMigrationResult t) => !t.Migrated);
	}

	private static string AddOrUpdateDatabaseInConnectionString(string connectionString, string database)
	{
		string[] array = connectionString.Split(';', StringSplitOptions.RemoveEmptyEntries);
		List<string> list = new List<string>();
		bool flag = false;
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] array3 = text.Split('=', 2);
			if (array3.Length == 2 && array3[0].Trim().Equals("database", StringComparison.OrdinalIgnoreCase))
			{
				list.Add("database=" + database);
				flag = true;
			}
			else
			{
				list.Add(text);
			}
		}
		if (!flag)
		{
			list.Add("database=" + database);
		}
		return string.Join(";", list) + ";";
	}
}
