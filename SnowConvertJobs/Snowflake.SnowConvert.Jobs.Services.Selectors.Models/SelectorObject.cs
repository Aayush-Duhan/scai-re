using System.Diagnostics.CodeAnalysis;
using YamlDotNet.Serialization;

namespace Snowflake.SnowConvert.Jobs.Services.Selectors.Models;

[ExcludeFromCodeCoverage]
public class SelectorObject
{
	[YamlMember(Alias = "code_unit_id")]
	public string CodeUnitId { get; set; } = string.Empty;

	[YamlMember(Alias = "type")]
	public string Type { get; set; } = string.Empty;

	[YamlMember(Alias = "source")]
	public ObjectLocation Source { get; set; } = new ObjectLocation();

	[YamlMember(Alias = "target")]
	public ObjectLocation Target { get; set; } = new ObjectLocation();
}
