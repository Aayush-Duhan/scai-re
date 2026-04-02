using System.Diagnostics.CodeAnalysis;
using YamlDotNet.Serialization;

namespace Snowflake.SnowConvert.Jobs.Services.Git.Models;

[ExcludeFromCodeCoverage]
public class GitConfiguration
{
	[YamlMember(Alias = "enabled")]
	public bool Enabled { get; set; }

	[YamlMember(Alias = "baseline_branch")]
	public string BaselineBranch { get; set; } = "baseline";

	public static GitConfiguration Default => new GitConfiguration
	{
		Enabled = false,
		BaselineBranch = "baseline"
	};
}
