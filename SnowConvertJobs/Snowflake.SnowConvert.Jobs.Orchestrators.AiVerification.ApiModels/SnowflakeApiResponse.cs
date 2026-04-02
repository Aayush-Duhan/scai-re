using System;
using System.Diagnostics.CodeAnalysis;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.ApiModels;

[Serializable]
[ExcludeFromCodeCoverage]
public class SnowflakeApiResponse<T> where T : class
{
	public SnowflakeErrorResponse? ErrorInfo { get; set; }

	public T? Data { get; set; }

	public bool IsSuccessResponse => ErrorInfo == null;

	public static SnowflakeApiResponse<T> CreateSuccess(T data)
	{
		return new SnowflakeApiResponse<T>
		{
			Data = data
		};
	}

	public static SnowflakeApiResponse<T> FromError(SnowflakeErrorResponse errorInfo)
	{
		return new SnowflakeApiResponse<T>
		{
			ErrorInfo = errorInfo
		};
	}
}
