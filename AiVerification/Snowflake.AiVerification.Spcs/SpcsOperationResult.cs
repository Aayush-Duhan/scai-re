namespace Snowflake.AiVerification.Spcs;

public readonly struct SpcsOperationResult
{
	public bool Ok => _003Cok_003EP;

	public string? Message => _003Cmessage_003EP;

	public SpcsOperationResult(bool ok, string? message)
	{
		_003Cok_003EP = ok;
		_003Cmessage_003EP = message;
	}
}
