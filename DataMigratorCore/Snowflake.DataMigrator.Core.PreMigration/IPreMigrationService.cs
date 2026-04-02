using System.Threading.Tasks;

namespace Snowflake.DataMigrator.Core.PreMigration;

public interface IPreMigrationService
{
	Task<bool> RunHandlersAsync();
}
