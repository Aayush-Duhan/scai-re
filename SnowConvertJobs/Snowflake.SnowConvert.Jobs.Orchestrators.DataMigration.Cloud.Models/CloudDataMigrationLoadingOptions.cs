using System;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration.Cloud.Models;

[Serializable]
public class CloudDataMigrationLoadingOptions
{
	[JsonProperty("credentialsId")]
	public required string CredentialsId { get; set; }

	[JsonProperty("workflowName")]
	public string? WorkflowName { get; set; }
}
