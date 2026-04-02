using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.ApiModels;
using YamlDotNet.Serialization;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Spec;

[YamlSerializable]
[ExcludeFromCodeCoverage]
public class AgentJobSpecUnversioned : IAgentJobSpecVersion
{
	[YamlMember(Alias = "mode")]
	public string? Mode { get; set; }

	[YamlMember(Alias = "repair")]
	public bool? Repair { get; set; }

	[YamlMember(Alias = "num_workers")]
	public int? NumWorkers { get; set; }

	[YamlMember(Alias = "custom_instructions")]
	public List<string>? CustomInstructions { get; set; }

	[YamlMember(Alias = "source_test_database")]
	public SourceTestDatabase? SourceTestDatabase { get; set; }

	[YamlMember(Alias = "n_tests")]
	public int? NumberTests { get; set; }

	[YamlMember(Alias = "exclude")]
	public string? Exclude { get; set; }

	[YamlMember(Alias = "extra_target_prerequisites")]
	public string? ExtraTargetPrerequisites { get; set; }

	[YamlMember(Alias = "path_replacements")]
	public Dictionary<string, string>? PathReplacements { get; set; }

	[YamlMember(Alias = "verified_objects")]
	public List<string>? VerifiedObjects { get; set; }

	public void UpdateAgentJob(AgentJob agentJob)
	{
		AgentJobOptions jobOptions = agentJob.JobOptions;
		if (Mode != null)
		{
			SetMode(Mode, jobOptions);
		}
		if (Repair.HasValue)
		{
			jobOptions.Repair = Repair.Value;
		}
		if (NumWorkers.HasValue)
		{
			jobOptions.NumWorkers = NumWorkers.Value;
		}
		if (CustomInstructions != null)
		{
			jobOptions.CustomInstructions = CustomInstructions;
			jobOptions.AddCustomInstructionsToAdditionalOption(CustomInstructions);
		}
		if (SourceTestDatabase != null)
		{
			agentJob.SourceTestDatabase = SourceTestDatabase;
		}
		if (NumberTests.HasValue)
		{
			jobOptions.AddNumberTestsToAdditionalOption(NumberTests);
		}
		if (Exclude != null)
		{
			jobOptions.AddExcludeToAdditionalOption(Exclude);
		}
		if (ExtraTargetPrerequisites != null)
		{
			jobOptions.AddExtraTargetPrerequisitesToAdditionalOption(ExtraTargetPrerequisites);
		}
		if (PathReplacements != null)
		{
			jobOptions.AddPathReplacementsToAdditionalOption(PathReplacements);
		}
		if (VerifiedObjects != null)
		{
			jobOptions.AddVerifiedObjectsToAdditionalOption(VerifiedObjects);
		}
	}

	public static void SetMode(string specMode, AgentJobOptions options)
	{
		string text = specMode.ToUpperInvariant();
		AgentJobMode? mode = ((text == "ONE_SIDED") ? new AgentJobMode?(AgentJobMode.OneSided) : ((!(text == "TWO_SIDED")) ? options.Mode : new AgentJobMode?(AgentJobMode.TwoSided)));
		options.Mode = mode;
	}
}
