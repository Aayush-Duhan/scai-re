using Mobilize.Common.TelemetryMonitor.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Mobilize.Common.TelemetryMonitor.Utils;

public static class RobustDeserializer
{
	public static ExceptionEvent DeserializeExceptionEvent(string json)
	{
		JObject jObject = JObject.Parse(json);
		AddMissingProperties(jObject["Exception"]);
		return JsonConvert.DeserializeObject<ExceptionEvent>(jObject.ToString());
	}

	private static void AddMissingProperties(JToken exceptionToken)
	{
		if (exceptionToken is JObject jObject)
		{
			SetMissingPropertyToNull(jObject, "ExceptionMethod");
			SetMissingProperty(jObject, "RemoteStackIndex", 0);
			SetMissingProperty(jObject, "ClassName", string.Empty);
			SetMissingProperty(jObject, "HelpURL", string.Empty);
			SetMissingProperty(jObject, "StackTraceString", string.Empty);
			SetMissingProperty(jObject, "RemoteStackTraceString", string.Empty);
			AddMissingProperties(jObject["InnerException"]);
		}
	}

	private static void SetMissingProperty(JObject obj, string propertyName, object propertyValue)
	{
		if (!obj.ContainsKey(propertyName))
		{
			obj[propertyName] = JToken.FromObject(propertyValue);
		}
	}

	private static void SetMissingPropertyToNull(JObject obj, string propertyName)
	{
		if (!obj.ContainsKey(propertyName))
		{
			obj[propertyName] = JValue.CreateNull();
		}
	}
}
