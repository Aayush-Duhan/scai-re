using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json.Serialization;

namespace Snowflake.AiVerification.Models.Contracts;

[ExcludeFromCodeCoverage]
public class CodeUnitConversionReport : IValidatableObject
{
	[JsonPropertyName("outcome")]
	public Outcome Outcome { get; set; }

	[JsonPropertyName("id")]
	public string Id { get; set; }

	[JsonPropertyName("source")]
	public SourceSpec Source { get; set; }

	[JsonPropertyName("converted")]
	public ConvertedSpec Converted { get; set; }

	[JsonIgnore]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public Option<string?> CodeUnitTypeOption { get; private set; }

	[JsonPropertyName("code_unit_type")]
	public string? CodeUnitType
	{
		get
		{
			return CodeUnitTypeOption;
		}
		set
		{
			CodeUnitTypeOption = new Option<string>(value);
		}
	}

	[JsonIgnore]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public Option<FixedSpec?> FixedOption { get; private set; }

	[JsonPropertyName("fixed")]
	public FixedSpec? Fixed
	{
		get
		{
			return FixedOption;
		}
		set
		{
			FixedOption = new Option<FixedSpec>(value);
		}
	}

	[JsonIgnore]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public Option<int?> NumLlmInvokesOption { get; private set; }

	[JsonPropertyName("num_llm_invokes")]
	public int? NumLlmInvokes
	{
		get
		{
			return NumLlmInvokesOption;
		}
		set
		{
			NumLlmInvokesOption = new Option<int?>(value);
		}
	}

	[JsonIgnore]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public Option<string?> CommentOption { get; private set; }

	[JsonPropertyName("comment")]
	public string? Comment
	{
		get
		{
			return CommentOption;
		}
		set
		{
			CommentOption = new Option<string>(value);
		}
	}

	[JsonIgnore]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public Option<ExecutionRun?> SourceExecutionOption { get; private set; }

	[JsonPropertyName("source_execution")]
	public ExecutionRun? SourceExecution
	{
		get
		{
			return SourceExecutionOption;
		}
		set
		{
			SourceExecutionOption = new Option<ExecutionRun>(value);
		}
	}

	[JsonIgnore]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public Option<ExecutionRun?> ConvertedExecutionOption { get; private set; }

	[JsonPropertyName("converted_execution")]
	public ExecutionRun? ConvertedExecution
	{
		get
		{
			return ConvertedExecutionOption;
		}
		set
		{
			ConvertedExecutionOption = new Option<ExecutionRun>(value);
		}
	}

	[JsonIgnore]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public Option<List<TestCase>?> TestsOption { get; private set; }

	[JsonPropertyName("tests")]
	public List<TestCase>? Tests
	{
		get
		{
			return TestsOption;
		}
		set
		{
			TestsOption = new Option<List<TestCase>>(value);
		}
	}

	[JsonConstructor]
	public CodeUnitConversionReport(string id, Outcome outcome, SourceSpec source, ConvertedSpec converted, Option<string?> codeUnitType = default(Option<string?>), Option<FixedSpec?> @fixed = default(Option<FixedSpec?>), Option<int?> numLlmInvokes = default(Option<int?>), Option<string?> comment = default(Option<string?>), Option<ExecutionRun?> sourceExecution = default(Option<ExecutionRun?>), Option<ExecutionRun?> convertedExecution = default(Option<ExecutionRun?>), Option<List<TestCase>?> tests = default(Option<List<TestCase>?>))
	{
		Id = id;
		Outcome = outcome;
		Source = source;
		Converted = converted;
		CodeUnitTypeOption = codeUnitType;
		FixedOption = @fixed;
		NumLlmInvokesOption = numLlmInvokes;
		CommentOption = comment;
		SourceExecutionOption = sourceExecution;
		ConvertedExecutionOption = convertedExecution;
		TestsOption = tests;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("class CodeUnitConversionReport {\n");
		stringBuilder.Append("  Id: ").Append(Id).Append("\n");
		stringBuilder.Append("  Outcome: ").Append(Outcome).Append("\n");
		stringBuilder.Append("  Source: ").Append(Source).Append("\n");
		stringBuilder.Append("  Converted: ").Append(Converted).Append("\n");
		stringBuilder.Append("  CodeUnitType: ").Append(CodeUnitType).Append("\n");
		stringBuilder.Append("  Fixed: ").Append(Fixed).Append("\n");
		stringBuilder.Append("  NumLlmInvokes: ").Append(NumLlmInvokes).Append("\n");
		stringBuilder.Append("  Comment: ").Append(Comment).Append("\n");
		stringBuilder.Append("  SourceExecution: ").Append(SourceExecution).Append("\n");
		stringBuilder.Append("  ConvertedExecution: ").Append(ConvertedExecution).Append("\n");
		stringBuilder.Append("  Tests: ").Append(Tests).Append("\n");
		stringBuilder.Append("}\n");
		return stringBuilder.ToString();
	}

	IEnumerable<ValidationResult> IValidatableObject.Validate(ValidationContext validationContext)
	{
		yield break;
	}
}
