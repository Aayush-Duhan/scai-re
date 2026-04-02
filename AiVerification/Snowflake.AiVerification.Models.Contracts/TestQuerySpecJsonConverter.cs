using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Snowflake.AiVerification.Models.Contracts;

[ExcludeFromCodeCoverage]
public class TestQuerySpecJsonConverter : JsonConverter<TestQuerySpec>
{
	public override TestQuerySpec Read(ref Utf8JsonReader utf8JsonReader, Type typeToConvert, JsonSerializerOptions jsonSerializerOptions)
	{
		int currentDepth = utf8JsonReader.CurrentDepth;
		if (utf8JsonReader.TokenType != JsonTokenType.StartObject && utf8JsonReader.TokenType != JsonTokenType.StartArray)
		{
			throw new JsonException();
		}
		JsonTokenType tokenType = utf8JsonReader.TokenType;
		Option<string> option = default(Option<string>);
		Option<string> calls = default(Option<string>);
		while (utf8JsonReader.Read() && (tokenType != JsonTokenType.StartObject || utf8JsonReader.TokenType != JsonTokenType.EndObject || currentDepth != utf8JsonReader.CurrentDepth) && (tokenType != JsonTokenType.StartArray || utf8JsonReader.TokenType != JsonTokenType.EndArray || currentDepth != utf8JsonReader.CurrentDepth))
		{
			if (utf8JsonReader.TokenType != JsonTokenType.PropertyName || currentDepth != utf8JsonReader.CurrentDepth - 1)
			{
				continue;
			}
			string text = utf8JsonReader.GetString();
			utf8JsonReader.Read();
			if (!(text == "inserts"))
			{
				if (text == "calls")
				{
					calls = new Option<string>(utf8JsonReader.GetString());
				}
			}
			else
			{
				option = new Option<string>(utf8JsonReader.GetString());
			}
		}
		if (!option.IsSet)
		{
			throw new ArgumentException("Property is required for class TestQuerySpec.", "inserts");
		}
		if (option.IsSet && option.Value == null)
		{
			throw new ArgumentNullException("inserts", "Property is not nullable for class TestQuerySpec.");
		}
		return new TestQuerySpec(option.Value, calls);
	}

	public override void Write(Utf8JsonWriter writer, TestQuerySpec testQuerySpec, JsonSerializerOptions jsonSerializerOptions)
	{
		writer.WriteStartObject();
		WriteProperties(writer, testQuerySpec, jsonSerializerOptions);
		writer.WriteEndObject();
	}

	public void WriteProperties(Utf8JsonWriter writer, TestQuerySpec testQuerySpec, JsonSerializerOptions jsonSerializerOptions)
	{
		if (testQuerySpec.Inserts == null)
		{
			throw new ArgumentNullException("Inserts", "Property is required for class TestQuerySpec.");
		}
		writer.WriteString("inserts", testQuerySpec.Inserts);
		if (testQuerySpec.CallsOption.IsSet)
		{
			if (testQuerySpec.CallsOption.Value != null)
			{
				writer.WriteString("calls", testQuerySpec.Calls);
			}
			else
			{
				writer.WriteNull("calls");
			}
		}
	}
}
