using System.Threading;
using Mobilize.Common.Controller.Interfaces;
using Mobilize.Common.Controller.Model;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Utilities;

public class VersionCommand : Command
{
	private readonly IVersionInfoProvider _versionInfoProvider;

	public VersionCommand(IVersionInfoProvider versionInfoProvider)
	{
		_versionInfoProvider = versionInfoProvider;
	}

	public override int Execute(CommandContext context, CancellationToken cancellationToken)
	{
		AppVersionInfo versionInfo = _versionInfoProvider.GetVersionInfo();
		Table table = new Table();
		table.Border(TableBorder.Rounded);
		table.Title("SnowConvert AI CLI Information");
		table.AddColumns("Component", "Version");
		table.AddRow("Application", versionInfo.AppVersion);
		table.AddRow("SQL Conversion Core", versionInfo.SqlConversionCoreVersion);
		table.AddRow("Generic Scanner", versionInfo.GenericScannerVersion);
		table.AddRow("Support", "snowconvert-support@snowflake.com");
		AnsiConsole.Write(table);
		return 0;
	}
}
