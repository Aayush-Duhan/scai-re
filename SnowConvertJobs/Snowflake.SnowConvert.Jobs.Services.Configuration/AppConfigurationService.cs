using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;

namespace Snowflake.SnowConvert.Jobs.Services.Configuration;

public class AppConfigurationService
{
	public virtual List<string> GetDefaultSettingsSchemaPaths()
	{
		int num = 2;
		List<string> list = new List<string>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<string> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = "SettingsSchemas";
		num2++;
		span[num2] = Path.Combine("..", "SettingsSchemas");
		return list;
	}
}
