using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Snowflake.AiVerification.Models.Status.Raw;

public class SingleOrArrayConverter<T> : JsonConverter
{
	public override bool CanConvert(Type objectType)
	{
		if (!(objectType == typeof(List<T>)))
		{
			if (objectType.IsGenericType)
			{
				return objectType.GetGenericTypeDefinition() == typeof(List<>);
			}
			return false;
		}
		return true;
	}

	public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
	{
		JToken jToken = JToken.Load(reader);
		if (jToken.Type == JTokenType.Null)
		{
			return null;
		}
		if (jToken.Type == JTokenType.Array)
		{
			return jToken.ToObject<List<T>>();
		}
		T val = jToken.ToObject<T>();
		if (val is string value && string.IsNullOrEmpty(value))
		{
			return new List<T>();
		}
		if (val != null)
		{
			return new List<T> { val };
		}
		return null;
	}

	public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
	{
		if (value == null)
		{
			writer.WriteNull();
			return;
		}
		List<T> list = (List<T>)value;
		if (list.Count == 0)
		{
			writer.WriteStartArray();
			writer.WriteEndArray();
		}
		else if (list.Count == 1)
		{
			serializer.Serialize(writer, list[0]);
		}
		else
		{
			serializer.Serialize(writer, list);
		}
	}
}
