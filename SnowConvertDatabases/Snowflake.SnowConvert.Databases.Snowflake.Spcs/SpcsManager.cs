using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Snowflake.Data.Client;
using Snowflake.DataMigrator.Core.DbExecutors;
using Snowflake.SnowConvert.Databases.Snowflake.Models;
using Snowflake.SnowConvert.Databases.Utils;

namespace Snowflake.SnowConvert.Databases.Snowflake.Spcs;

public class SpcsManager(IDbExecutor executor) : ISpcsManager
{
	private const string StatusColumnInServiceDescription = "status";

	public async Task<SpcsOperationResult> CreateService(string computePoolName, SnowflakeIdentifier serviceName, string specificationTemplate, Dictionary<string, object> specificationParameters, string? queryWarehouse = null, bool ifNotExists = false)
	{
		try
		{
			string value = (ifNotExists ? " IF NOT EXISTS " : "");
			string text = (string.IsNullOrEmpty(queryWarehouse) ? string.Empty : (" QUERY_WAREHOUSE = " + queryWarehouse));
			string sql = $"CREATE SERVICE {value} {serviceName.AsFullyQualifiedName} IN COMPUTE POOL {computePoolName} FROM SPECIFICATION_TEMPLATE \n$$\n{specificationTemplate}\n$$\n" + CreateUsingClause(specificationParameters) + text;
			string text2 = await executor.ExecuteScalarAsync<string>(sql);
			return new SpcsOperationResult(ServiceCreationResultIndicatesSuccess(text2), text2);
		}
		catch (Exception ex)
		{
			SnowflakeDbException innermostSnowflakeDbException = ExceptionUtils.GetInnermostSnowflakeDbException(ex);
			if (innermostSnowflakeDbException != null)
			{
				return new SpcsOperationResult(ok: false, innermostSnowflakeDbException.Message);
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
			return new SpcsOperationResult(ServiceCreationResultIndicatesSuccess(text3), text3);
		}
		catch (Exception ex)
		{
			SnowflakeDbException innermostSnowflakeDbException = ExceptionUtils.GetInnermostSnowflakeDbException(ex);
			if (innermostSnowflakeDbException != null)
			{
				return new SpcsOperationResult(ok: false, innermostSnowflakeDbException.Message);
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
		return new SpcsOperationResult(ServiceDeletionResultIndicatesSuccess(text), text);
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

	private static bool ServiceCreationResultIndicatesSuccess(string? result)
	{
		if (result == null)
		{
			return false;
		}
		if (!result.StartsWith("Started") && !result.EndsWith("successfully created."))
		{
			return result.Contains("statement succeeded.");
		}
		return true;
	}

	private static bool ServiceDeletionResultIndicatesSuccess(string? result)
	{
		if (result == null)
		{
			return false;
		}
		if (!result.StartsWith("Drop statement executed successfully"))
		{
			return result.EndsWith("successfully dropped.");
		}
		return true;
	}
}
