using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Snowflake.AiVerification.Models.Contracts;

[ExcludeFromCodeCoverage]
public class EvalNullableJsonConverter : JsonConverter<Eval?>
{
	public override Eval? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		Eval? eval = ((text == null) ? ((Eval?)null) : EvalValueConverter.FromStringOrDefault(text));
		if (eval.HasValue)
		{
			return eval.Value;
		}
		throw new JsonException();
	}

	public override void Write(Utf8JsonWriter writer, Eval? eval, JsonSerializerOptions options)
	{
		writer.WriteStringValue(eval.HasValue ? EvalValueConverter.ToJsonValue(eval.Value).ToString() : "null");
	}
}
