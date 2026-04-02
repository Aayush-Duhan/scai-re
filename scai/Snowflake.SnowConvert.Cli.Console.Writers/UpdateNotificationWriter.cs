using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Cli.Services.Updates;
using Spectre.Console;

namespace Snowflake.SnowConvert.Cli.Console.Writers;

public class UpdateNotificationWriter : IUpdateNotificationWriter
{
	private readonly ILogger _logger;

	private readonly IConfiguration _configuration;

	public UpdateNotificationWriter(ILogger logger, IConfiguration configuration)
	{
		_logger = logger;
		_configuration = configuration;
	}

	public void WriteUpdateNotification(UpdateInfo updateInfo, string currentVersion)
	{
		try
		{
			Table table = new Table
			{
				Border = TableBorder.Rounded
			};
			table.BorderColor(Color.Yellow);
			table.AddColumns("SnowConvert AI Updates");
			table.HideHeaders();
			table.AddRow("[bold teal]A new version of SnowConvert AI CLI is available![/]");
			table.AddRow("");
			table.AddRow("Current version: [bold]" + currentVersion + "[/]");
			table.AddRow("New version:     [bold green]" + updateInfo.Version + "[/]");
			if (!string.IsNullOrEmpty(updateInfo.DownloadUrl))
			{
				table.AddRow("Download:        [link=" + updateInfo.DownloadUrl + "]Click here![/]");
			}
			AnsiConsole.Write(table);
			_logger.LogInformation("Update notification displayed for version {Version}", updateInfo.Version);
		}
		catch (Exception exception)
		{
			_logger.LogWarning(exception, "Error displaying update notification");
		}
	}
}
