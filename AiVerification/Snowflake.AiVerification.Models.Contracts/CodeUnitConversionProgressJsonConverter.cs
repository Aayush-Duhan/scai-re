using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Snowflake.AiVerification.Models.Contracts;

[ExcludeFromCodeCoverage]
public class CodeUnitConversionProgressJsonConverter : JsonConverter<CodeUnitConversionProgress>
{
	public override CodeUnitConversionProgress Read(ref Utf8JsonReader utf8JsonReader, Type typeToConvert, JsonSerializerOptions jsonSerializerOptions)
	{
		int currentDepth = utf8JsonReader.CurrentDepth;
		if (utf8JsonReader.TokenType != JsonTokenType.StartObject && utf8JsonReader.TokenType != JsonTokenType.StartArray)
		{
			throw new JsonException();
		}
		JsonTokenType tokenType = utf8JsonReader.TokenType;
		Option<ProgressStatus?> option = default(Option<ProgressStatus?>);
		Option<string> option2 = default(Option<string>);
		Option<string> reportFilePath = default(Option<string>);
		Option<bool?> explicitlySelected = default(Option<bool?>);
		Option<string> exception = default(Option<string>);
		while (utf8JsonReader.Read() && (tokenType != JsonTokenType.StartObject || utf8JsonReader.TokenType != JsonTokenType.EndObject || currentDepth != utf8JsonReader.CurrentDepth) && (tokenType != JsonTokenType.StartArray || utf8JsonReader.TokenType != JsonTokenType.EndArray || currentDepth != utf8JsonReader.CurrentDepth))
		{
			if (utf8JsonReader.TokenType != JsonTokenType.PropertyName || currentDepth != utf8JsonReader.CurrentDepth - 1)
			{
				continue;
			}
			string text = utf8JsonReader.GetString();
			utf8JsonReader.Read();
			switch (text)
			{
			case "status":
			{
				string text2 = utf8JsonReader.GetString();
				if (text2 != null)
				{
					option = new Option<ProgressStatus?>(ProgressStatusValueConverter.FromStringOrDefault(text2));
				}
				break;
			}
			case "json_file_path":
				option2 = new Option<string>(utf8JsonReader.GetString());
				break;
			case "report_file_path":
				reportFilePath = new Option<string>(utf8JsonReader.GetString());
				break;
			case "explicitly_selected":
				explicitlySelected = new Option<bool?>((utf8JsonReader.TokenType == JsonTokenType.Null) ? ((bool?)null) : new bool?(utf8JsonReader.GetBoolean()));
				break;
			case "exception":
				exception = new Option<string>(utf8JsonReader.GetString());
				break;
			}
		}
		if (!option.IsSet)
		{
			throw new ArgumentException("Property is required for class CodeUnitConversionProgress.", "status");
		}
		if (!option2.IsSet)
		{
			throw new ArgumentException("Property is required for class CodeUnitConversionProgress.", "jsonFilePath");
		}
		if (option.IsSet && !option.Value.HasValue)
		{
			throw new ArgumentNullException("status", "Property is not nullable for class CodeUnitConversionProgress.");
		}
		if (option2.IsSet && option2.Value == null)
		{
			throw new ArgumentNullException("jsonFilePath", "Property is not nullable for class CodeUnitConversionProgress.");
		}
		if (reportFilePath.IsSet && reportFilePath.Value == null)
		{
			throw new ArgumentNullException("reportFilePath", "Property is not nullable for class CodeUnitConversionProgress.");
		}
		if (explicitlySelected.IsSet && !explicitlySelected.Value.HasValue)
		{
			throw new ArgumentNullException("explicitlySelected", "Property is not nullable for class CodeUnitConversionProgress.");
		}
		return new CodeUnitConversionProgress(option.Value.Value, option2.Value, reportFilePath, explicitlySelected, exception);
	}

	public override void Write(Utf8JsonWriter writer, CodeUnitConversionProgress codeUnitConversionProgress, JsonSerializerOptions jsonSerializerOptions)
	{
		writer.WriteStartObject();
		WriteProperties(writer, codeUnitConversionProgress, jsonSerializerOptions);
		writer.WriteEndObject();
	}

	public void WriteProperties(Utf8JsonWriter writer, CodeUnitConversionProgress codeUnitConversionProgress, JsonSerializerOptions jsonSerializerOptions)
	{
		if (codeUnitConversionProgress.JsonFilePath == null)
		{
			throw new ArgumentNullException("JsonFilePath", "Property is required for class CodeUnitConversionProgress.");
		}
		if (codeUnitConversionProgress.ReportFilePathOption.IsSet && codeUnitConversionProgress.ReportFilePath == null)
		{
			throw new ArgumentNullException("ReportFilePath", "Property is required for class CodeUnitConversionProgress.");
		}
		string value = ProgressStatusValueConverter.ToJsonValue(codeUnitConversionProgress.Status);
		writer.WriteString("status", value);
		writer.WriteString("json_file_path", codeUnitConversionProgress.JsonFilePath);
		if (codeUnitConversionProgress.ReportFilePathOption.IsSet)
		{
			writer.WriteString("report_file_path", codeUnitConversionProgress.ReportFilePath);
		}
		if (codeUnitConversionProgress.ExplicitlySelectedOption.IsSet)
		{
			writer.WriteBoolean("explicitly_selected", codeUnitConversionProgress.ExplicitlySelectedOption.Value.Value);
		}
		if (codeUnitConversionProgress.ExceptionOption.IsSet)
		{
			if (codeUnitConversionProgress.ExceptionOption.Value != null)
			{
				writer.WriteString("exception", codeUnitConversionProgress.Exception);
			}
			else
			{
				writer.WriteNull("exception");
			}
		}
	}
}
