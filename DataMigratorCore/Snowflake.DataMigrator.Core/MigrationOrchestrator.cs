using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.Infrastructure;
using Snowflake.DataMigrator.Core.Infrastructure.Telemetry;
using Snowflake.DataMigrator.Core.Migrators;
using Snowflake.DataMigrator.Core.PreMigration;

namespace Snowflake.DataMigrator.Core;

public class MigrationOrchestrator(ILogger<MigrationOrchestrator> logger, ISourceMigrator migrator, IPreMigrationService _preMigrationService, IDataMigrationTelemetryService dataMigrationTelemetryService) : IMigrationOrchestrator
{
	public async Task ExecuteAsync(MigrationSettings settings)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		MigrationSessionMetadata migrationMetadata = null;
		bool isSuccessful = false;
		try
		{
			string text = settings.TelemetrySettings?.SessionId ?? Guid.NewGuid().ToString();
			migrationMetadata = new MigrationSessionMetadata(settings, text);
			dataMigrationTelemetryService.TrackMigrationStarted(migrationMetadata);
			logger.LogInformation("Starting migration for " + settings.Platform + " with session " + text);
			if (await ExecutePreMigration(settings))
			{
				await migrator.MigrateAsync();
				isSuccessful = true;
				logger.LogInformation("Migration completed successfully.");
			}
		}
		catch (Exception exception)
		{
			isSuccessful = false;
			logger.LogError(exception, "Migration failed");
			dataMigrationTelemetryService.TrackException(exception, "MigrationOrchestrator.ExecuteAsync");
			throw;
		}
		finally
		{
			stopwatch.Stop();
			if (migrationMetadata != null)
			{
				dataMigrationTelemetryService.TrackMigrationCompleted(migrationMetadata, stopwatch.Elapsed, isSuccessful);
			}
			logger.LogInformation($"Migration session completed in {stopwatch.Elapsed}");
		}
	}

	private async Task<bool> ExecutePreMigration(MigrationSettings settings)
	{
		logger.LogInformation("Starting pre-migration process");
		dataMigrationTelemetryService.TrackCustomEvent(TelemetryEventNames.PreMigrationStarted, new Dictionary<string, string>
		{
			["Platform"] = settings.Platform,
			["TableCount"] = settings.Tables.Count.ToString()
		});
		if (!(await _preMigrationService.RunHandlersAsync()))
		{
			logger.LogWarning("The preprocess of the migration did not pass. Check errors and try again.");
			dataMigrationTelemetryService.TrackCustomEvent(TelemetryEventNames.PreMigrationFailed, new Dictionary<string, string>
			{
				["Platform"] = settings.Platform,
				["Reason"] = "Pre-migration handlers did not pass"
			});
			return false;
		}
		dataMigrationTelemetryService.TrackCustomEvent(TelemetryEventNames.PreMigrationCompleted, new Dictionary<string, string> { ["Platform"] = settings.Platform });
		logger.LogInformation("Data pre-migration process completed");
		return true;
	}
}
