using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;

public class JobResult<TResult>
{
	[JsonProperty(PropertyName = "ok", Required = Required.Always)]
	public bool Ok { get; set; }

	[JsonProperty(PropertyName = "data", NullValueHandling = NullValueHandling.Ignore)]
	public TResult? Data { get; set; }

	[JsonProperty(PropertyName = "error", NullValueHandling = NullValueHandling.Ignore)]
	public JobError? Error { get; set; }

	[JsonProperty(PropertyName = "warning", NullValueHandling = NullValueHandling.Ignore)]
	public string? Warning { get; set; }

	private JobResult()
	{
	}

	public static JobResult<TResult> Success(TResult data, string? warning = null)
	{
		return new JobResult<TResult>
		{
			Ok = true,
			Data = data,
			Warning = warning
		};
	}

	public static JobResult<TResult> Failure(JobErrorKind kind, string message = "", Dictionary<string, object>? details = null)
	{
		return new JobResult<TResult>
		{
			Ok = false,
			Error = new JobError
			{
				Kind = kind,
				Message = message,
				Details = details
			}
		};
	}

	public bool TryGetData([NotNullWhen(true)] out TResult? data)
	{
		if (!Ok || Data == null)
		{
			data = default(TResult);
			return false;
		}
		data = Data;
		return true;
	}

	public string GetDetailedErrorMessage(string operationName = "Operation")
	{
		if (Error == null)
		{
			return operationName + " failed without error details.";
		}
		string text = $"{operationName} failed [{Error.Kind}]: {Error.Message}";
		Dictionary<string, object> details = Error.Details;
		if (details != null && details.Count > 0)
		{
			string text2 = string.Join("\n  ", Error.Details.Select<KeyValuePair<string, object>, string>((KeyValuePair<string, object> detail) => $"{detail.Key}: {detail.Value}"));
			text = text + "\nDetails:\n  " + text2;
		}
		return text;
	}
}
