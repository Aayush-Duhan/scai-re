using System.Diagnostics.CodeAnalysis;
using YamlDotNet.Serialization;

namespace Snowflake.SnowConvert.Jobs.Services.Selectors.Models;

[ExcludeFromCodeCoverage]
public class ObjectLocation
{
	[YamlMember(Alias = "database")]
	public string Database { get; set; } = string.Empty;

	[YamlMember(Alias = "schema")]
	public string Schema { get; set; } = string.Empty;

	[YamlMember(Alias = "name")]
	public string Name { get; set; } = string.Empty;
}
