using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Snowflake.AiVerification.Models.Contracts;

[ExcludeFromCodeCoverage]
public class ProgressStatusNullableJsonConverter : JsonConverter<ProgressStatus?>
{
	public override ProgressStatus? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		ProgressStatus? progressStatus = ((text == null) ? ((ProgressStatus?)null) : ProgressStatusValueConverter.FromStringOrDefault(text));
		if (progressStatus.HasValue)
		{
			return progressStatus.Value;
		}
		throw new JsonException();
	}

	public override void Write(Utf8JsonWriter writer, ProgressStatus? progressStatus, JsonSerializerOptions options)
	{
		writer.WriteStringValue(progressStatus.HasValue ? ProgressStatusValueConverter.ToJsonValue(progressStatus.Value).ToString() : "null");
	}
}
