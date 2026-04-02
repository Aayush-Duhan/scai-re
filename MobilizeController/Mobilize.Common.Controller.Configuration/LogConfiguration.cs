using Mobilize.Common.Utils.LoggerUtils;

namespace Mobilize.Common.Controller.Configuration;

public class LogConfiguration
{
	public static readonly LogConfiguration Default = new LogConfiguration(LogLevel.Error, addTimestampToLogEntries: true);

	public LogLevel MinimumEventRaisingLevel { get; }

	public LogLevel? MinimumConsoleLevel { get; }

	public bool AddTimestampToLogEntries { get; }

	public LogConfiguration(LogLevel minimumEventRaisingLevel, bool addTimestampToLogEntries, LogLevel? minimumConsoleLevel = null)
	{
		MinimumEventRaisingLevel = minimumEventRaisingLevel;
		MinimumConsoleLevel = minimumConsoleLevel;
		AddTimestampToLogEntries = addTimestampToLogEntries;
	}
}
