using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Snowflake.AiVerification.Models.Contracts;

[ExcludeFromCodeCoverage]
public class CodeUnitConversionReportJsonConverter : JsonConverter<CodeUnitConversionReport>
{
	public override CodeUnitConversionReport Read(ref Utf8JsonReader utf8JsonReader, Type typeToConvert, JsonSerializerOptions jsonSerializerOptions)
	{
		int currentDepth = utf8JsonReader.CurrentDepth;
		if (utf8JsonReader.TokenType != JsonTokenType.StartObject && utf8JsonReader.TokenType != JsonTokenType.StartArray)
		{
			throw new JsonException();
		}
		JsonTokenType tokenType = utf8JsonReader.TokenType;
		Option<string> option = default(Option<string>);
		Option<Outcome?> option2 = default(Option<Outcome?>);
		Option<SourceSpec> option3 = default(Option<SourceSpec>);
		Option<ConvertedSpec> option4 = default(Option<ConvertedSpec>);
		Option<string> codeUnitType = default(Option<string>);
		Option<FixedSpec> option5 = default(Option<FixedSpec>);
		Option<int?> numLlmInvokes = default(Option<int?>);
		Option<string> comment = default(Option<string>);
		Option<ExecutionRun> sourceExecution = default(Option<ExecutionRun>);
		Option<ExecutionRun> convertedExecution = default(Option<ExecutionRun>);
		Option<List<TestCase>> tests = default(Option<List<TestCase>>);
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
			case "id":
				option = new Option<string>(utf8JsonReader.GetString());
				break;
			case "outcome":
			{
				string text2 = utf8JsonReader.GetString();
				if (text2 != null)
				{
					option2 = new Option<Outcome?>(OutcomeValueConverter.FromStringOrDefault(text2));
				}
				break;
			}
			case "source":
				option3 = new Option<SourceSpec>(JsonSerializer.Deserialize<SourceSpec>(ref utf8JsonReader, jsonSerializerOptions));
				break;
			case "converted":
				option4 = new Option<ConvertedSpec>(JsonSerializer.Deserialize<ConvertedSpec>(ref utf8JsonReader, jsonSerializerOptions));
				break;
			case "code_unit_type":
				codeUnitType = new Option<string>(utf8JsonReader.GetString());
				break;
			case "fixed":
				option5 = new Option<FixedSpec>(JsonSerializer.Deserialize<FixedSpec>(ref utf8JsonReader, jsonSerializerOptions));
				break;
			case "num_llm_invokes":
				numLlmInvokes = new Option<int?>((utf8JsonReader.TokenType == JsonTokenType.Null) ? ((int?)null) : new int?(utf8JsonReader.GetInt32()));
				break;
			case "comment":
				comment = new Option<string>(utf8JsonReader.GetString());
				break;
			case "source_execution":
				sourceExecution = new Option<ExecutionRun>(JsonSerializer.Deserialize<ExecutionRun>(ref utf8JsonReader, jsonSerializerOptions));
				break;
			case "converted_execution":
				convertedExecution = new Option<ExecutionRun>(JsonSerializer.Deserialize<ExecutionRun>(ref utf8JsonReader, jsonSerializerOptions));
				break;
			case "tests":
				tests = new Option<List<TestCase>>(JsonSerializer.Deserialize<List<TestCase>>(ref utf8JsonReader, jsonSerializerOptions));
				break;
			}
		}
		if (!option.IsSet)
		{
			throw new ArgumentException("Property is required for class CodeUnitConversionReport.", "id");
		}
		if (!option2.IsSet)
		{
			throw new ArgumentException("Property is required for class CodeUnitConversionReport.", "outcome");
		}
		if (!option3.IsSet)
		{
			throw new ArgumentException("Property is required for class CodeUnitConversionReport.", "source");
		}
		if (!option4.IsSet)
		{
			throw new ArgumentException("Property is required for class CodeUnitConversionReport.", "converted");
		}
		if (option.IsSet && option.Value == null)
		{
			throw new ArgumentNullException("id", "Property is not nullable for class CodeUnitConversionReport.");
		}
		if (option2.IsSet && !option2.Value.HasValue)
		{
			throw new ArgumentNullException("outcome", "Property is not nullable for class CodeUnitConversionReport.");
		}
		if (option3.IsSet && option3.Value == null)
		{
			throw new ArgumentNullException("source", "Property is not nullable for class CodeUnitConversionReport.");
		}
		if (option4.IsSet && option4.Value == null)
		{
			throw new ArgumentNullException("converted", "Property is not nullable for class CodeUnitConversionReport.");
		}
		if (codeUnitType.IsSet && codeUnitType.Value == null)
		{
			throw new ArgumentNullException("codeUnitType", "Property is not nullable for class CodeUnitConversionReport.");
		}
		if (numLlmInvokes.IsSet && !numLlmInvokes.Value.HasValue)
		{
			throw new ArgumentNullException("numLlmInvokes", "Property is not nullable for class CodeUnitConversionReport.");
		}
		if (tests.IsSet && tests.Value == null)
		{
			throw new ArgumentNullException("tests", "Property is not nullable for class CodeUnitConversionReport.");
		}
		return new CodeUnitConversionReport(option.Value, option2.Value.Value, option3.Value, option4.Value, codeUnitType, option5, numLlmInvokes, comment, sourceExecution, convertedExecution, tests);
	}

	public override void Write(Utf8JsonWriter writer, CodeUnitConversionReport codeUnitConversionReport, JsonSerializerOptions jsonSerializerOptions)
	{
		writer.WriteStartObject();
		WriteProperties(writer, codeUnitConversionReport, jsonSerializerOptions);
		writer.WriteEndObject();
	}

	public void WriteProperties(Utf8JsonWriter writer, CodeUnitConversionReport codeUnitConversionReport, JsonSerializerOptions jsonSerializerOptions)
	{
		if (codeUnitConversionReport.Id == null)
		{
			throw new ArgumentNullException("Id", "Property is required for class CodeUnitConversionReport.");
		}
		if (codeUnitConversionReport.Source == null)
		{
			throw new ArgumentNullException("Source", "Property is required for class CodeUnitConversionReport.");
		}
		if (codeUnitConversionReport.Converted == null)
		{
			throw new ArgumentNullException("Converted", "Property is required for class CodeUnitConversionReport.");
		}
		if (codeUnitConversionReport.CodeUnitTypeOption.IsSet && codeUnitConversionReport.CodeUnitType == null)
		{
			throw new ArgumentNullException("CodeUnitType", "Property is required for class CodeUnitConversionReport.");
		}
		if (codeUnitConversionReport.TestsOption.IsSet && codeUnitConversionReport.Tests == null)
		{
			throw new ArgumentNullException("Tests", "Property is required for class CodeUnitConversionReport.");
		}
		writer.WriteString("id", codeUnitConversionReport.Id);
		string value = OutcomeValueConverter.ToJsonValue(codeUnitConversionReport.Outcome);
		writer.WriteString("outcome", value);
		writer.WritePropertyName("source");
		JsonSerializer.Serialize(writer, codeUnitConversionReport.Source, jsonSerializerOptions);
		writer.WritePropertyName("converted");
		JsonSerializer.Serialize(writer, codeUnitConversionReport.Converted, jsonSerializerOptions);
		if (codeUnitConversionReport.CodeUnitTypeOption.IsSet)
		{
			writer.WriteString("code_unit_type", codeUnitConversionReport.CodeUnitType);
		}
		if (codeUnitConversionReport.FixedOption.IsSet)
		{
			if (codeUnitConversionReport.FixedOption.Value != null)
			{
				writer.WritePropertyName("fixed");
				JsonSerializer.Serialize(writer, codeUnitConversionReport.Fixed, jsonSerializerOptions);
			}
			else
			{
				writer.WriteNull("fixed");
			}
		}
		if (codeUnitConversionReport.NumLlmInvokesOption.IsSet)
		{
			writer.WriteNumber("num_llm_invokes", codeUnitConversionReport.NumLlmInvokesOption.Value.Value);
		}
		if (codeUnitConversionReport.CommentOption.IsSet)
		{
			if (codeUnitConversionReport.CommentOption.Value != null)
			{
				writer.WriteString("comment", codeUnitConversionReport.Comment);
			}
			else
			{
				writer.WriteNull("comment");
			}
		}
		if (codeUnitConversionReport.SourceExecutionOption.IsSet)
		{
			if (codeUnitConversionReport.SourceExecutionOption.Value != null)
			{
				writer.WritePropertyName("source_execution");
				JsonSerializer.Serialize(writer, codeUnitConversionReport.SourceExecution, jsonSerializerOptions);
			}
			else
			{
				writer.WriteNull("source_execution");
			}
		}
		if (codeUnitConversionReport.ConvertedExecutionOption.IsSet)
		{
			if (codeUnitConversionReport.ConvertedExecutionOption.Value != null)
			{
				writer.WritePropertyName("converted_execution");
				JsonSerializer.Serialize(writer, codeUnitConversionReport.ConvertedExecution, jsonSerializerOptions);
			}
			else
			{
				writer.WriteNull("converted_execution");
			}
		}
		if (codeUnitConversionReport.TestsOption.IsSet)
		{
			writer.WritePropertyName("tests");
			JsonSerializer.Serialize(writer, codeUnitConversionReport.Tests, jsonSerializerOptions);
		}
	}
}
