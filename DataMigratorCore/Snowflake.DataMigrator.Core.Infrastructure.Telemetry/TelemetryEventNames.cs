namespace Snowflake.DataMigrator.Core.Infrastructure.Telemetry;

public static class TelemetryEventNames
{
	public static string PreMigrationStarted => "Data Pre-Migration Started";

	public static string PreMigrationValidation => "Data Pre-Migration Validation";

	public static string PreMigrationCompleted => "Data Pre-Migration Completed";

	public static string PreMigrationFailed => "Data Pre-Migration Failed";

	public static string MigrationStarted => "Data Migration Started";

	public static string MigrationCompleted => "Data Migration Completed";

	public static string MigrationCancelled => "Data Migration Cancelled";

	public static string MigrationCriticalError => "Data Migration Critical Error";

	public static string MigrationTableEvent => "Data Migration Table Event";

	public static string CopyInto => "Data Migration Copy Into";

	public static string CopyIntoFail => "Data Migration Copy Into Fail";

	public static string TableDataExtraction => "Data Migration Table Extraction";

	public static string CopyIntoSkipped => "Data Migration Copy Into Skipped";

	public static string TableAnalysis => "Data Migration Table Analysis";
}
