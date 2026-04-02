using System;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Snowflake.DataMigrator.Core.Infrastructure;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration.Models;

public class MigrationSettingsConverter : JsonConverter<MigrationSettings>
{
	public override MigrationSettings ReadJson(JsonReader reader, Type objectType, MigrationSettings? existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		JObject jObject = JObject.Load(reader);
		string text = (jObject["platform"] ?? jObject["Platform"])?.Value<string>()?.ToLowerInvariant();
		JsonSerializer serializer2 = CreateSafeSerializer(serializer);
		if (!(text == "redshift"))
		{
			if (text == "sqlserver")
			{
				return DeserializeOrThrow<MigrationSettings>(jObject, serializer2);
			}
			return DeserializeOrThrow<MigrationSettings>(jObject, serializer2, text);
		}
		return DeserializeOrThrow<RedshiftMigrationSettings>(jObject, serializer2);
	}

	public override void WriteJson(JsonWriter writer, MigrationSettings? value, JsonSerializer serializer)
	{
		if (value == null)
		{
			writer.WriteNull();
			return;
		}
		JsonSerializer jsonSerializer = CreateSafeSerializer(serializer);
		JObject.FromObject(value, jsonSerializer).WriteTo(writer);
	}

	private static JsonSerializer CreateSafeSerializer(JsonSerializer serializer)
	{
		return JsonSerializer.Create(new JsonSerializerSettings
		{
			Converters = serializer.Converters.Where((JsonConverter c) => c.GetType() != typeof(MigrationSettingsConverter)).ToList()
		});
	}

	private static T DeserializeOrThrow<T>(JObject jsonObject, JsonSerializer serializer, string? platform = null) where T : MigrationSettings
	{
		T? val = jsonObject.ToObject<T>(serializer);
		if (val == null)
		{
			string name = typeof(T).Name;
			throw new JsonSerializationException((platform != null) ? ("Failed to deserialize " + name + " for platform: " + platform) : ("Failed to deserialize " + name));
		}
		return val;
	}
}
