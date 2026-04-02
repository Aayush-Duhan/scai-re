namespace Snowflake.SnowConvert.Cli.Services.Updates;

public interface IPlatformUtils
{
	string GetOsPlatformPath();

	string GetMetadataFileName();

	bool IsMacOS();

	bool IsWindows();

	bool IsLinux();
}
