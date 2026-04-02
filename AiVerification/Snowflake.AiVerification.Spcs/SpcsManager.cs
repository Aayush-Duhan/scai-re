using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Snowflake.AiVerification.Models;
using Snowflake.AiVerification.Utils;
using Snowflake.Data.Client;
using Snowflake.DataMigrator.Core.DbExecutors;

namespace Snowflake.AiVerification.Spcs;

public class SpcsManager(IDbExecutor executor) : ISpcsManager
{
	private const string StatusColumnInServiceDescription = "status";

	public async Task<SpcsOperationResult> CreateService(string computePoolName, SnowflakeIdentifier serviceName, string specificationTemplate, Dictionary<string, object> specificationParameters)
	{
		try
		{
			string sql = $"CREATE SERVICE {serviceName.AsFullyQualifiedName} IN COMPUTE POOL {computePoolName} FROM SPECIFICATION_TEMPLATE \n$$\n{specificationTemplate}\n$$\n" + CreateUsingClause(specificationParameters);
			string text = await executor.ExecuteScalarAsync<string>(sql);
			return new SpcsOperationResult(SnowflakeMessagesInterpreter.ServiceCreationResultIndicatesSuccess(text), text);
		}
		catch (Exception ex)
		{
			SnowflakeDbException innermostSnowflakeDbException = ExceptionUtils.GetInnermostSnowflakeDbException(ex);
			if (innermostSnowflakeDbException != null)
			{
				return new SpcsOperationResult(ok: false, ((Exception)(object)innermostSnowflakeDbException).Message);
			}
			throw;
		}
	}

	public async Task<SpcsOperationResult> ExecuteJobService(string computePoolName, SnowflakeIdentifier jobName, string specificationTemplate, Dictionary<string, object> specificationParameters, string? queryWarehouse = null, bool isAsync = true)
	{
		try
		{
			string text = (string.IsNullOrEmpty(queryWarehouse) ? string.Empty : (" QUERY_WAREHOUSE = " + queryWarehouse));
			string text2 = " ASYNC = " + (isAsync ? "TRUE" : "FALSE");
			string sql = "EXECUTE JOB SERVICE IN COMPUTE POOL " + computePoolName + " FROM SPECIFICATION_TEMPLATE \n$$\n" + specificationTemplate + "\n$$\n" + CreateUsingClause(specificationParameters) + " NAME = " + jobName.AsFullyQualifiedName + text + text2;
			string text3 = await executor.ExecuteScalarAsync<string>(sql);
			return new SpcsOperationResult(SnowflakeMessagesInterpreter.ServiceCreationResultIndicatesSuccess(text3), text3);
		}
		catch (Exception ex)
		{
			SnowflakeDbException innermostSnowflakeDbException = ExceptionUtils.GetInnermostSnowflakeDbException(ex);
			if (innermostSnowflakeDbException != null)
			{
				return new SpcsOperationResult(ok: false, ((Exception)(object)innermostSnowflakeDbException).Message);
			}
			throw;
		}
	}

	public async Task<bool> WaitUntilServiceIsRunning(SnowflakeIdentifier serviceName, TimeSpan frequency)
	{
		while (true)
		{
			switch (await GetServiceStatus(serviceName))
			{
			case "RUNNING":
				return true;
			case "FAILED":
			case "DONE":
				return false;
			}
			await Task.Delay(frequency);
		}
	}

	public async Task<string> GetServiceStatus(SnowflakeIdentifier serviceName)
	{
		try
		{
			string sql = "DESCRIBE SERVICE " + serviceName.AsFullyQualifiedName;
			List<Dictionary<string, object>> list = await executor.ExecuteQueryAsync(sql);
			if (list.Count == 0)
			{
				return "UNKNOWN";
			}
			if (list[0].TryGetValue("status", out var value) && value is string result)
			{
				return result;
			}
			return "UNKNOWN";
		}
		catch
		{
			return "UNKNOWN";
		}
	}

	public async Task<SpcsOperationResult> DropServiceIfExists(SnowflakeIdentifier serviceName)
	{
		string sql = "DROP SERVICE IF EXISTS " + serviceName.AsFullyQualifiedName;
		string text = await executor.ExecuteScalarAsync<string>(sql);
		return new SpcsOperationResult(SnowflakeMessagesInterpreter.ServiceDeletionResultIndicatesSuccess(text), text);
	}

	private static string CreateUsingClause(Dictionary<string, object> specificationParameters)
	{
		if (specificationParameters.Count == 0)
		{
			return string.Empty;
		}
		IEnumerable<string> values = specificationParameters.Select<KeyValuePair<string, object>, string>((KeyValuePair<string, object> kvp) => (!(kvp.Value is string value)) ? (kvp.Key + " => $$" + JsonConvert.SerializeObject(kvp.Value) + "$$") : (kvp.Key + " => '" + JsonConvert.SerializeObject(value) + "'"));
		return "USING(" + string.Join(",", values) + ") ";
	}
}
