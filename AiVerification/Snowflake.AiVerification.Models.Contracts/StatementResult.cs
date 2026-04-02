using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json.Serialization;

namespace Snowflake.AiVerification.Models.Contracts;

[ExcludeFromCodeCoverage]
public class StatementResult : IValidatableObject
{
	[JsonPropertyName("statement")]
	public string Statement { get; set; }

	[JsonIgnore]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public Option<string?> OutputOption { get; private set; }

	[JsonPropertyName("output")]
	public string? Output
	{
		get
		{
			return OutputOption;
		}
		set
		{
			OutputOption = new Option<string>(value);
		}
	}

	[JsonIgnore]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public Option<string?> ErrorOption { get; private set; }

	[JsonPropertyName("error")]
	public string? Error
	{
		get
		{
			return ErrorOption;
		}
		set
		{
			ErrorOption = new Option<string>(value);
		}
	}

	[JsonConstructor]
	public StatementResult(string statement, Option<string?> output = default(Option<string?>), Option<string?> error = default(Option<string?>))
	{
		Statement = statement;
		OutputOption = output;
		ErrorOption = error;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("class StatementResult {\n");
		stringBuilder.Append("  Statement: ").Append(Statement).Append("\n");
		stringBuilder.Append("  Output: ").Append(Output).Append("\n");
		stringBuilder.Append("  Error: ").Append(Error).Append("\n");
		stringBuilder.Append("}\n");
		return stringBuilder.ToString();
	}

	IEnumerable<ValidationResult> IValidatableObject.Validate(ValidationContext validationContext)
	{
		yield break;
	}
}
