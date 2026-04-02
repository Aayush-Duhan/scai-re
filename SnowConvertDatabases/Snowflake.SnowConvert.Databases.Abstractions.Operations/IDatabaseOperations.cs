using System.Threading;
using System.Threading.Tasks;
using Snowflake.SnowConvertDesktop.Common.Utils;

namespace Snowflake.SnowConvert.Databases.Abstractions.Operations;

public interface IDatabaseOperations : IOperationsContext
{
	DbType DatabaseType { get; }

	Task<MaybeError<string>> TestConnectionAsync(CancellationToken ct = default(CancellationToken));
}
