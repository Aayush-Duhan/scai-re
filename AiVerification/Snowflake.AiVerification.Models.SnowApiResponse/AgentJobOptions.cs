using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Encodings.Web;
using System.Text.Json;
using Newtonsoft.Json;

namespace Snowflake.AiVerification.Models.SnowApiResponse;

[Serializable]
[ExcludeFromCodeCoverage]
public class AgentJobOptions
{
	private static readonly JsonSerializerOptions SerializerOptions = new JsonSerializerOptions
	{
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
	};

	[JsonProperty(PropertyName = "objects")]
	public List<string> Objects { get; set; } = new List<string>();

	[JsonProperty(PropertyName = "include_dependencies")]
	public bool? IncludeDependencies { get; set; }

	[JsonProperty(PropertyName = "mode")]
	public AgentJobMode? Mode { get; set; }

	[JsonProperty(PropertyName = "exclude")]
	public List<string>? Excluded { get; set; }

	[JsonProperty(PropertyName = "repair")]
	public bool? Repair { get; set; }

	[JsonProperty(PropertyName = "num_workers")]
	public int? NumWorkers { get; set; }

	[JsonProperty(PropertyName = "custom_instructions")]
	public List<string>? CustomInstructions { get; set; }

	[JsonProperty(PropertyName = "additional_options")]
	public Dictionary<string, dynamic>? AdditionalOptions { get; set; }

	[JsonProperty(PropertyName = "write_report_jsons")]
	public bool WriteReportJsons { get; set; } = true;

	[JsonProperty(PropertyName = "etl_source_dialect", NullValueHandling = NullValueHandling.Ignore)]
	public string? EtlSourceDialect { get; set; }

	[JsonProperty(PropertyName = "etl_target_dialect", NullValueHandling = NullValueHandling.Ignore)]
	public string? EtlTargetDialect { get; set; }

	[JsonProperty(PropertyName = "max_retries_node", NullValueHandling = NullValueHandling.Ignore)]
	public int? MaxRetriesNode { get; set; }

	[JsonProperty(PropertyName = "max_retries_project", NullValueHandling = NullValueHandling.Ignore)]
	public int? MaxRetriesProject { get; set; }

	public void AddCustomInstructionsToAdditionalOption(List<string>? customInstructions)
	{
		if (customInstructions != null && customInstructions.Count != 0)
		{
			AddAdditionalOption("--project.custom_instructions", customInstructions);
		}
	}

	public void AddVerifiedObjectsToAdditionalOption(List<string>? verifiedObjects)
	{
		if (verifiedObjects != null && verifiedObjects.Count != 0)
		{
			AddAdditionalOption("--project.verified_objects", verifiedObjects);
		}
	}

	public void AddExcludeToAdditionalOption(string? exclude)
	{
		if (!string.IsNullOrEmpty(exclude))
		{
			AddAdditionalOption("--project.exclude", exclude);
		}
	}

	public void AddExtraTargetPrerequisitesToAdditionalOption(string? extraTargetPrerequisites)
	{
		if (!string.IsNullOrEmpty(extraTargetPrerequisites))
		{
			AddAdditionalOption("--project.extra_target_prerequisites", extraTargetPrerequisites);
		}
	}

	public void AddPathReplacementsToAdditionalOption(Dictionary<string, string>? pathReplacements)
	{
		if (pathReplacements != null && pathReplacements.Count != 0)
		{
			AddAdditionalOption("--project.path_replacements", pathReplacements);
		}
	}

	public void AddNumberTestsToAdditionalOption(int? numberTests)
	{
		if (numberTests.HasValue)
		{
			if (AdditionalOptions == null)
			{
				Dictionary<string, object> dictionary = (AdditionalOptions = new Dictionary<string, object>());
			}
			AdditionalOptions["--n-tests"] = numberTests.Value;
		}
	}

	private void AddAdditionalOption<TValue>(string paramKey, TValue value)
	{
		string text = System.Text.Json.JsonSerializer.Serialize(value, SerializerOptions);
		if (AdditionalOptions == null)
		{
			Dictionary<string, object> dictionary = (AdditionalOptions = new Dictionary<string, object>());
		}
		AdditionalOptions[paramKey] = "'" + text + "'";
	}
}
