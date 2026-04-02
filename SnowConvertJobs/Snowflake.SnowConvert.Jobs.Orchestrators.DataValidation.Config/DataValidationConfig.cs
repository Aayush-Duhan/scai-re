using System.Collections.Generic;
using YamlDotNet.Serialization;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation.Config;

public class DataValidationConfig
{
	private const string DefaultTargetPlatform = "Snowflake";

	[YamlMember(Alias = "source_platform")]
	public required string SourcePlatform { get; set; }

	[YamlMember(Alias = "target_platform")]
	public string TargetPlatform { get; set; } = "Snowflake";

	[YamlMember(Alias = "output_directory_path")]
	public required string OutputDirectoryPath { get; set; }

	[YamlMember(Alias = "max_threads")]
	public int MaxThreads { get; set; } = 1;

	[YamlMember(Alias = "validation_configuration")]
	public ValidationConfigurationSection ValidationConfiguration { get; set; } = new ValidationConfigurationSection();

	[YamlMember(Alias = "comparison_configuration")]
	public ComparisonConfigurationSection ComparisonConfiguration { get; set; } = new ComparisonConfigurationSection();

	[YamlMember(Alias = "tables")]
	public required TableConfigItem[] Tables { get; set; }

	[YamlMember(Alias = "database_mappings")]
	public required Dictionary<string, string> DatabaseMappings { get; set; }

	[YamlMember(Alias = "schema_mappings")]
	public required Dictionary<string, string> SchemaMappings { get; set; }
}
