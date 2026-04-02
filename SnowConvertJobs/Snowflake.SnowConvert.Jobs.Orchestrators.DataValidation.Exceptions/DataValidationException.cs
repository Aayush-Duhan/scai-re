using System;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation.Exceptions;

public class DataValidationException : ApplicationException
{
	public string UserFriendlyErrorMessage { get; set; }

	public DataValidationException(string userFriendlyErrorMessage, string? internalError = null)
	{
		UserFriendlyErrorMessage = userFriendlyErrorMessage;
		base._002Ector(internalError ?? userFriendlyErrorMessage);
	}
}
