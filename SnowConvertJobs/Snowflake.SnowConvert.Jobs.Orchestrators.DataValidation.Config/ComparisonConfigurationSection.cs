using YamlDotNet.Serialization;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation.Config;

public class ComparisonConfigurationSection
{
	private const float DefaultTolerance = 0.01f;

	[YamlMember(Alias = "tolerance")]
	public float Tolerance { get; set; } = 0.01f;
}
