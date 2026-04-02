using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.SmaConversion.Models;

[ExcludeFromCodeCoverage]
public class SmaConversionOptions
{
	public required string InputPath { get; set; }

	public required string OutputPath { get; set; }

	public required string ExecutionMode { get; set; }

	public Dictionary<string, string>? AdditionalParameters { get; set; }
}
