using System.Collections.Generic;
using YamlDotNet.Serialization;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation.Config;

public class TableConfigItem
{
	[YamlMember(Alias = "fully_qualified_name")]
	public required string FullyQualifiedName { get; set; }

	[YamlMember(Alias = "target_name")]
	public required string TargetName { get; set; }

	[YamlMember(Alias = "use_column_selection_as_exclude_list")]
	public bool UseColumnSelectionAsExcludeList { get; set; }

	[YamlMember(Alias = "column_selection_list")]
	public List<string> ColumnSelectionList { get; set; } = new List<string>();
}
