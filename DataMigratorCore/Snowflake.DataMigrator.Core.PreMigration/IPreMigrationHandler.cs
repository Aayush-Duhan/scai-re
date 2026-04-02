using System.Threading.Tasks;

namespace Snowflake.DataMigrator.Core.PreMigration;

public interface IPreMigrationHandler
{
	string Name { get; }

	string? Error { get; }

	PreMigrationHandlerStatus Status { get; }

	Task RunAsync();
}
