using System.Diagnostics.CodeAnalysis;
using Snowflake.SnowConvert.Jobs.Infrastructure.Abstractions;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration;

[ExcludeFromCodeCoverage]
public class DataMigrationServer : JobServerBase<DataMigrationOptions, DataMigrationResult, DataMigrationStateData>
{
	public override string Prefix => "dataMigration";

	public DataMigrationServer(IDataMigrationOrchestrator dataMigrationOrchestrator)
		: base((IJobOrchestrator<DataMigrationOptions, DataMigrationResult, DataMigrationStateData>)dataMigrationOrchestrator)
	{
	}
}
