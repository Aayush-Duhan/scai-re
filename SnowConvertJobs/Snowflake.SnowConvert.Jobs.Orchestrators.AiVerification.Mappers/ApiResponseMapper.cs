using System.Collections.Generic;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.ApiModels;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Mappers;

public static class ApiResponseMapper
{
	public static JobError MapSnowflakeErrorToJobError(SnowflakeErrorResponse? error)
	{
		if (error == null)
		{
			return new JobError
			{
				Kind = JobErrorKind.Unexpected,
				Message = "Unknown error occurred"
			};
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		if (!string.IsNullOrEmpty(error.Code))
		{
			dictionary["code"] = error.Code;
		}
		if (!string.IsNullOrEmpty(error.RequestId))
		{
			dictionary["requestId"] = error.RequestId;
		}
		if (!string.IsNullOrEmpty(error.ErrorCode))
		{
			dictionary["errorCode"] = error.ErrorCode;
		}
		return new JobError
		{
			Kind = DetermineErrorKind(error),
			Message = (error.Message ?? "Unknown error"),
			Details = ((dictionary.Count > 0) ? dictionary : null)
		};
	}

	public static JobResult<T> ToJobResult<T>(SnowflakeApiResponse<T> response) where T : class
	{
		if (response.IsSuccessResponse && response.Data != null)
		{
			return JobResult<T>.Success(response.Data);
		}
		JobError jobError = MapSnowflakeErrorToJobError(response.ErrorInfo);
		return JobResult<T>.Failure(jobError.Kind, jobError.Message, jobError.Details);
	}

	private static JobErrorKind DetermineErrorKind(SnowflakeErrorResponse error)
	{
		string code = error.Code?.ToUpperInvariant() ?? string.Empty;
		string errorCode = error.ErrorCode?.ToUpperInvariant() ?? string.Empty;
		string message = error.Message?.ToUpperInvariant() ?? string.Empty;
		if (IsAuthenticationError(code, errorCode, message))
		{
			return JobErrorKind.Authentication;
		}
		if (IsConnectionError(code, errorCode, message))
		{
			return JobErrorKind.Connection;
		}
		if (IsConfigurationError(message))
		{
			return JobErrorKind.Configuration;
		}
		return JobErrorKind.Unexpected;
	}

	private static bool IsAuthenticationError(string code, string errorCode, string message)
	{
		if (!code.Contains("AUTH") && !errorCode.Contains("AUTH") && !message.Contains("AUTHENTICATION") && !message.Contains("UNAUTHORIZED"))
		{
			return message.Contains("INCORRECT USERNAME OR PASSWORD");
		}
		return true;
	}

	private static bool IsConnectionError(string code, string errorCode, string message)
	{
		if (!code.Contains("CONNECTION") && !(code == "HTTPERROR") && !errorCode.Contains("CONNECTION") && !message.Contains("UNABLE TO CONNECT"))
		{
			return message.Contains("CONNECTION FAILED");
		}
		return true;
	}

	private static bool IsConfigurationError(string message)
	{
		if (!message.Contains("DOES NOT EXIST") && !message.Contains("NOT FOUND") && !message.Contains("NOT AUTHORIZED"))
		{
			return message.Contains("INSUFFICIENT PRIVILEGES");
		}
		return true;
	}
}
