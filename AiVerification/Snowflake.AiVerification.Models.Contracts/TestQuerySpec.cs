using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json.Serialization;

namespace Snowflake.AiVerification.Models.Contracts;

[ExcludeFromCodeCoverage]
public class TestQuerySpec : IValidatableObject
{
	[JsonPropertyName("inserts")]
	public string Inserts { get; set; }

	[JsonIgnore]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public Option<string?> CallsOption { get; private set; }

	[JsonPropertyName("calls")]
	public string? Calls
	{
		get
		{
			return CallsOption;
		}
		set
		{
			CallsOption = new Option<string>(value);
		}
	}

	[JsonConstructor]
	public TestQuerySpec(string inserts, Option<string?> calls = default(Option<string?>))
	{
		Inserts = inserts;
		CallsOption = calls;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("class TestQuerySpec {\n");
		stringBuilder.Append("  Inserts: ").Append(Inserts).Append("\n");
		stringBuilder.Append("  Calls: ").Append(Calls).Append("\n");
		stringBuilder.Append("}\n");
		return stringBuilder.ToString();
	}

	IEnumerable<ValidationResult> IValidatableObject.Validate(ValidationContext validationContext)
	{
		yield break;
	}
}
