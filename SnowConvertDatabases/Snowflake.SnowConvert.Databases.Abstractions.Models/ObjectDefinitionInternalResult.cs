namespace Snowflake.SnowConvert.Databases.Abstractions.Models;

public class ObjectDefinitionInternalResult
{
	public required ObjectSelector ObjectSelector { get; set; }

	public required string DdlStatement { get; set; }

	public bool Success { get; set; }

	public string? ErrorMessage { get; set; }
}
