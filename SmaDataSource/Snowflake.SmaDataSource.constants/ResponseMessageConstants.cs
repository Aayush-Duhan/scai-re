namespace Snowflake.SmaDataSource.constants;

public static class ResponseMessageConstants
{
	public const string ConnectionSuccess = "Connected successfully!";

	public const string ConnectionError = "Failed to connect.";

	public const string Status = "status";

	public const string Message = "message";

	public const string ConnectionAlreadyOpen = "Connection already open.";

	public const string SfConnectionErrorWithDetails = "Failed to connect to Snowflake: {0}";

	public const string ConnectionErrorDatabaseType = "Database type {0} is not supported";

	public const string InvalidCredentials = "Invalid Credentials";

	public const string ConnectionNotOpen = "Connection is not open.";

	public const string QuerySuccess = "Query executed successfully.";

	public const string NoActiveConnection = "No active connection found.";

	public const string InvalidClosedConnection = "Invalid or closed connection.";

	public const string InvalidTransaction = "Invalid Transaction";
}
