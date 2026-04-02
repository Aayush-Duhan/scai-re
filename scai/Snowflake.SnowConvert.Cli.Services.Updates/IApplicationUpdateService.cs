using System.Threading.Tasks;

namespace Snowflake.SnowConvert.Cli.Services.Updates;

public interface IApplicationUpdateService
{
	Task<UpdateInfo?> CheckForUpdatesAsync();
}
