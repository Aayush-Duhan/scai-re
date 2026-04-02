using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.CodeExtraction.Models;

public class CodeExtractionResult : JobExecutionResultBase
{
	[JsonProperty(PropertyName = "extractedObjectFiles", Required = Required.Always)]
	public List<ObjectFileResult> ExtractedObjectFiles { get; set; } = new List<ObjectFileResult>();

	public static CodeExtractionResult Empty()
	{
		return new CodeExtractionResult
		{
			ExtractedObjectFiles = new List<ObjectFileResult>(),
			Status = JobStatus.Finished,
			StartTime = DateTime.UtcNow,
			EndTime = DateTime.UtcNow,
			Units = 0,
			Errors = 0
		};
	}
}
