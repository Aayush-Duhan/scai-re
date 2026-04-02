using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Snowflake.AiVerification.Models.Contracts;

[ExcludeFromCodeCoverage]
public class OutcomeNullableJsonConverter : JsonConverter<Outcome?>
{
	public override Outcome? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		Outcome? outcome = ((text == null) ? ((Outcome?)null) : OutcomeValueConverter.FromStringOrDefault(text));
		if (outcome.HasValue)
		{
			return outcome.Value;
		}
		throw new JsonException();
	}

	public override void Write(Utf8JsonWriter writer, Outcome? outcome, JsonSerializerOptions options)
	{
		writer.WriteStringValue(outcome.HasValue ? OutcomeValueConverter.ToJsonValue(outcome.Value).ToString() : "null");
	}
}
