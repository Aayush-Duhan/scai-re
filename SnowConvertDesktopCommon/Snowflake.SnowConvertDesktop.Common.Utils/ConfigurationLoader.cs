using Microsoft.Extensions.Configuration;

namespace Snowflake.SnowConvertDesktop.Common.Utils;

public static class ConfigurationLoader
{
	public static T Load<T>(string env, string settingsFileName = "appsettings")
	{
		return new ConfigurationBuilder().AddJsonFile(settingsFileName + ".json", optional: false, reloadOnChange: true).AddJsonFile(settingsFileName + "." + env + ".json", optional: true, reloadOnChange: true).Build()
			.Get<T>();
	}

	public static T LoadSection<T>(string env, string sectionName, string settingsFileName = "appsettings")
	{
		return new ConfigurationBuilder().AddJsonFile(settingsFileName + ".json", optional: false, reloadOnChange: true).AddJsonFile(settingsFileName + "." + env + ".json", optional: true, reloadOnChange: true).Build()
			.GetSection(sectionName)
			.Get<T>();
	}
}
