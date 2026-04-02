using System.Collections.Generic;

namespace Snowflake.DataMigrator.Core.CopyIntoService;

public class CopyIntoSummary
{
	public int TotalFilesProcessed { get; set; }

	public long TotalRowsParsed { get; set; }

	public long TotalRowsLoaded { get; set; }

	public int TotalErrorsSeen { get; set; }

	public int TotalFailedFiles => FailedFiles.Count;

	public List<string> FailedFiles { get; set; } = new List<string>();
}
