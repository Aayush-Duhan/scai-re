using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Snowflake.AiVerification.Models.Contracts;

[ExcludeFromCodeCoverage]
public class MigrationProgressJsonConverter : JsonConverter<MigrationProgress>
{
	public override MigrationProgress Read(ref Utf8JsonReader utf8JsonReader, Type typeToConvert, JsonSerializerOptions jsonSerializerOptions)
	{
		int currentDepth = utf8JsonReader.CurrentDepth;
		if (utf8JsonReader.TokenType != JsonTokenType.StartObject && utf8JsonReader.TokenType != JsonTokenType.StartArray)
		{
			throw new JsonException();
		}
		JsonTokenType tokenType = utf8JsonReader.TokenType;
		Option<ProgressStatus?> option = default(Option<ProgressStatus?>);
		Option<Dictionary<string, CodeUnitConversionProgress>> option2 = default(Option<Dictionary<string, CodeUnitConversionProgress>>);
		Option<int?> option3 = default(Option<int?>);
		Option<int?> option4 = default(Option<int?>);
		Option<string> option5 = default(Option<string>);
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
			case "code_units_progress":
				option2 = new Option<Dictionary<string, CodeUnitConversionProgress>>(JsonSerializer.Deserialize<Dictionary<string, CodeUnitConversionProgress>>(ref utf8JsonReader, jsonSerializerOptions));
				break;
			case "num_processed_code_units":
				option3 = new Option<int?>((utf8JsonReader.TokenType == JsonTokenType.Null) ? ((int?)null) : new int?(utf8JsonReader.GetInt32()));
				break;
			case "num_all_code_units":
				option4 = new Option<int?>((utf8JsonReader.TokenType == JsonTokenType.Null) ? ((int?)null) : new int?(utf8JsonReader.GetInt32()));
				break;
			case "last_update_datetime":
				option5 = new Option<string>(utf8JsonReader.GetString());
				break;
			}
		}
		if (!option.IsSet)
		{
			throw new ArgumentException("Property is required for class MigrationProgress.", "status");
		}
		if (!option2.IsSet)
		{
			throw new ArgumentException("Property is required for class MigrationProgress.", "codeUnitsProgress");
		}
		if (!option3.IsSet)
		{
			throw new ArgumentException("Property is required for class MigrationProgress.", "numProcessedCodeUnits");
		}
		if (!option4.IsSet)
		{
			throw new ArgumentException("Property is required for class MigrationProgress.", "numAllCodeUnits");
		}
		if (!option5.IsSet)
		{
			throw new ArgumentException("Property is required for class MigrationProgress.", "lastUpdateDatetime");
		}
		if (option.IsSet && !option.Value.HasValue)
		{
			throw new ArgumentNullException("status", "Property is not nullable for class MigrationProgress.");
		}
		if (option2.IsSet && option2.Value == null)
		{
			throw new ArgumentNullException("codeUnitsProgress", "Property is not nullable for class MigrationProgress.");
		}
		if (option3.IsSet && !option3.Value.HasValue)
		{
			throw new ArgumentNullException("numProcessedCodeUnits", "Property is not nullable for class MigrationProgress.");
		}
		if (option4.IsSet && !option4.Value.HasValue)
		{
			throw new ArgumentNullException("numAllCodeUnits", "Property is not nullable for class MigrationProgress.");
		}
		if (option5.IsSet && option5.Value == null)
		{
			throw new ArgumentNullException("lastUpdateDatetime", "Property is not nullable for class MigrationProgress.");
		}
		return new MigrationProgress(option.Value.Value, option2.Value, option3.Value.Value, option4.Value.Value, option5.Value);
	}

	public override void Write(Utf8JsonWriter writer, MigrationProgress migrationProgress, JsonSerializerOptions jsonSerializerOptions)
	{
		writer.WriteStartObject();
		WriteProperties(writer, migrationProgress, jsonSerializerOptions);
		writer.WriteEndObject();
	}

	public void WriteProperties(Utf8JsonWriter writer, MigrationProgress migrationProgress, JsonSerializerOptions jsonSerializerOptions)
	{
		if (migrationProgress.CodeUnitsProgress == null)
		{
			throw new ArgumentNullException("CodeUnitsProgress", "Property is required for class MigrationProgress.");
		}
		if (migrationProgress.LastUpdateDatetime == null)
		{
			throw new ArgumentNullException("LastUpdateDatetime", "Property is required for class MigrationProgress.");
		}
		string value = ProgressStatusValueConverter.ToJsonValue(migrationProgress.Status);
		writer.WriteString("status", value);
		writer.WritePropertyName("code_units_progress");
		JsonSerializer.Serialize(writer, migrationProgress.CodeUnitsProgress, jsonSerializerOptions);
		writer.WriteNumber("num_processed_code_units", migrationProgress.NumProcessedCodeUnits);
		writer.WriteNumber("num_all_code_units", migrationProgress.NumAllCodeUnits);
		writer.WriteString("last_update_datetime", migrationProgress.LastUpdateDatetime);
	}
}
