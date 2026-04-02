using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using YamlDotNet.Serialization;

namespace Snowflake.SnowConvert.Jobs.Services.Selectors.Models;

[ExcludeFromCodeCoverage]
public class ObjectSelectorFile
{
	[YamlMember(Alias = "schema_version")]
	public int SchemaVersion { get; set; } = 1;

	[YamlMember(Alias = "generated_at_utc")]
	public DateTime GeneratedAtUtc { get; set; }

	[YamlMember(Alias = "source_report")]
	public string SourceReport { get; set; } = string.Empty;

	[YamlMember(Alias = "objects")]
	public List<SelectorObject> Objects { get; set; } = new List<SelectorObject>();
}
