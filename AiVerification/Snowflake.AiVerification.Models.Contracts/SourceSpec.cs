using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json.Serialization;

namespace Snowflake.AiVerification.Models.Contracts;

[ExcludeFromCodeCoverage]
public class SourceSpec : IValidatableObject
{
	[JsonPropertyName("file_path")]
	public string FilePath { get; set; }

	[JsonPropertyName("dependencies")]
	public List<string> Dependencies { get; set; }

	[JsonPropertyName("object")]
	public string Object { get; set; }

	[JsonConstructor]
	public SourceSpec(string filePath, List<string> dependencies, string @object)
	{
		FilePath = filePath;
		Dependencies = dependencies;
		Object = @object;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("class SourceSpec {\n");
		stringBuilder.Append("  FilePath: ").Append(FilePath).Append("\n");
		stringBuilder.Append("  Dependencies: ").Append(Dependencies).Append("\n");
		stringBuilder.Append("  Object: ").Append(Object).Append("\n");
		stringBuilder.Append("}\n");
		return stringBuilder.ToString();
	}

	IEnumerable<ValidationResult> IValidatableObject.Validate(ValidationContext validationContext)
	{
		yield break;
	}
}
