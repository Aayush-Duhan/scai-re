using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.AiVerification.Models.Job;

[Serializable]
[ExcludeFromCodeCoverage]
public class JobStartingInfo : JobInfo
{
	public bool ShouldRunOneSidedTests
	{
		get
		{
			string sourceDialect = SourceDialect;
			if (!(sourceDialect == "MS_SQL_SERVER"))
			{
				if (sourceDialect == "TERADATA")
				{
					return true;
				}
				return false;
			}
			return false;
		}
	}

	[JsonProperty(Required = Required.Always, PropertyName = "SourceDialect")]
	public required string SourceDialect { get; set; }

	[JsonProperty(Required = Required.Always, PropertyName = "excludedObjects")]
	public required List<string> ExcludedObjects { get; set; }

	[JsonProperty(PropertyName = "specificationFilePath")]
	public string? SpecFilePath { get; set; }
}
