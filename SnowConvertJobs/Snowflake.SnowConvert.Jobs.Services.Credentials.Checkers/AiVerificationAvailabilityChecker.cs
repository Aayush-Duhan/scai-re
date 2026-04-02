using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.DbExecutors;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Core;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Snowflake.SnowConvertDesktop.Common.Utils;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.Checkers;

public class AiVerificationAvailabilityChecker(ILoggerFactory loggerFactory) : IAiVerificationAvailabilityChecker
{
	public async Task<MaybeError<string>> CheckAiVerificationAvailabilityAsync(DbCredentials credentials)
	{
		ILogger<AiVerificationAvailabilityChecker> logger = loggerFactory.CreateLogger<AiVerificationAvailabilityChecker>();
		try
		{
			if (credentials.DbType != DbType.Snowflake)
			{
				return MaybeError<string>.Failure("Invalid database type. AI verification is only available for Snowflake.");
			}
			string connectionString = await credentials.ToConnectionString();
			IExecutorProvider executorProvider = new ExecutorProvider(DbType.Snowflake, loggerFactory);
			IDbExecutor executor = executorProvider.GetOrCreateExecutorAsync(connectionString);
			logger.LogDebug("Retrieving model from capabilities API");
			string model = await MigrationsCapabilitiesService.GetModelNameAsync(executor, logger);
			if (string.IsNullOrEmpty(model))
			{
				return MaybeError<string>.Failure("Could not retrieve model information from capabilities API. AI verification may not be available in this account.");
			}
			string sql = "\n                SELECT \n                    CASE \n                        WHEN TRY_CAST(snowflake.cortex.complete('" + model + "', 'test') AS VARCHAR) IS NOT NULL THEN TRUE\n                        ELSE FALSE\n                    END AS CORTEX_FUNCTIONAL\n            ";
			List<Dictionary<string, object>> list = await executor.ExecuteQueryAsync(sql);
			if (list.Count == 0 || list[0].Count == 0)
			{
				return MaybeError<string>.Failure("Cortex Complete function or model '" + model + "' is not available in this Snowflake account.");
			}
			if (!list[0].TryGetValue("CORTEX_FUNCTIONAL", out var value))
			{
				return MaybeError<string>.Failure("Cortex Complete function or model '" + model + "' is not available in this Snowflake account.");
			}
			if (!((value is bool flag) ? flag : (value is string value2 && bool.TryParse(value2, out var result) && result)))
			{
				return MaybeError<string>.Failure("Cortex Complete function or model '" + model + "' is not available in this Snowflake account.");
			}
			return MaybeError<string>.NoError();
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "Error checking AI verification availability: {Message}", ex.Message);
			string text = ex.Message.ToLower();
			if (text.Contains("cortex") || text.Contains("claude") || text.Contains("function") || text.Contains("not found") || text.Contains("does not exist"))
			{
				return MaybeError<string>.Failure("Cortex Complete function or specified model is not available in this Snowflake account.");
			}
			return MaybeError<string>.Failure("Error checking AI verification availability: " + ex.Message);
		}
	}
}
