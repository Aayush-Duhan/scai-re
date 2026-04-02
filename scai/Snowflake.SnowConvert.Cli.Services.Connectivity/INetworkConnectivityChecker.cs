using System.Threading;
using System.Threading.Tasks;

namespace Snowflake.SnowConvert.Cli.Services.Connectivity;

public interface INetworkConnectivityChecker
{
	Task<bool> IsInternetAvailableAsync(CancellationToken cancellationToken = default(CancellationToken));
}
