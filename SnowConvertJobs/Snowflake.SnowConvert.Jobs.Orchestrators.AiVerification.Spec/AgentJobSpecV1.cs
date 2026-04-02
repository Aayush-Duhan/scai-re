using System.Diagnostics.CodeAnalysis;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.ApiModels;
using YamlDotNet.Serialization;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Spec;

[YamlSerializable]
[ExcludeFromCodeCoverage]
public class AgentJobSpecV1 : IAgentJobSpecVersion
{
	[YamlMember(Alias = "version")]
	public string? Version { get; set; }

	[YamlMember(Alias = "mode")]
	public string? Mode { get; set; }

	[YamlMember(Alias = "n_tests")]
	public int? NumTests { get; set; }

	[YamlMember(Alias = "repair")]
	public bool? Repair { get; set; }

	[YamlMember(Alias = "num_workers")]
	public int? NumWorkers { get; set; }

	[YamlMember(Alias = "source_test_database")]
	public SourceTestDatabase? SourceTestDatabase { get; set; }

	[YamlMember(Alias = "project")]
	public ProjectSpec? Project { get; set; }

	[YamlMember(Alias = "additional_options")]
	public AdditionalOptionsSpec? AdditionalOptions { get; set; }

	public void UpdateAgentJob(AgentJob agentJob)
	{
		AgentJobOptions jobOptions = agentJob.JobOptions;
		if (Mode != null)
		{
			AgentJobSpecUnversioned.SetMode(Mode, jobOptions);
		}
		if (Repair.HasValue)
		{
			jobOptions.Repair = Repair.Value;
		}
		if (NumWorkers.HasValue)
		{
			jobOptions.NumWorkers = NumWorkers.Value;
		}
		if (SourceTestDatabase != null)
		{
			agentJob.SourceTestDatabase = SourceTestDatabase;
		}
		if (NumTests.HasValue)
		{
			jobOptions.AddNumberTestsToAdditionalOption(NumTests);
		}
		if (Project != null)
		{
			jobOptions.CustomInstructions = Project.CustomInstructions;
			jobOptions.AddExcludeToAdditionalOption(Project.Exclude);
			jobOptions.AddExtraTargetPrerequisitesToAdditionalOption(Project.ExtraTargetPrerequisites);
			jobOptions.AddPathReplacementsToAdditionalOption(Project.PathReplacements);
			jobOptions.AddVerifiedObjectsToAdditionalOption(Project.VerifiedObjects);
		}
		if (AdditionalOptions?.CustomInstructions != null)
		{
			jobOptions.AddCustomInstructionsToAdditionalOption(AdditionalOptions.CustomInstructions);
		}
		AdditionalOptionsSpec? additionalOptions = AdditionalOptions;
		if (additionalOptions != null && additionalOptions.NumTests.HasValue)
		{
			jobOptions.AddNumberTestsToAdditionalOption(AdditionalOptions.NumTests);
		}
	}
}
