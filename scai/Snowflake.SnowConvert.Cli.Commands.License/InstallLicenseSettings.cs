using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.License;

[ExcludeFromCodeCoverage]
public class InstallLicenseSettings : CommandSettings
{
	[CommandOption("-p|--path <LICENSE_PATH>", false)]
	[Description("Path to the license file to install")]
	public required string LicensePath { get; set; }
}
