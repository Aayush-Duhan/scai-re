using YamlDotNet.Serialization;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation.Config;

public class ValidationConfigurationSection
{
	[YamlMember(Alias = "schema_validation")]
	public bool SchemaValidation { get; set; } = true;

	[YamlMember(Alias = "metrics_validation")]
	public bool MetricsValidation { get; set; } = true;

	[YamlMember(Alias = "row_validation")]
	public bool RowValidation { get; set; }
}
