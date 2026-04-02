using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Snowflake.SnowConvert.Databases.Abstractions.Models.CloudDataMigration;
using Snowflake.SnowConvertDesktop.Common.Utils;

namespace Snowflake.SnowConvert.Databases.Abstractions.Operations;

public interface ICloudDataMigrationOperations : IOperationsContext
{
	Task<MaybeError<string>> StartDataMigrationServiceIfNeeded(string computePoolName, string? warehouseName);

	Task CreateWorkflow(string workflowName, SourceDialect sourcePlatform, CloudDataMigrationConfigDto workflowConfiguration, CancellationToken cancellationToken = default(CancellationToken));

	Task<DataMigrationWorkflow?> GetWorkflowState(string workflowName);

	Task<List<TablePartitionProgress>> GetTablePartitionProgressAsync(string workflowName);

	Task WaitForProgressViewToBeReady(CancellationToken? cancellationToken = null);
}
