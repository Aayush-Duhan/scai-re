using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Snowflake.AiVerification.Models.Contracts;

[ExcludeFromCodeCoverage]
public class TestCaseJsonConverter : JsonConverter<TestCase>
{
	public override TestCase Read(ref Utf8JsonReader utf8JsonReader, Type typeToConvert, JsonSerializerOptions jsonSerializerOptions)
	{
		int currentDepth = utf8JsonReader.CurrentDepth;
		if (utf8JsonReader.TokenType != JsonTokenType.StartObject && utf8JsonReader.TokenType != JsonTokenType.StartArray)
		{
			throw new JsonException();
		}
		JsonTokenType tokenType = utf8JsonReader.TokenType;
		Option<TestQuerySpec> option = default(Option<TestQuerySpec>);
		Option<TestQuerySpec> option2 = default(Option<TestQuerySpec>);
		Option<ExecutionRun> sourceExecResults = default(Option<ExecutionRun>);
		Option<ExecutionRun> convertedExecResults = default(Option<ExecutionRun>);
		Option<ExecutionRun> fixedExecResults = default(Option<ExecutionRun>);
		Option<Eval?> convertedOutputEval = default(Option<Eval?>);
		Option<Eval?> fixedOutputEval = default(Option<Eval?>);
		Option<string> comment = default(Option<string>);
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
			case "source":
				option = new Option<TestQuerySpec>(JsonSerializer.Deserialize<TestQuerySpec>(ref utf8JsonReader, jsonSerializerOptions));
				break;
			case "target":
				option2 = new Option<TestQuerySpec>(JsonSerializer.Deserialize<TestQuerySpec>(ref utf8JsonReader, jsonSerializerOptions));
				break;
			case "source_exec_results":
				sourceExecResults = new Option<ExecutionRun>(JsonSerializer.Deserialize<ExecutionRun>(ref utf8JsonReader, jsonSerializerOptions));
				break;
			case "converted_exec_results":
				convertedExecResults = new Option<ExecutionRun>(JsonSerializer.Deserialize<ExecutionRun>(ref utf8JsonReader, jsonSerializerOptions));
				break;
			case "fixed_exec_results":
				fixedExecResults = new Option<ExecutionRun>(JsonSerializer.Deserialize<ExecutionRun>(ref utf8JsonReader, jsonSerializerOptions));
				break;
			case "converted_output_eval":
			{
				string text3 = utf8JsonReader.GetString();
				if (text3 != null)
				{
					convertedOutputEval = new Option<Eval?>(EvalValueConverter.FromStringOrDefault(text3));
				}
				break;
			}
			case "fixed_output_eval":
			{
				string text2 = utf8JsonReader.GetString();
				if (text2 != null)
				{
					fixedOutputEval = new Option<Eval?>(EvalValueConverter.FromStringOrDefault(text2));
				}
				break;
			}
			case "comment":
				comment = new Option<string>(utf8JsonReader.GetString());
				break;
			}
		}
		if (!option.IsSet)
		{
			throw new ArgumentException("Property is required for class TestCase.", "source");
		}
		if (!option2.IsSet)
		{
			throw new ArgumentException("Property is required for class TestCase.", "target");
		}
		if (option.IsSet && option.Value == null)
		{
			throw new ArgumentNullException("source", "Property is not nullable for class TestCase.");
		}
		if (option2.IsSet && option2.Value == null)
		{
			throw new ArgumentNullException("target", "Property is not nullable for class TestCase.");
		}
		return new TestCase(option.Value, option2.Value, sourceExecResults, convertedExecResults, fixedExecResults, convertedOutputEval, fixedOutputEval, comment);
	}

	public override void Write(Utf8JsonWriter writer, TestCase testCase, JsonSerializerOptions jsonSerializerOptions)
	{
		writer.WriteStartObject();
		WriteProperties(writer, testCase, jsonSerializerOptions);
		writer.WriteEndObject();
	}

	public void WriteProperties(Utf8JsonWriter writer, TestCase testCase, JsonSerializerOptions jsonSerializerOptions)
	{
		if (testCase.Source == null)
		{
			throw new ArgumentNullException("Source", "Property is required for class TestCase.");
		}
		if (testCase.Target == null)
		{
			throw new ArgumentNullException("Target", "Property is required for class TestCase.");
		}
		writer.WritePropertyName("source");
		JsonSerializer.Serialize(writer, testCase.Source, jsonSerializerOptions);
		writer.WritePropertyName("target");
		JsonSerializer.Serialize(writer, testCase.Target, jsonSerializerOptions);
		if (testCase.SourceExecResultsOption.IsSet)
		{
			if (testCase.SourceExecResultsOption.Value != null)
			{
				writer.WritePropertyName("source_exec_results");
				JsonSerializer.Serialize(writer, testCase.SourceExecResults, jsonSerializerOptions);
			}
			else
			{
				writer.WriteNull("source_exec_results");
			}
		}
		if (testCase.ConvertedExecResultsOption.IsSet)
		{
			if (testCase.ConvertedExecResultsOption.Value != null)
			{
				writer.WritePropertyName("converted_exec_results");
				JsonSerializer.Serialize(writer, testCase.ConvertedExecResults, jsonSerializerOptions);
			}
			else
			{
				writer.WriteNull("converted_exec_results");
			}
		}
		if (testCase.FixedExecResultsOption.IsSet)
		{
			if (testCase.FixedExecResultsOption.Value != null)
			{
				writer.WritePropertyName("fixed_exec_results");
				JsonSerializer.Serialize(writer, testCase.FixedExecResults, jsonSerializerOptions);
			}
			else
			{
				writer.WriteNull("fixed_exec_results");
			}
		}
		if (testCase.ConvertedOutputEvalOption.IsSet)
		{
			if (testCase.ConvertedOutputEvalOption.Value.HasValue)
			{
				string value = EvalValueConverter.ToJsonValue(testCase.ConvertedOutputEvalOption.Value.Value);
				writer.WriteString("converted_output_eval", value);
			}
			else
			{
				writer.WriteNull("converted_output_eval");
			}
		}
		if (testCase.FixedOutputEvalOption.IsSet)
		{
			if (testCase.FixedOutputEvalOption.Value.HasValue)
			{
				string value2 = EvalValueConverter.ToJsonValue(testCase.FixedOutputEvalOption.Value.Value);
				writer.WriteString("fixed_output_eval", value2);
			}
			else
			{
				writer.WriteNull("fixed_output_eval");
			}
		}
		if (testCase.CommentOption.IsSet)
		{
			if (testCase.CommentOption.Value != null)
			{
				writer.WriteString("comment", testCase.Comment);
			}
			else
			{
				writer.WriteNull("comment");
			}
		}
	}
}
