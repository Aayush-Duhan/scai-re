using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Code;

[ExcludeFromCodeCoverage]
public class CodeDeployCommandSettings : CommandSettings, ISnowflakeConnectionSettings
{
	[CommandOption("-c|--connection <CONNECTION>", false)]
	[Description("The name of the Snowflake connection to use. Uses default if not specified.")]
	public string? Connection { get; set; }

	[CommandOption("-d|--database", false)]
	[Description("Target database name for deployment. Uses converted database name if not specified.")]
	public string? TargetDatabase { get; set; }

	[CommandOption("-a|--all", false)]
	[Description("Deploy all successfully converted objects without selection prompt.")]
	[DefaultValue(false)]
	public bool DeployAll { get; set; }

	[CommandOption("-o|--selector <SELECTOR>", false)]
	[Description("Name of the selector file to filter which objects to deploy. If not provided, all deployable objects will be included.")]
	public string? Selector { get; set; }

	[CommandOption("-r|--retry", false)]
	[Description("Number of retry attempts for failed object deployments.")]
	[DefaultValue(1)]
	public int RetryAttempts { get; set; } = 1;

	[CommandOption("--continue-on-error", false)]
	[Description("Continue deploying remaining objects even if some fail.")]
	[DefaultValue(true)]
	public bool ContinueOnError { get; set; } = true;

	[CommandOption("-h|--help", false)]
	[Description("Display the options available for deploy command")]
	public bool ShowHelp { get; set; }
}
