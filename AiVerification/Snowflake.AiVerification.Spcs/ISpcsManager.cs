using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Snowflake.AiVerification.Models;

namespace Snowflake.AiVerification.Spcs;

public interface ISpcsManager
{
	Task<SpcsOperationResult> CreateService(string computePoolName, SnowflakeIdentifier serviceName, string specificationTemplate, Dictionary<string, object> specificationParameters);

	Task<SpcsOperationResult> ExecuteJobService(string computePoolName, SnowflakeIdentifier jobName, string specificationTemplate, Dictionary<string, object> specificationParameters, string? queryWarehouse = null, bool isAsync = true);

	Task<string> GetServiceStatus(SnowflakeIdentifier serviceName);

	Task<SpcsOperationResult> DropServiceIfExists(SnowflakeIdentifier serviceName);

	Task<bool> WaitUntilServiceIsRunning(SnowflakeIdentifier serviceName, TimeSpan frequency);
}
