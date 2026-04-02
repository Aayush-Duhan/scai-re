namespace Snowflake.SnowConvert.Databases.Snowflake.Spcs;

public static class SpcsState
{
	public const string Pending = "PENDING";

	public const string Running = "RUNNING";

	public const string Failed = "FAILED";

	public const string Succeeded = "SUCCEEDED";

	public const string Done = "DONE";

	public const string Suspending = "SUSPENDING";

	public const string Suspended = "SUSPENDED";

	public const string Deleting = "DELETING";

	public const string Deleted = "DELETED";

	public const string Cancelled = "CANCELLED";

	public const string InternalError = "INTERNAL_ERROR";

	public const string Unknown = "UNKNOWN";

	public static bool IsJobHealthy(string spcsState)
	{
		switch (spcsState)
		{
		case "PENDING":
		case "RUNNING":
		case "DONE":
		case "UNKNOWN":
			return true;
		default:
			return false;
		}
	}
}
