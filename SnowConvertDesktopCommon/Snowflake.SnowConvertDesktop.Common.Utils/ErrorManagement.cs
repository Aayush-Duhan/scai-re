using System;
using System.Threading.Tasks;

namespace Snowflake.SnowConvertDesktop.Common.Utils;

public static class ErrorManagement
{
	public static async Task<T> Retry<T>(Func<Task<(bool, T)>> action, T valueAfterFailedRetries, int maxTimes = 3, int minTimeBeforeRetry = 1000, Predicate<T>? assertion = null)
	{
		if (maxTimes == 0)
		{
			return valueAfterFailedRetries;
		}
		try
		{
			var (flag, val) = await action();
			if (!flag || (assertion != null && !assertion(val)))
			{
				throw new Exception("Action did not succeed, a retry is needed.");
			}
			return val;
		}
		catch (Exception)
		{
			await Task.Delay(minTimeBeforeRetry);
			return await Retry(action, valueAfterFailedRetries, maxTimes - 1, minTimeBeforeRetry * 2, assertion);
		}
	}

	public static Task<bool> Retry(Func<Task<bool>> action, int maxTimes = 3, int minTimeBeforeRetry = 1000)
	{
		return Retry(async delegate
		{
			bool flag = await action();
			return (flag, flag);
		}, valueAfterFailedRetries: false, maxTimes, minTimeBeforeRetry, (bool result) => result);
	}
}
