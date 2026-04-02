namespace Snowflake.DataMigrator.Core.CopyIntoService;

public class CopyIntoResult
{
	public string? File { get; set; } = string.Empty;

	public string Status { get; set; } = string.Empty;

	public long RowsParsed { get; set; }

	public long RowsLoaded { get; set; }

	public int ErrorLimit { get; set; }

	public int ErrorsSeen { get; set; }

	public string? FirstError { get; set; }

	public int? FirstErrorLine { get; set; }

	public int? FirstErrorCharacter { get; set; }

	public string? FirstErrorColumnName { get; set; }
}
