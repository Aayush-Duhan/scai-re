using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Jobs.Infrastructure.Utils;
using Snowflake.SnowConvert.Results;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands;

public abstract class SimpleCommandBase<TSettings> : CommandBase<TSettings> where TSettings : CommandSettings
{
	protected SimpleCommandBase(CommandDependencies dependencies)
		: base(dependencies)
	{
	}

	protected abstract Task<Result> ExecuteCommandAsync(CommandContext context, TSettings settings, CancellationToken cancellationToken);

	protected virtual object GetTelemetryPayloadForStartedEvent(TSettings settings)
	{
		return new { };
	}

	protected virtual object GetTelemetryPayloadForCompletedEvent(TSettings settings, Result result)
	{
		return new { };
	}

	public sealed override async Task<int> ExecuteAsync(CommandContext context, TSettings settings, CancellationToken cancellationToken)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		int result;
		try
		{
			_ = 2;
			try
			{
				if (!ValidateTermsAndConditionsIfRequired())
				{
					result = 1;
				}
				else
				{
					bool flag = await NetworkConnectivityChecker.IsInternetAvailableAsync(CancellationToken.None);
					if (!flag && !SupportsOfflineMode)
					{
						DisplayAndLogError(Result.CreateError("INT0004"));
						result = 1;
					}
					else if (!ValidateNoUnknownArguments(context))
					{
						result = 1;
					}
					else if (!ValidateProjectIfRequired())
					{
						result = 1;
					}
					else if (!flag)
					{
						if (HandleOfflineMode())
						{
							goto IL_01c1;
						}
						result = 1;
					}
					else
					{
						bool flag2 = RequiresSnowflakeAuthentication;
						if (flag2)
						{
							flag2 = !(await ResolveSnowflakeConnectionAsync(settings));
						}
						if (!flag2)
						{
							goto IL_01c1;
						}
						result = 1;
					}
				}
				goto end_IL_004a;
				IL_01c1:
				TrackStartedEvent(settings);
				Logger.LogDebug("Executing {CommandName}", CommandName);
				Result result2 = await ExecuteCommandAsync(context, settings, cancellationToken);
				stopwatch.Stop();
				if (result2.Ok)
				{
					TrackCompletedEvent(settings, result2, stopwatch.ElapsedMilliseconds, success: true);
					result = 0;
				}
				else
				{
					TrackCompletedEvent(settings, result2, stopwatch.ElapsedMilliseconds, success: false, result2.Error?.Code, null, result2.Error?.Message);
					DisplayAndLogError(result2.Error, CommandName);
					result = 1;
				}
				end_IL_004a:;
			}
			catch (Exception ex)
			{
				stopwatch.Stop();
				TrackCompletedEventOnException(settings, stopwatch.ElapsedMilliseconds, ex);
				DisplayAndLogError(ex, CommandName);
				result = 1;
			}
		}
		finally
		{
			CleanupLogsAndDisplayLogFileLocation();
			await TelemetryService.FlushAsync();
		}
		return result;
	}

	private void TrackStartedEvent(TSettings settings)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		object telemetryPayloadForStartedEvent = GetTelemetryPayloadForStartedEvent(settings);
		MergePayload(dictionary, telemetryPayloadForStartedEvent);
		TelemetryService.TrackEvent(CommandName + "Started", dictionary);
	}

	private void TrackCompletedEvent(TSettings settings, Result result, long durationMs, bool success, string? errorCode = null, string? errorType = null, string? errorMessage = null)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>
		{
			["Success"] = success,
			["Duration"] = durationMs
		};
		if (!success)
		{
			if (!string.IsNullOrEmpty(errorCode))
			{
				dictionary["ErrorCode"] = errorCode;
			}
			if (!string.IsNullOrEmpty(errorType))
			{
				dictionary["ErrorType"] = errorType;
			}
			if (!string.IsNullOrEmpty(errorMessage))
			{
				dictionary["ErrorMessage"] = ErrorMessageSanitizer.Sanitize(errorMessage);
			}
		}
		object telemetryPayloadForCompletedEvent = GetTelemetryPayloadForCompletedEvent(settings, result);
		MergePayload(dictionary, telemetryPayloadForCompletedEvent);
		TelemetryService.TrackEvent(CommandName + "Completed", dictionary);
	}

	private void TrackCompletedEventOnException(TSettings settings, long durationMs, Exception ex)
	{
		Dictionary<string, object> data = new Dictionary<string, object>
		{
			["Success"] = false,
			["Duration"] = durationMs,
			["ErrorType"] = ex.GetType().Name,
			["ErrorMessage"] = ErrorMessageSanitizer.Sanitize(ex.Message)
		};
		TelemetryService.TrackEvent(CommandName + "Completed", data);
	}

	private static void MergePayload(Dictionary<string, object> target, object source)
	{
		if (source == null)
		{
			return;
		}
		PropertyInfo[] properties = source.GetType().GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			object value = propertyInfo.GetValue(source);
			if (value != null)
			{
				target[propertyInfo.Name] = value;
			}
		}
	}
}
