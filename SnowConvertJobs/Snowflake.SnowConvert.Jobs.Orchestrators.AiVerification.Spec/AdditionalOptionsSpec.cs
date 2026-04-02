using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using YamlDotNet.Serialization;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Spec;

[YamlSerializable]
[ExcludeFromCodeCoverage]
public class AdditionalOptionsSpec
{
	[YamlMember(Alias = "n_tests")]
	public int? NumTests { get; set; }

	[YamlMember(Alias = "project.custom_instructions")]
	public List<string>? CustomInstructions { get; set; }
}
