using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration;

public interface IDataMigrationOrchestrator : IJobOrchestrator<DataMigrationOptions, DataMigrationResult, DataMigrationStateData>
{
}
