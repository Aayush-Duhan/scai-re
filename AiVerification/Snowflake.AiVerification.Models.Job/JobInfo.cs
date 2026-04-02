using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.AiVerification.Models.Job;

[Serializable]
[ExcludeFromCodeCoverage]
public class JobInfo
{
	[JsonProperty(Required = Required.Always, PropertyName = "sourceCodeDirectoryPath")]
	public required string SourceCodeDirectoryPath { get; set; }

	[JsonProperty(Required = Required.Always, PropertyName = "convertedCodeDirectoryPath")]
	public required string ConvertedCodeDirectoryPath { get; set; }

	[JsonProperty(Required = Required.Always, PropertyName = "targetCodeDirectoryPath")]
	public required string TargetCodeDirectoryPath { get; set; }

	[JsonProperty(Required = Required.Always, PropertyName = "credentialsId")]
	public required string CredentialsId { get; set; }

	[JsonProperty(Required = Required.Always, PropertyName = "selectedObjects")]
	public required List<CodeUnit> SelectedObjects { get; set; }

	[JsonProperty(Required = Required.Always, PropertyName = "projectGuid")]
	public required string ProjectGuid { get; set; }
}
