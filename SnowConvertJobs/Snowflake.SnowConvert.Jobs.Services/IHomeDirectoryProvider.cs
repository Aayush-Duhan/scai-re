namespace Snowflake.SnowConvert.Jobs.Services;

public interface IHomeDirectoryProvider
{
	string? ResolveHomeDirectory();
}
