using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Snowflake.AiVerification.Models.Contracts;

[ExcludeFromCodeCoverage]
public class FixedSpecJsonConverter : JsonConverter<FixedSpec>
{
	public override FixedSpec Read(ref Utf8JsonReader utf8JsonReader, Type typeToConvert, JsonSerializerOptions jsonSerializerOptions)
	{
		int currentDepth = utf8JsonReader.CurrentDepth;
		if (utf8JsonReader.TokenType != JsonTokenType.StartObject && utf8JsonReader.TokenType != JsonTokenType.StartArray)
		{
			throw new JsonException();
		}
		JsonTokenType tokenType = utf8JsonReader.TokenType;
		Option<string> option = default(Option<string>);
		while (utf8JsonReader.Read() && (tokenType != JsonTokenType.StartObject || utf8JsonReader.TokenType != JsonTokenType.EndObject || currentDepth != utf8JsonReader.CurrentDepth) && (tokenType != JsonTokenType.StartArray || utf8JsonReader.TokenType != JsonTokenType.EndArray || currentDepth != utf8JsonReader.CurrentDepth))
		{
			if (utf8JsonReader.TokenType == JsonTokenType.PropertyName && currentDepth == utf8JsonReader.CurrentDepth - 1)
			{
				string? text = utf8JsonReader.GetString();
				utf8JsonReader.Read();
				if (text == "object")
				{
					option = new Option<string>(utf8JsonReader.GetString());
				}
			}
		}
		if (!option.IsSet)
		{
			throw new ArgumentException("Property is required for class FixedSpec.", "varObject");
		}
		if (option.IsSet && option.Value == null)
		{
			throw new ArgumentNullException("varObject", "Property is not nullable for class FixedSpec.");
		}
		return new FixedSpec(option.Value);
	}

	public override void Write(Utf8JsonWriter writer, FixedSpec fixedSpec, JsonSerializerOptions jsonSerializerOptions)
	{
		writer.WriteStartObject();
		WriteProperties(writer, fixedSpec, jsonSerializerOptions);
		writer.WriteEndObject();
	}

	public void WriteProperties(Utf8JsonWriter writer, FixedSpec fixedSpec, JsonSerializerOptions jsonSerializerOptions)
	{
		if (fixedSpec.Object == null)
		{
			throw new ArgumentNullException("Object", "Property is required for class FixedSpec.");
		}
		writer.WriteString("object", fixedSpec.Object);
	}
}
