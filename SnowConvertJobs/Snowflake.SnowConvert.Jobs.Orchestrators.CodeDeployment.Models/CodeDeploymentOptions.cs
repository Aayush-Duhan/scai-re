using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.CodeDeployment.Models;

public class CodeDeploymentOptions
{
	public record CodeDeploymentObject
	{
		[JsonProperty(PropertyName = "filePath")]
		public required string FilePath { get; init; }

		[JsonProperty(PropertyName = "name")]
		public required string Name { get; init; }

		[JsonProperty(PropertyName = "type")]
		public required TopLevelObjectType Type { get; init; }

		[JsonProperty(PropertyName = "deploymentOrder")]
		public int? DeploymentOrder { get; set; }

		[CompilerGenerated]
		[SetsRequiredMembers]
		protected CodeDeploymentObject(CodeDeploymentObject original)
		{
			FilePath = original.FilePath;
			Name = original.Name;
			Type = original.Type;
			DeploymentOrder = original.DeploymentOrder;
		}

		public CodeDeploymentObject()
		{
		}
	}

	[JsonProperty(PropertyName = "credentialsId", Required = Required.Always)]
	public required string CredentialsId { get; set; }

	[JsonProperty(PropertyName = "databaseType", Required = Required.Always)]
	public required DbType DatabaseType { get; set; }

	[JsonProperty(PropertyName = "timeoutMs")]
	public int? TimeoutMs { get; set; }

	[JsonProperty(PropertyName = "retryAttempts")]
	public int? RetryAttempts { get; set; }

	[JsonProperty(PropertyName = "objects", Required = Required.Always)]
	public required IReadOnlyList<CodeDeploymentObject> Objects { get; init; }

	[JsonProperty(PropertyName = "selectedDatabase")]
	public string? SelectedDatabase { get; init; }
}
