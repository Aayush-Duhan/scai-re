using System.Collections.Generic;

namespace Snowflake.SnowConvert.Cli.Services.Reports;

public class DataValidationConfigData
{
	public required string OutputDirectoryPath { get; init; }

	public required string SourcePlatform { get; init; }

	public required string TargetPlatform { get; init; }

	public int MaxThreads { get; init; }

	public IReadOnlyDictionary<string, string> DatabaseMappings { get; init; } = new Dictionary<string, string>();

	public IReadOnlyDictionary<string, string> SchemaMappings { get; init; } = new Dictionary<string, string>();

	public int TableCount { get; init; }
}
