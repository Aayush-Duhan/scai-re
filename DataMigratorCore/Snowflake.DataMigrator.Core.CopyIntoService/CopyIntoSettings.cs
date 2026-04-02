using System.Collections.Generic;
using Snowflake.DataMigrator.Core.Infrastructure;

namespace Snowflake.DataMigrator.Core.CopyIntoService;

public class CopyIntoSettings
{
	public required TableMetadata TableMetadata { get; init; }

	public required string StagePath { get; init; }

	public bool Purge { get; init; }

	public string MatchByColumnName { get; init; } = "CASE_INSENSITIVE";

	public Dictionary<string, object>? FileFormatOptions { get; init; }
}
