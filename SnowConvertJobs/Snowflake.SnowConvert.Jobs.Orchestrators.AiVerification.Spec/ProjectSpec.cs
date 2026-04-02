using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using YamlDotNet.Serialization;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Spec;

[YamlSerializable]
[ExcludeFromCodeCoverage]
public class ProjectSpec
{
	[YamlMember(Alias = "custom_instructions")]
	public List<string>? CustomInstructions { get; set; }

	[YamlMember(Alias = "exclude")]
	public string? Exclude { get; set; }

	[YamlMember(Alias = "extra_target_prerequisites")]
	public string? ExtraTargetPrerequisites { get; set; }

	[YamlMember(Alias = "path_replacements")]
	public Dictionary<string, string>? PathReplacements { get; set; }

	[YamlMember(Alias = "verified_objects")]
	public List<string>? VerifiedObjects { get; set; }
}
