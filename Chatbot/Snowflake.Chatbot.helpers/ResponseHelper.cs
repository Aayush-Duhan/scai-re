using System.Collections.Generic;
using Snowflake.SmaDataSource.models;

namespace Snowflake.Chatbot.helpers;

public static class ResponseHelper
{
	public static IpcResponse CreateResponse(string status, string message, Dictionary<string, object?>[]? data = null)
	{
		return new IpcResponse
		{
			Status = status,
			Message = message,
			Data = data
		};
	}
}
