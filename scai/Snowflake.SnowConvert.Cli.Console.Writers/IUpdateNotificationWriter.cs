using Snowflake.SnowConvert.Cli.Services.Updates;

namespace Snowflake.SnowConvert.Cli.Console.Writers;

public interface IUpdateNotificationWriter
{
	void WriteUpdateNotification(UpdateInfo updateInfo, string currentVersion);
}
