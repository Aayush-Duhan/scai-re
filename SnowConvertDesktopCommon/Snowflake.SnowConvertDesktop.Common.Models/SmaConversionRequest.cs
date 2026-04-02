using System.Collections.Generic;

namespace Snowflake.SnowConvertDesktop.Common.Models;

public class SmaConversionRequest
{
	public required string InputPath { get; set; }

	public required string OutputPath { get; set; }

	public required string ExecutionMode { get; set; }

	public Dictionary<string, string>? AdditionalParameters { get; set; }
}
