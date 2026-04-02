using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.AiVerification.Jobs.Results;
using Snowflake.AiVerification.Models;
using Snowflake.AiVerification.Models.Job;
using Snowflake.AiVerification.Models.Status;
using Snowflake.DataMigrator.Core.Connectors.ConnectionStringBuilders;
using Snowflake.DataMigrator.Core.DbExecutors;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;

namespace Snowflake.AiVerification.Interfaces;

public interface IVerificationOrchestrator
{
	Task<OrchestrationResult> ExecuteVerificationJobAsync(SnowflakeConnectionStringBuilder connectionStringBuilder, JobStartingInfo jobInfo, Snowflake.AiVerification.Models.CodePaths codePaths, ILoggerFactory loggerFactory);

	Task<OrchestrationResult> ExecuteVerificationJobAsync(IDbExecutor executor, IExtendedFileTransferService fileTransferService, JobStartingInfo jobInfo, Snowflake.AiVerification.Models.CodePaths codePaths, SnowflakeConnectionStringBuilder connectionStringBuilder, ILoggerFactory? loggerFactory = null);

	Task<OrchestrationResult> LoadVerificationJobAsync(string jobId, SnowflakeConnectionStringBuilder connectionStringBuilder, string projectGuid, Snowflake.AiVerification.Models.CodePaths codePaths, List<CodeUnit> codeUnits, ILoggerFactory loggerFactory);

	Task<JobStatus?> GetJobStatusAsync(string jobId, string projectGuid);

	Task<OrchestrationResult> CancelJobAsync(string jobId, string projectGuid);

	Task<Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models.AiVerificationCapabilitiesResult?> GetCapabilitiesAsync(SnowflakeConnectionStringBuilder connectionStringBuilder, ILoggerFactory loggerFactory);
}
