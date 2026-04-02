using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Interfaces;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration.Models;

public class DataMigrationStateData : ICloneable<DataMigrationStateData>
{
	[JsonProperty("timestamp")]
	public DateTime Timestamp { get; set; } = DateTime.UtcNow;

	[JsonProperty("currentTable")]
	public string? CurrentTable { get; set; }

	[JsonProperty("totalTables")]
	public int TotalTables { get; set; }

	[JsonProperty("processedTables")]
	public int ProcessedTables { get; set; }

	[JsonProperty("failedTables")]
	public int FailedTables { get; set; }

	[JsonProperty("preMigrationStatus")]
	public string? PreMigrationStatus { get; set; }

	[JsonProperty("totalRows")]
	public long TotalRows { get; set; }

	[JsonProperty("rowsMigrated")]
	public long RowsMigrated { get; set; }

	[JsonProperty("phase")]
	public DataMigrationPhase Phase { get; set; }

	[JsonProperty("errorMessages")]
	public List<string> ErrorMessages { get; set; } = new List<string>();

	public DataMigrationStateData Clone()
	{
		return new DataMigrationStateData
		{
			Timestamp = Timestamp,
			CurrentTable = CurrentTable,
			TotalTables = TotalTables,
			ProcessedTables = ProcessedTables,
			TotalRows = TotalRows,
			RowsMigrated = RowsMigrated,
			FailedTables = FailedTables,
			PreMigrationStatus = PreMigrationStatus,
			Phase = Phase,
			ErrorMessages = ErrorMessages.ToList()
		};
	}
}
