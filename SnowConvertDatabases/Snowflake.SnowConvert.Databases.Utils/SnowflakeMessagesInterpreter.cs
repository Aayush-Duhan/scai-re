namespace Snowflake.SnowConvert.Databases.Utils;

public static class SnowflakeMessagesInterpreter
{
	public static bool ObjectCreationResultIndicatesSuccess(string? result, bool allowAlreadyExists = true)
	{
		if (result == null)
		{
			return false;
		}
		if (!result.Contains("created"))
		{
			if (allowAlreadyExists)
			{
				return result.Contains("already exists");
			}
			return false;
		}
		return true;
	}
}
