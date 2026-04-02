using System;
using System.IO;

namespace Snowflake.SnowConvert.Results.Extensions;

public static class ErrorsLocalization
{
	public static void Configure(string localizationPath = "Resources/Localization/Errors")
	{
		Result.ConfigureLocalization(new NestedJsonStringLocalizer(Path.Combine(AppContext.BaseDirectory, localizationPath)));
	}
}
