using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Snowflake.AiVerification.Models.Contracts;

[ExcludeFromCodeCoverage]
public class ConvertedSpecJsonConverter : JsonConverter<ConvertedSpec>
{
	public override ConvertedSpec Read(ref Utf8JsonReader utf8JsonReader, Type typeToConvert, JsonSerializerOptions jsonSerializerOptions)
	{
		int currentDepth = utf8JsonReader.CurrentDepth;
		if (utf8JsonReader.TokenType != JsonTokenType.StartObject && utf8JsonReader.TokenType != JsonTokenType.StartArray)
		{
			throw new JsonException();
		}
		JsonTokenType tokenType = utf8JsonReader.TokenType;
		Option<string> option = default(Option<string>);
		Option<string> option2 = default(Option<string>);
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
					option2 = new Option<string>(utf8JsonReader.GetString());
					break;
				case "object":
					option3 = new Option<string>(utf8JsonReader.GetString());
					break;
				}
			}
		}
		if (!option.IsSet)
		{
			throw new ArgumentException("Property is required for class ConvertedSpec.", "filePath");
		}
		if (!option2.IsSet)
		{
			throw new ArgumentException("Property is required for class ConvertedSpec.", "dependencies");
		}
		if (!option3.IsSet)
		{
			throw new ArgumentException("Property is required for class ConvertedSpec.", "varObject");
		}
		if (option.IsSet && option.Value == null)
		{
			throw new ArgumentNullException("filePath", "Property is not nullable for class ConvertedSpec.");
		}
		if (option2.IsSet && option2.Value == null)
		{
			throw new ArgumentNullException("dependencies", "Property is not nullable for class ConvertedSpec.");
		}
		if (option3.IsSet && option3.Value == null)
		{
			throw new ArgumentNullException("varObject", "Property is not nullable for class ConvertedSpec.");
		}
		return new ConvertedSpec(option.Value, option2.Value, option3.Value);
	}

	public override void Write(Utf8JsonWriter writer, ConvertedSpec convertedSpec, JsonSerializerOptions jsonSerializerOptions)
	{
		writer.WriteStartObject();
		WriteProperties(writer, convertedSpec, jsonSerializerOptions);
		writer.WriteEndObject();
	}

	public void WriteProperties(Utf8JsonWriter writer, ConvertedSpec convertedSpec, JsonSerializerOptions jsonSerializerOptions)
	{
		if (convertedSpec.FilePath == null)
		{
			throw new ArgumentNullException("FilePath", "Property is required for class ConvertedSpec.");
		}
		if (convertedSpec.Dependencies == null)
		{
			throw new ArgumentNullException("Dependencies", "Property is required for class ConvertedSpec.");
		}
		if (convertedSpec.Object == null)
		{
			throw new ArgumentNullException("Object", "Property is required for class ConvertedSpec.");
		}
		writer.WriteString("file_path", convertedSpec.FilePath);
		writer.WriteString("dependencies", convertedSpec.Dependencies);
		writer.WriteString("object", convertedSpec.Object);
	}
}
