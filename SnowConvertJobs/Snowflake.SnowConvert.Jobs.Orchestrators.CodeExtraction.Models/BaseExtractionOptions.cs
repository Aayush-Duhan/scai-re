using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.CodeExtraction.Models;

[ExcludeFromCodeCoverage]
public class BaseExtractionOptions
{
	[JsonProperty(PropertyName = "credentialsId", Required = Required.Always)]
	public required string CredentialsId { get; set; }

	[JsonProperty(PropertyName = "databaseType", Required = Required.Always)]
	public required DbType DatabaseType { get; set; }

	[JsonProperty(PropertyName = "timeoutMs")]
	public int? TimeoutMs { get; set; }

	[JsonProperty(PropertyName = "retryAttempts")]
	public int? RetryAttempts { get; set; }

	[JsonProperty(PropertyName = "types")]
	public TopLevelObjectType[]? ObjectTypes { get; set; }

	[JsonProperty(PropertyName = "databaseFilters")]
	public List<string>? DatabaseFilters { get; set; }

	[JsonProperty(PropertyName = "schemaFilters")]
	public List<string>? SchemaFilters { get; set; }
}
