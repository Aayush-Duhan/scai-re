using System.Threading.Tasks;
using Snowflake.DataMigrator.Core.Infrastructure;

namespace Snowflake.DataMigrator.Core;

public interface IMigrationOrchestrator
{
	Task ExecuteAsync(MigrationSettings settings);
}
