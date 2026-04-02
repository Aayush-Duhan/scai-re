using System;

namespace Snowflake.DataMigrator.Core.Infrastructure;

public interface IOperatingSystemService
{
	bool IsMacOS => OperatingSystem.IsMacOS();

	bool IsWindows => OperatingSystem.IsWindows();
}
