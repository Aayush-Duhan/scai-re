using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Services.Git.Models;
using YamlDotNet.Serialization;

namespace Snowflake.SnowConvert.Jobs.Services.Project.Models;

[ExcludeFromCodeCoverage]
public class ProjectMetadata
{
	[YamlMember(Alias = "project_id")]
	public required string ProjectId { get; set; }

	[YamlMember(Alias = "project_name")]
	public required string Name { get; set; }

	[YamlMember(Alias = "source_language")]
	public required SourceDialect SourceDialect { get; set; }

	[YamlMember(Alias = "created_by")]
	public string? CreatedBy { get; set; }

	[YamlMember(Alias = "created_at")]
	public DateTime CreatedAt { get; set; }

	[YamlMember(Alias = "description", DefaultValuesHandling = DefaultValuesHandling.OmitNull)]
	public string? Description { get; set; }

	[YamlMember(Alias = "cloud_project_id", DefaultValuesHandling = DefaultValuesHandling.OmitNull)]
	public string? CloudProjectId { get; set; }

	[YamlMember(Alias = "environments", DefaultValuesHandling = DefaultValuesHandling.OmitNull)]
	public Dictionary<string, EnvironmentConfig>? Environments { get; set; }

	[YamlMember(Alias = "git", DefaultValuesHandling = DefaultValuesHandling.OmitNull)]
	public GitConfiguration? Git { get; set; }

	[YamlMember(Alias = "state_management", DefaultValuesHandling = DefaultValuesHandling.OmitNull)]
	public bool StateManagement { get; set; }

	[YamlMember(Alias = "snowflake_connection", DefaultValuesHandling = DefaultValuesHandling.OmitNull)]
	public string? SnowflakeConnection { get; set; }

	[YamlMember(Alias = "etl_source_path", DefaultValuesHandling = DefaultValuesHandling.OmitNull)]
	public string? EtlSourcePath { get; set; }
}
