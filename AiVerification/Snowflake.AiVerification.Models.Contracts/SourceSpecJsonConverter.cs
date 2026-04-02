using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Snowflake.AiVerification.Models.Contracts;

[ExcludeFromCodeCoverage]
public class SourceSpecJsonConverter : JsonConverter<SourceSpec>
{
	public override SourceSpec Read(ref Utf8JsonReader utf8JsonReader, Type typeToConvert, JsonSerializerOptions jsonSerializerOptions)
	{
		int currentDepth = utf8JsonReader.CurrentDepth;
		if (utf8JsonReader.TokenType != JsonTokenType.StartObject && utf8JsonReader.TokenType != JsonTokenType.StartArray)
		{
			throw new JsonException();
		}
		JsonTokenType tokenType = utf8JsonReader.TokenType;
		Option<string> option = default(Option<string>);
		Option<List<string>> option2 = default(Option<List<string>>);
		Option<string> option3 = default(Option<string>);
		while (utf8JsonReader.Read() && (tokenType != JsonTokenType.StartObject || utf8JsonReader.TokenType != JsonTokenType.EndObject || currentDepth != utf8JsonReader.CurrentDepth) && (tokenType != JsonTokenType.StartArray || utf8JsonReader.TokenType != JsonTokenType.EndArray || currentDepth != utf8JsonReader.CurrentDepth))
		{
			if (utf8JsonReader.TokenType == JsonTokenType.PropertyName && currentDepth == utf8JsonReader.CurrentDepth - 1)
			{
				string text = utf8JsonReader.GetString();
				utf8JsonReader.Read();
				switch (text)
				{
				case "file_path":
					option = new Option<string>(utf8JsonReader.GetString());
					break;
				case "dependencies":
					option2 = new Option<List<string>>(JsonSerializer.Deserialize<List<string>>(ref utf8JsonReader, jsonSerializerOptions));
					break;
				case "object":
					option3 = new Option<string>(utf8JsonReader.GetString());
					break;
				}
			}
		}
		if (!option.IsSet)
		{
			throw new ArgumentException("Property is required for class SourceSpec.", "filePath");
		}
		if (!option2.IsSet)
		{
			throw new ArgumentException("Property is required for class SourceSpec.", "dependencies");
		}
		if (!option3.IsSet)
		{
			throw new ArgumentException("Property is required for class SourceSpec.", "varObject");
		}
		if (option.IsSet && option.Value == null)
		{
			throw new ArgumentNullException("filePath", "Property is not nullable for class SourceSpec.");
		}
		if (option2.IsSet && option2.Value == null)
		{
			throw new ArgumentNullException("dependencies", "Property is not nullable for class SourceSpec.");
		}
		if (option3.IsSet && option3.Value == null)
		{
			throw new ArgumentNullException("varObject", "Property is not nullable for class SourceSpec.");
		}
		return new SourceSpec(option.Value, option2.Value, option3.Value);
	}

	public override void Write(Utf8JsonWriter writer, SourceSpec sourceSpec, JsonSerializerOptions jsonSerializerOptions)
	{
		writer.WriteStartObject();
		WriteProperties(writer, sourceSpec, jsonSerializerOptions);
		writer.WriteEndObject();
	}

	public void WriteProperties(Utf8JsonWriter writer, SourceSpec sourceSpec, JsonSerializerOptions jsonSerializerOptions)
	{
		if (sourceSpec.FilePath == null)
		{
			throw new ArgumentNullException("FilePath", "Property is required for class SourceSpec.");
		}
		if (sourceSpec.Dependencies == null)
		{
			throw new ArgumentNullException("Dependencies", "Property is required for class SourceSpec.");
		}
		if (sourceSpec.Object == null)
		{
			throw new ArgumentNullException("Object", "Property is required for class SourceSpec.");
		}
		writer.WriteString("file_path", sourceSpec.FilePath);
		writer.WritePropertyName("dependencies");
		JsonSerializer.Serialize(writer, sourceSpec.Dependencies, jsonSerializerOptions);
		writer.WriteString("object", sourceSpec.Object);
	}
}
