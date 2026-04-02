using System.Collections.Generic;
using Newtonsoft.Json;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration.Models;

public class DataMigrationResult : JobExecutionResultBase
{
	[JsonProperty(PropertyName = "totalRowsMigrated")]
	public long TotalRowsMigrated { get; set; }

	[JsonProperty(PropertyName = "totalDataSizeBytes")]
	public long TotalDataSizeBytes { get; set; }

	[JsonProperty(PropertyName = "tableResults")]
	public List<TableMigrationResult> TableResults { get; set; } = new List<TableMigrationResult>();

	[JsonProperty(PropertyName = "warnings")]
	public List<string> Warnings { get; set; } = new List<string>();
}
