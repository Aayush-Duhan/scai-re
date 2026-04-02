using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.ApiModels;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Spec;

public static class AgentJobSpecParser
{
	[YamlSerializable]
	[ExcludeFromCodeCoverage]
	private class VersionCheck
	{
		[YamlMember(Alias = "version")]
		public int? Version { get; set; }
	}

	public static void UpdateAgentJobWithSpec(string specFilePath, AgentJob agentJob)
	{
		ValidateSpecFilePath(specFilePath);
		string yamlContent = File.ReadAllText(specFilePath);
		if (GetSpecVersion(yamlContent) >= 1)
		{
			UpdateAgentJob<AgentJobSpecV1>(yamlContent, agentJob);
		}
		else
		{
			UpdateAgentJob<AgentJobSpecUnversioned>(yamlContent, agentJob);
		}
	}

	private static void UpdateAgentJob<T>(string yamlContent, AgentJob agentJob) where T : IAgentJobSpecVersion
	{
		ReadAndDeserializeSpecFile<T>(yamlContent).UpdateAgentJob(agentJob);
	}

	private static void ValidateSpecFilePath(string? specFilePath)
	{
		if (string.IsNullOrEmpty(specFilePath))
		{
			throw new ArgumentException("Spec file path cannot be null or empty.", "specFilePath");
		}
		if (!File.Exists(specFilePath))
		{
			throw new FileNotFoundException("Spec file not found: " + specFilePath);
		}
	}

	private static int GetSpecVersion(string yamlContent)
	{
		return (new DeserializerBuilder().WithNamingConvention(UnderscoredNamingConvention.Instance).IgnoreUnmatchedProperties().Build()
			.Deserialize<VersionCheck>(yamlContent)?.Version).GetValueOrDefault();
	}

	private static T ReadAndDeserializeSpecFile<T>(string yamlContent) where T : IAgentJobSpecVersion
	{
		T val = new DeserializerBuilder().WithNamingConvention(UnderscoredNamingConvention.Instance).IgnoreUnmatchedProperties().Build()
			.Deserialize<T>(yamlContent);
		if (val == null)
		{
			throw new Exception("Spec file contains no valid agent job options.");
		}
		return val;
	}
}
