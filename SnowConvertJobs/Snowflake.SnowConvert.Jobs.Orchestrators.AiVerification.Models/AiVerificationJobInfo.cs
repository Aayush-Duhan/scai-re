using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;

[Serializable]
[ExcludeFromCodeCoverage]
public class AiVerificationJobInfo
{
	[JsonProperty(PropertyName = "sourceCodeDirectoryPath", Required = Required.Always)]
	public required string SourceCodeDirectoryPath { get; set; }

	[JsonProperty(PropertyName = "convertedCodeDirectoryPath", Required = Required.Always)]
	public required string ConvertedCodeDirectoryPath { get; set; }

	[JsonProperty(PropertyName = "targetCodeDirectoryPath", Required = Required.Always)]
	public required string TargetCodeDirectoryPath { get; set; }

	[JsonProperty(PropertyName = "credentialsId", Required = Required.Always)]
	public required string CredentialsId { get; set; }

	[JsonProperty(PropertyName = "selectedObjects", Required = Required.Always)]
	public required List<AiVerificationCodeUnit> SelectedObjects { get; set; }

	[JsonProperty(PropertyName = "projectGuid", Required = Required.Always)]
	public required string ProjectGuid { get; set; }
}
