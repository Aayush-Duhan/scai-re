using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json.Serialization;

namespace Snowflake.AiVerification.Models.Contracts;

[ExcludeFromCodeCoverage]
public class FixedSpec : IValidatableObject
{
	[JsonPropertyName("object")]
	public string Object { get; set; }

	[JsonConstructor]
	public FixedSpec(string @object)
	{
		Object = @object;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("class FixedSpec {\n");
		stringBuilder.Append("  Object: ").Append(Object).Append("\n");
		stringBuilder.Append("}\n");
		return stringBuilder.ToString();
	}

	IEnumerable<ValidationResult> IValidatableObject.Validate(ValidationContext validationContext)
	{
		yield break;
	}
}
