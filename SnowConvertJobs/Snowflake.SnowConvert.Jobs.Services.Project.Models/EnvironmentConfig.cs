using System.Diagnostics.CodeAnalysis;
using YamlDotNet.Serialization;

namespace Snowflake.SnowConvert.Jobs.Services.Project.Models;

[ExcludeFromCodeCoverage]
public class EnvironmentConfig
{
	[YamlMember(Alias = "description", DefaultValuesHandling = DefaultValuesHandling.OmitNull)]
	public string? Description { get; set; }

	[YamlMember(Alias = "snowflake_database", DefaultValuesHandling = DefaultValuesHandling.OmitNull)]
	public string? SnowflakeDatabase { get; set; }

	[YamlMember(Alias = "snowflake_schema", DefaultValuesHandling = DefaultValuesHandling.OmitNull)]
	public string? SnowflakeSchema { get; set; }
}
