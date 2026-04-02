using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json.Serialization;

namespace Snowflake.AiVerification.Models.Contracts;

[ExcludeFromCodeCoverage]
public class ExecutionRun : IValidatableObject
{
	[JsonIgnore]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public Option<List<StatementResult>?> DependenciesOption { get; private set; }

	[JsonPropertyName("dependencies")]
	public List<StatementResult>? Dependencies
	{
		get
		{
			return DependenciesOption;
		}
		set
		{
			DependenciesOption = new Option<List<StatementResult>>(value);
		}
	}

	[JsonIgnore]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public Option<List<StatementResult>?> ObjectOption { get; private set; }

	[JsonPropertyName("object")]
	public List<StatementResult>? Object
	{
		get
		{
			return ObjectOption;
		}
		set
		{
			ObjectOption = new Option<List<StatementResult>>(value);
		}
	}

	[JsonIgnore]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public Option<List<StatementResult>?> InsertsOption { get; private set; }

	[JsonPropertyName("inserts")]
	public List<StatementResult>? Inserts
	{
		get
		{
			return InsertsOption;
		}
		set
		{
			InsertsOption = new Option<List<StatementResult>>(value);
		}
	}

	[JsonIgnore]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public Option<List<StatementResult>?> CallsOption { get; private set; }

	[JsonPropertyName("calls")]
	public List<StatementResult>? Calls
	{
		get
		{
			return CallsOption;
		}
		set
		{
			CallsOption = new Option<List<StatementResult>>(value);
		}
	}

	[JsonConstructor]
	public ExecutionRun(Option<List<StatementResult>?> dependencies = default(Option<List<StatementResult>?>), Option<List<StatementResult>?> @object = default(Option<List<StatementResult>?>), Option<List<StatementResult>?> inserts = default(Option<List<StatementResult>?>), Option<List<StatementResult>?> calls = default(Option<List<StatementResult>?>))
	{
		DependenciesOption = dependencies;
		ObjectOption = @object;
		InsertsOption = inserts;
		CallsOption = calls;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("class ExecutionRun {\n");
		stringBuilder.Append("  Dependencies: ").Append(Dependencies).Append("\n");
		stringBuilder.Append("  Object: ").Append(Object).Append("\n");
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
