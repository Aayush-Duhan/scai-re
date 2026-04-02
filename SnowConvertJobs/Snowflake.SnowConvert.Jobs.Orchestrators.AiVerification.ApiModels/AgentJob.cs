using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;
using Snowflake.SnowConvert.Databases.Snowflake.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.ApiModels;

[Serializable]
[ExcludeFromCodeCoverage]
public class AgentJob
{
	[JsonProperty(PropertyName = "job_id")]
	public required string JobId { get; set; }

	[JsonProperty(PropertyName = "stage")]
	public required SnowflakeIdentifier Stage { get; set; }

	[JsonProperty(PropertyName = "warehouse")]
	public required string Warehouse { get; set; }

	[JsonProperty(PropertyName = "source_dir")]
	public required string SourceDir { get; set; }

	[JsonProperty(PropertyName = "converted_dir")]
	public required string ConvertedDir { get; set; }

	[JsonProperty(PropertyName = "output_dir")]
	public required string OutputDir { get; set; }

	[JsonProperty(PropertyName = "job_options")]
	public required AgentJobOptions JobOptions { get; set; }

	[JsonProperty(PropertyName = "job_type")]
	public string? JobType { get; set; }

	[JsonProperty(PropertyName = "status")]
	public AgentJobStatus? Status { get; set; }

	[JsonProperty(PropertyName = "created_on")]
	public DateTime? CreatedOn { get; set; }

	[JsonProperty(PropertyName = "updated_on")]
	public DateTime? UpdatedOn { get; set; }

	[JsonProperty(PropertyName = "source_test_database")]
	public SourceTestDatabase? SourceTestDatabase { get; set; }
}
