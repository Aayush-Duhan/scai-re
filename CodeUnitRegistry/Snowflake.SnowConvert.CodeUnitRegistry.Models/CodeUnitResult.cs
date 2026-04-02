namespace Snowflake.SnowConvert.CodeUnitRegistry.Models;

public record CodeUnitResult
{
	public bool Success { get; init; }

	public string? Error { get; init; }

	public CodeUnitStateData? CodeUnitState { get; init; }
}
