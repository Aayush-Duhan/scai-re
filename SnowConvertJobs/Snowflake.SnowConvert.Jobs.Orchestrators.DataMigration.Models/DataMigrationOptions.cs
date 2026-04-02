using Newtonsoft.Json;
using Snowflake.DataMigrator.Core.Infrastructure;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration.Models;

public class DataMigrationOptions
{
	[JsonProperty(PropertyName = "migrationSettings", Required = Required.Always)]
	[JsonConverter(typeof(MigrationSettingsConverter))]
	public required MigrationSettings MigrationSettings { get; set; }

	[JsonProperty(PropertyName = "timeoutMs")]
	public int? TimeoutMs { get; set; }

	[JsonProperty(PropertyName = "retryAttempts")]
	public int? RetryAttempts { get; set; }

	[JsonProperty(PropertyName = "batchSize")]
	public int? BatchSize { get; set; }

	[JsonProperty(PropertyName = "continueOnError")]
	public bool ContinueOnError { get; set; }

	[JsonProperty(PropertyName = "dryRun")]
	public bool DryRun { get; set; }

	[JsonProperty(PropertyName = "targetDatabase")]
	public string? TargetDatabase { get; set; }
}
