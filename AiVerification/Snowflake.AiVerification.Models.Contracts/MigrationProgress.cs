using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json.Serialization;

namespace Snowflake.AiVerification.Models.Contracts;

[ExcludeFromCodeCoverage]
public class MigrationProgress : IValidatableObject
{
	[JsonPropertyName("status")]
	public ProgressStatus Status { get; set; }

	[JsonPropertyName("code_units_progress")]
	public Dictionary<string, CodeUnitConversionProgress> CodeUnitsProgress { get; set; }

	[JsonPropertyName("num_processed_code_units")]
	public int NumProcessedCodeUnits { get; set; }

	[JsonPropertyName("num_all_code_units")]
	public int NumAllCodeUnits { get; set; }

	[JsonPropertyName("last_update_datetime")]
	public string LastUpdateDatetime { get; set; }

	[JsonConstructor]
	public MigrationProgress(ProgressStatus status, Dictionary<string, CodeUnitConversionProgress> codeUnitsProgress, int numProcessedCodeUnits, int numAllCodeUnits, string lastUpdateDatetime)
	{
		Status = status;
		CodeUnitsProgress = codeUnitsProgress;
		NumProcessedCodeUnits = numProcessedCodeUnits;
		NumAllCodeUnits = numAllCodeUnits;
		LastUpdateDatetime = lastUpdateDatetime;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("class MigrationProgress {\n");
		stringBuilder.Append("  Status: ").Append(Status).Append("\n");
		stringBuilder.Append("  CodeUnitsProgress: ").Append(CodeUnitsProgress).Append("\n");
		stringBuilder.Append("  NumProcessedCodeUnits: ").Append(NumProcessedCodeUnits).Append("\n");
		stringBuilder.Append("  NumAllCodeUnits: ").Append(NumAllCodeUnits).Append("\n");
		stringBuilder.Append("  LastUpdateDatetime: ").Append(LastUpdateDatetime).Append("\n");
		stringBuilder.Append("}\n");
		return stringBuilder.ToString();
	}

	IEnumerable<ValidationResult> IValidatableObject.Validate(ValidationContext validationContext)
	{
		yield break;
	}
}
