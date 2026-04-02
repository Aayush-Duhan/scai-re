using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.DbExecutors;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;

namespace Snowflake.SnowConvert.Jobs.Services;

public static class MigrationsCapabilitiesService
{
	public static async Task<AiVerificationCapabilitiesResult?> GetAiVerificationCapabilitiesAsync(IDbExecutor executor, ILogger logger)
	{
		try
		{
			List<Dictionary<string, object>> list = await executor.ExecuteQueryAsync("SELECT SYSTEM$GET_MIGRATIONS_CAPABILITIES() as capabilities");
			if (list.Count == 0)
			{
				logger.LogWarning("No capabilities data returned from Snowflake");
				return null;
			}
			Dictionary<string, object> source = list[0];
			try
			{
				string text = source.FirstOrDefault((KeyValuePair<string, object> kvp) => kvp.Key.Equals("capabilities", StringComparison.OrdinalIgnoreCase)).Value?.ToString();
				if (string.IsNullOrWhiteSpace(text))
				{
					logger.LogWarning("Capabilities column '{ColumnName}' not found or is empty", "capabilities");
					return null;
				}
				using JsonDocument jsonDocument = JsonDocument.Parse(text);
				if (!jsonDocument.RootElement.TryGetProperty("ai_verifications", out var value))
				{
					logger.LogWarning("Property '{PropertyName}' not found in capabilities JSON", "ai_verifications");
					return null;
				}
				return value.Deserialize<AiVerificationCapabilitiesResult>();
			}
			catch (JsonException exception)
			{
				logger.LogError(exception, "Failed to parse capabilities JSON");
				return null;
			}
		}
		catch (Exception exception2)
		{
			logger.LogError(exception2, "Error retrieving capabilities from Snowflake");
			return null;
		}
	}

	public static async Task<string?> GetModelNameAsync(IDbExecutor executor, ILogger logger)
	{
		try
		{
			AiVerificationCapabilitiesResult aiVerificationCapabilitiesResult = await GetAiVerificationCapabilitiesAsync(executor, logger);
			if (aiVerificationCapabilitiesResult == null)
			{
				logger.LogWarning("AI verification capabilities not available");
				return null;
			}
			string text = aiVerificationCapabilitiesResult?.Model;
			if (string.IsNullOrWhiteSpace(text))
			{
				logger.LogWarning("Model name not available in AI verification capabilities");
				return null;
			}
			if (text.StartsWith("cortex/", StringComparison.OrdinalIgnoreCase))
			{
				text = text.Substring("cortex/".Length);
			}
			logger.LogInformation("Using AI model: {ModelName}", text);
			return text;
		}
		catch (Exception exception)
		{
			logger.LogError(exception, "Error retrieving model name from capabilities");
			return null;
		}
	}

	public static async Task<bool> IsEtlVerificationEnabledAsync(IDbExecutor executor, ILogger logger)
	{
		try
		{
			List<Dictionary<string, object>> list = await executor.ExecuteQueryAsync("SHOW PARAMETERS LIKE 'ENABLE_MIGRATION_AI_ETL_VERIFICATION'");
			if (list.Count == 0)
			{
				logger.LogWarning("Parameter ENABLE_MIGRATION_AI_ETL_VERIFICATION not found - ETL verification not supported");
				return false;
			}
			if (!list[0].TryGetValue("value", out var value) || value == null)
			{
				logger.LogWarning("Parameter value column not found or null - ETL verification not supported");
				return false;
			}
			string text = value.ToString()?.Trim().ToLowerInvariant();
			bool flag = text == "true";
			logger.LogInformation("ENABLE_MIGRATION_AI_ETL_VERIFICATION = {Value} (enabled: {IsEnabled})", text, flag);
			return flag;
		}
		catch (Exception exception)
		{
			logger.LogError(exception, "Error checking ETL verification parameter");
			return false;
		}
	}
}
