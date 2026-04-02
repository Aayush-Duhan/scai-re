using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Snowflake.AiVerification.Models.Contracts;

[ExcludeFromCodeCoverage]
public class ExecutionRunJsonConverter : JsonConverter<ExecutionRun>
{
	public override ExecutionRun Read(ref Utf8JsonReader utf8JsonReader, Type typeToConvert, JsonSerializerOptions jsonSerializerOptions)
	{
		int currentDepth = utf8JsonReader.CurrentDepth;
		if (utf8JsonReader.TokenType != JsonTokenType.StartObject && utf8JsonReader.TokenType != JsonTokenType.StartArray)
		{
			throw new JsonException();
		}
		JsonTokenType tokenType = utf8JsonReader.TokenType;
		Option<List<StatementResult>> dependencies = default(Option<List<StatementResult>>);
		Option<List<StatementResult>> option = default(Option<List<StatementResult>>);
		Option<List<StatementResult>> inserts = default(Option<List<StatementResult>>);
		Option<List<StatementResult>> calls = default(Option<List<StatementResult>>);
		while (utf8JsonReader.Read() && (tokenType != JsonTokenType.StartObject || utf8JsonReader.TokenType != JsonTokenType.EndObject || currentDepth != utf8JsonReader.CurrentDepth) && (tokenType != JsonTokenType.StartArray || utf8JsonReader.TokenType != JsonTokenType.EndArray || currentDepth != utf8JsonReader.CurrentDepth))
		{
			if (utf8JsonReader.TokenType == JsonTokenType.PropertyName && currentDepth == utf8JsonReader.CurrentDepth - 1)
			{
				string text = utf8JsonReader.GetString();
				utf8JsonReader.Read();
				switch (text)
				{
				case "dependencies":
					dependencies = new Option<List<StatementResult>>(JsonSerializer.Deserialize<List<StatementResult>>(ref utf8JsonReader, jsonSerializerOptions));
					break;
				case "object":
					option = new Option<List<StatementResult>>(JsonSerializer.Deserialize<List<StatementResult>>(ref utf8JsonReader, jsonSerializerOptions));
					break;
				case "inserts":
					inserts = new Option<List<StatementResult>>(JsonSerializer.Deserialize<List<StatementResult>>(ref utf8JsonReader, jsonSerializerOptions));
					break;
				case "calls":
					calls = new Option<List<StatementResult>>(JsonSerializer.Deserialize<List<StatementResult>>(ref utf8JsonReader, jsonSerializerOptions));
					break;
				}
			}
		}
		if (dependencies.IsSet && dependencies.Value == null)
		{
			throw new ArgumentNullException("dependencies", "Property is not nullable for class ExecutionRun.");
		}
		if (option.IsSet && option.Value == null)
		{
			throw new ArgumentNullException("varObject", "Property is not nullable for class ExecutionRun.");
		}
		if (inserts.IsSet && inserts.Value == null)
		{
			throw new ArgumentNullException("inserts", "Property is not nullable for class ExecutionRun.");
		}
		if (calls.IsSet && calls.Value == null)
		{
			throw new ArgumentNullException("calls", "Property is not nullable for class ExecutionRun.");
		}
		return new ExecutionRun(dependencies, option, inserts, calls);
	}

	public override void Write(Utf8JsonWriter writer, ExecutionRun executionRun, JsonSerializerOptions jsonSerializerOptions)
	{
		writer.WriteStartObject();
		WriteProperties(writer, executionRun, jsonSerializerOptions);
		writer.WriteEndObject();
	}

	public void WriteProperties(Utf8JsonWriter writer, ExecutionRun executionRun, JsonSerializerOptions jsonSerializerOptions)
	{
		if (executionRun.DependenciesOption.IsSet && executionRun.Dependencies == null)
		{
			throw new ArgumentNullException("Dependencies", "Property is required for class ExecutionRun.");
		}
		if (executionRun.ObjectOption.IsSet && executionRun.Object == null)
		{
			throw new ArgumentNullException("Object", "Property is required for class ExecutionRun.");
		}
		if (executionRun.InsertsOption.IsSet && executionRun.Inserts == null)
		{
			throw new ArgumentNullException("Inserts", "Property is required for class ExecutionRun.");
		}
		if (executionRun.CallsOption.IsSet && executionRun.Calls == null)
		{
			throw new ArgumentNullException("Calls", "Property is required for class ExecutionRun.");
		}
		if (executionRun.DependenciesOption.IsSet)
		{
			writer.WritePropertyName("dependencies");
			JsonSerializer.Serialize(writer, executionRun.Dependencies, jsonSerializerOptions);
		}
		if (executionRun.ObjectOption.IsSet)
		{
			writer.WritePropertyName("object");
			JsonSerializer.Serialize(writer, executionRun.Object, jsonSerializerOptions);
		}
		if (executionRun.InsertsOption.IsSet)
		{
			writer.WritePropertyName("inserts");
			JsonSerializer.Serialize(writer, executionRun.Inserts, jsonSerializerOptions);
		}
		if (executionRun.CallsOption.IsSet)
		{
			writer.WritePropertyName("calls");
			JsonSerializer.Serialize(writer, executionRun.Calls, jsonSerializerOptions);
		}
	}
}
