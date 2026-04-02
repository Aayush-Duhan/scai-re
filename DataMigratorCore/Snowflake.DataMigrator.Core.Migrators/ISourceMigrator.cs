using System.Threading;
using System.Threading.Tasks;

namespace Snowflake.DataMigrator.Core.Migrators;

public interface ISourceMigrator
{
	Task MigrateAsync(CancellationToken cancellationToken = default(CancellationToken));
}
