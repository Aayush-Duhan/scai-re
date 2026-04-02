using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json.Serialization;

namespace Snowflake.AiVerification.Models.Contracts;

[ExcludeFromCodeCoverage]
public class CodeUnitConversionProgress : IValidatableObject
{
	[JsonPropertyName("status")]
	public ProgressStatus Status { get; set; }

	[JsonPropertyName("json_file_path")]
	public string JsonFilePath { get; set; }

	[JsonIgnore]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public Option<string?> ReportFilePathOption { get; private set; }

	[JsonPropertyName("report_file_path")]
	public string? ReportFilePath
	{
		get
		{
			return ReportFilePathOption;
		}
		set
		{
			ReportFilePathOption = new Option<string>(value);
		}
	}

	[JsonIgnore]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public Option<bool?> ExplicitlySelectedOption { get; private set; }

	[JsonPropertyName("explicitly_selected")]
	public bool? ExplicitlySelected
	{
		get
		{
			return ExplicitlySelectedOption;
		}
		set
		{
			ExplicitlySelectedOption = new Option<bool?>(value);
		}
	}

	[JsonIgnore]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public Option<string?> ExceptionOption { get; private set; }

	[JsonPropertyName("exception")]
	public string? Exception
	{
		get
		{
			return ExceptionOption;
		}
		set
		{
			ExceptionOption = new Option<string>(value);
		}
	}

	[JsonConstructor]
	public CodeUnitConversionProgress(ProgressStatus status, string jsonFilePath, Option<string?> reportFilePath = default(Option<string?>), Option<bool?> explicitlySelected = default(Option<bool?>), Option<string?> exception = default(Option<string?>))
	{
		Status = status;
		JsonFilePath = jsonFilePath;
		ReportFilePathOption = reportFilePath;
		ExplicitlySelectedOption = explicitlySelected;
		ExceptionOption = exception;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("class CodeUnitConversionProgress {\n");
		stringBuilder.Append("  Status: ").Append(Status).Append("\n");
		stringBuilder.Append("  JsonFilePath: ").Append(JsonFilePath).Append("\n");
		stringBuilder.Append("  ReportFilePath: ").Append(ReportFilePath).Append("\n");
		stringBuilder.Append("  ExplicitlySelected: ").Append(ExplicitlySelected).Append("\n");
		stringBuilder.Append("  Exception: ").Append(Exception).Append("\n");
		stringBuilder.Append("}\n");
		return stringBuilder.ToString();
	}

	IEnumerable<ValidationResult> IValidatableObject.Validate(ValidationContext validationContext)
	{
		yield break;
	}
}
