using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Snowflake.DataMigrator.Core.Infrastructure.Telemetry;

public interface IDataMigrationTelemetryService
{
	bool IsTelemetryEnabled { get; set; }

	void TrackMigrationStarted(MigrationSessionMetadata migrationMetadata);

	void TrackMigrationCompleted(MigrationSessionMetadata migrationMetadata, TimeSpan elapsedTime, bool isSuccessful);

	void TrackTableMigrationEvent(string eventType, Dictionary<string, string>? metadata = null);

	void TrackPreMigrationValidation(string validationType, bool isSuccessful, Dictionary<string, string>? metadata = null);

	void TrackException(Exception exception, string context);

	void TrackCustomEvent(string eventName, Dictionary<string, string> attributes);

	Task FlushAsync();
}
