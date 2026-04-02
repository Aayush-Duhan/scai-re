using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Snowflake.AiVerification.Models.Contracts;

[ExcludeFromCodeCoverage]
public class StatementResultJsonConverter : JsonConverter<StatementResult>
{
	public override StatementResult Read(ref Utf8JsonReader utf8JsonReader, Type typeToConvert, JsonSerializerOptions jsonSerializerOptions)
	{
		int currentDepth = utf8JsonReader.CurrentDepth;
		if (utf8JsonReader.TokenType != JsonTokenType.StartObject && utf8JsonReader.TokenType != JsonTokenType.StartArray)
		{
			throw new JsonException();
		}
		JsonTokenType tokenType = utf8JsonReader.TokenType;
		Option<string> option = default(Option<string>);
		Option<string> output = default(Option<string>);
		Option<string> error = default(Option<string>);
		while (utf8JsonReader.Read() && (tokenType != JsonTokenType.StartObject || utf8JsonReader.TokenType != JsonTokenType.EndObject || currentDepth != utf8JsonReader.CurrentDepth) && (tokenType != JsonTokenType.StartArray || utf8JsonReader.TokenType != JsonTokenType.EndArray || currentDepth != utf8JsonReader.CurrentDepth))
		{
			if (utf8JsonReader.TokenType == JsonTokenType.PropertyName && currentDepth == utf8JsonReader.CurrentDepth - 1)
			{
				string text = utf8JsonReader.GetString();
				utf8JsonReader.Read();
				switch (text)
				{
				case "statement":
					option = new Option<string>(utf8JsonReader.GetString());
					break;
				case "output":
					output = new Option<string>(utf8JsonReader.GetString());
					break;
				case "error":
					error = new Option<string>(utf8JsonReader.GetString());
					break;
				}
			}
		}
		if (!option.IsSet)
		{
			throw new ArgumentException("Property is required for class StatementResult.", "statement");
		}
		if (option.IsSet && option.Value == null)
		{
			throw new ArgumentNullException("statement", "Property is not nullable for class StatementResult.");
		}
		return new StatementResult(option.Value, output, error);
	}

	public override void Write(Utf8JsonWriter writer, StatementResult statementResult, JsonSerializerOptions jsonSerializerOptions)
	{
		writer.WriteStartObject();
		WriteProperties(writer, statementResult, jsonSerializerOptions);
		writer.WriteEndObject();
	}

	public void WriteProperties(Utf8JsonWriter writer, StatementResult statementResult, JsonSerializerOptions jsonSerializerOptions)
	{
		if (statementResult.Statement == null)
		{
			throw new ArgumentNullException("Statement", "Property is required for class StatementResult.");
		}
		writer.WriteString("statement", statementResult.Statement);
		if (statementResult.OutputOption.IsSet)
		{
			if (statementResult.OutputOption.Value != null)
			{
				writer.WriteString("output", statementResult.Output);
			}
			else
			{
				writer.WriteNull("output");
			}
		}
		if (statementResult.ErrorOption.IsSet)
		{
			if (statementResult.ErrorOption.Value != null)
			{
				writer.WriteString("error", statementResult.Error);
			}
			else
			{
				writer.WriteNull("error");
			}
		}
	}
}
