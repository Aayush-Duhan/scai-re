using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json.Serialization;

namespace Snowflake.AiVerification.Models.Contracts;

[ExcludeFromCodeCoverage]
public class TestCase : IValidatableObject
{
	[JsonIgnore]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public Option<Eval?> ConvertedOutputEvalOption { get; private set; }

	[JsonPropertyName("converted_output_eval")]
	public Eval? ConvertedOutputEval
	{
		get
		{
			return ConvertedOutputEvalOption;
		}
		set
		{
			ConvertedOutputEvalOption = new Option<Eval?>(value);
		}
	}

	[JsonIgnore]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public Option<Eval?> FixedOutputEvalOption { get; private set; }

	[JsonPropertyName("fixed_output_eval")]
	public Eval? FixedOutputEval
	{
		get
		{
			return FixedOutputEvalOption;
		}
		set
		{
			FixedOutputEvalOption = new Option<Eval?>(value);
		}
	}

	[JsonPropertyName("source")]
	public TestQuerySpec Source { get; set; }

	[JsonPropertyName("target")]
	public TestQuerySpec Target { get; set; }

	[JsonIgnore]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public Option<ExecutionRun?> SourceExecResultsOption { get; private set; }

	[JsonPropertyName("source_exec_results")]
	public ExecutionRun? SourceExecResults
	{
		get
		{
			return SourceExecResultsOption;
		}
		set
		{
			SourceExecResultsOption = new Option<ExecutionRun>(value);
		}
	}

	[JsonIgnore]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public Option<ExecutionRun?> ConvertedExecResultsOption { get; private set; }

	[JsonPropertyName("converted_exec_results")]
	public ExecutionRun? ConvertedExecResults
	{
		get
		{
			return ConvertedExecResultsOption;
		}
		set
		{
			ConvertedExecResultsOption = new Option<ExecutionRun>(value);
		}
	}

	[JsonIgnore]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public Option<ExecutionRun?> FixedExecResultsOption { get; private set; }

	[JsonPropertyName("fixed_exec_results")]
	public ExecutionRun? FixedExecResults
	{
		get
		{
			return FixedExecResultsOption;
		}
		set
		{
			FixedExecResultsOption = new Option<ExecutionRun>(value);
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

	[JsonConstructor]
	public TestCase(TestQuerySpec source, TestQuerySpec target, Option<ExecutionRun?> sourceExecResults = default(Option<ExecutionRun?>), Option<ExecutionRun?> convertedExecResults = default(Option<ExecutionRun?>), Option<ExecutionRun?> fixedExecResults = default(Option<ExecutionRun?>), Option<Eval?> convertedOutputEval = default(Option<Eval?>), Option<Eval?> fixedOutputEval = default(Option<Eval?>), Option<string?> comment = default(Option<string?>))
	{
		Source = source;
		Target = target;
		SourceExecResultsOption = sourceExecResults;
		ConvertedExecResultsOption = convertedExecResults;
		FixedExecResultsOption = fixedExecResults;
		ConvertedOutputEvalOption = convertedOutputEval;
		FixedOutputEvalOption = fixedOutputEval;
		CommentOption = comment;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("class TestCase {\n");
		stringBuilder.Append("  Source: ").Append(Source).Append("\n");
		stringBuilder.Append("  Target: ").Append(Target).Append("\n");
		stringBuilder.Append("  SourceExecResults: ").Append(SourceExecResults).Append("\n");
		stringBuilder.Append("  ConvertedExecResults: ").Append(ConvertedExecResults).Append("\n");
		stringBuilder.Append("  FixedExecResults: ").Append(FixedExecResults).Append("\n");
		stringBuilder.Append("  ConvertedOutputEval: ").Append(ConvertedOutputEval).Append("\n");
		stringBuilder.Append("  FixedOutputEval: ").Append(FixedOutputEval).Append("\n");
		stringBuilder.Append("  Comment: ").Append(Comment).Append("\n");
		stringBuilder.Append("}\n");
		return stringBuilder.ToString();
	}

	IEnumerable<ValidationResult> IValidatableObject.Validate(ValidationContext validationContext)
	{
		yield break;
	}
}
