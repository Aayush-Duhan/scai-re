using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Mobilize.Common.Controller.Interfaces;
using Mobilize.Common.Controller.Model;
using Snowflake.SnowConvert.Cli.Console.Formatting;
using Snowflake.SnowConvert.Cli.Console.Writers;
using Snowflake.SnowConvert.Cli.Infrastructure.Help;
using Snowflake.SnowConvert.Cli.Infrastructure.Hosting;
using Snowflake.SnowConvert.Cli.Services.Updates;
using Snowflake.SnowConvert.Jobs.Controller;
using Snowflake.SnowConvert.Jobs.Controller.Configuration;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli;

[ExcludeFromCodeCoverage]
public class Program
{
	public static int Main(string[] args)
	{
		CommandHelpDefinitions.RegisterAllCommandHelp();
		if (HelpPanelRenderer.TryShowHelp(args))
		{
			return 0;
		}
		if (AnsiConsole.Console.TryShowVersion(args))
		{
			return 0;
		}
		IConfiguration configuration = BuildConfiguration();
		string text = configuration["Environment"] ?? "dev";
		LicensingConfiguration configuration2 = ControllerBuilder.BuildLicensingConfiguration(text);
		StartupOptions startupOptions = CreateStartupOptions(text);
		using ServiceProvider serviceProvider = DependencyInjection.BuildServiceProvider(ControllerBuilder.BuildController(text, startupOptions, useSessionIdAsExecutionId: false, throwCodeProcessorExceptions: false, useStandardOutputFromChildrenProcesses: false, skipLicenseValidation: true), startupOptions, configuration2, configuration);
		ILogger requiredService = serviceProvider.GetRequiredService<ILogger>();
		AppVersionInfo versionInfo = serviceProvider.GetRequiredService<IVersionInfoProvider>().GetVersionInfo();
		requiredService.LogInformation("SnowConvert CLI started (Session ID = {sessionId}, Environment = {env}, AppVersion = {appVersion}, EngineVersion = {engineVersion})", startupOptions.SessionId, text, versionInfo.AppVersion, versionInfo.SqlConversionCoreVersion);
		CheckForUpdatesAsync(serviceProvider).GetAwaiter().GetResult();
		CommandApp commandApp = new CommandApp(new TypeRegistrar(serviceProvider));
		ConfigureCommands(commandApp);
		Environment.Exit(commandApp.Run(args));
		return 0;
	}

	private static async Task CheckForUpdatesAsync(ServiceProvider serviceProvider)
	{
		try
		{
			IApplicationUpdateService service = serviceProvider.GetService<IApplicationUpdateService>();
			if (service != null)
			{
				UpdateInfo updateInfo = await service.CheckForUpdatesAsync();
				if (updateInfo != null)
				{
					IUpdateNotificationWriter? service2 = serviceProvider.GetService<IUpdateNotificationWriter>();
					string appVersion = serviceProvider.GetRequiredService<IVersionInfoProvider>().GetVersionInfo().AppVersion;
					service2?.WriteUpdateNotification(updateInfo, appVersion);
				}
			}
		}
		catch (Exception exception)
		{
			serviceProvider.GetRequiredService<ILogger>()?.LogError(exception, "Update check failed.");
		}
	}

	private static StartupOptions CreateStartupOptions(string environment)
	{
		return new StartupOptions
		{
			SessionId = Guid.NewGuid().ToString(),
			InstrumentationKey = string.Empty,
			Environment = environment,
			HasPermissionToReportTelemetryData = true,
			HasPermissionToReportAssessmentData = true
		};
	}

	private static IConfiguration BuildConfiguration()
	{
		return new ConfigurationBuilder().SetBasePath(AppContext.BaseDirectory).AddJsonFile("appsettings.json", optional: false, reloadOnChange: true).Build();
	}

	private static void ConfigureCommands(CommandApp app)
	{
		app.Configure(delegate(IConfigurator config)
		{
			config.SetApplicationName("scai");
			config.AddCodeCommands().AddDataCommands().AddProjectCommands()
				.AddConnectionCommands()
				.AddGitCommands()
				.AddStateCommands()
				.AddAiConvertCommands()
				.AddLicenseCommands()
				.AddSelectorCommands()
				.AddEtlAiConvertCommands()
				.AddTermsCommands();
		});
	}
}
