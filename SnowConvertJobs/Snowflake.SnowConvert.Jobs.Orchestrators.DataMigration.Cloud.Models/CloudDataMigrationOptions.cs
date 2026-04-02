using System;
using Newtonsoft.Json;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Models.CloudDataMigration;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration.Cloud.Models;

[Serializable]
public class CloudDataMigrationOptions
{
	[JsonProperty(PropertyName = "credentialsId", Required = Required.Always)]
	public required string CredentialsId { get; set; }

	[JsonProperty(PropertyName = "computePool", Required = Required.Always)]
	public required string ComputePool { get; set; }

	[JsonProperty(PropertyName = "warehouse")]
	public required string? Warehouse { get; set; }

	public required SourceDialect SourcePlatform { get; set; }

	[JsonProperty(PropertyName = "workflowConfiguration", Required = Required.Always)]
	public required CloudDataMigrationConfigDto WorkflowConfiguration { get; set; }

	[JsonProperty(PropertyName = "watch")]
	public bool Watch { get; set; }
}
