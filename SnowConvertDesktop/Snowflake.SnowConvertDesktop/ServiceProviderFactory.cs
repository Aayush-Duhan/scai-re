using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Mobilize.Common.Controller.Interfaces;
using Mobilize.Common.TelemetryMonitor;
using Mobilize.Common.TelemetryMonitor.Interfaces;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using Snowflake.SnowConvert.Jobs;
using Snowflake.SnowConvert.Jobs.Controller.Configuration;

namespace Snowflake.SnowConvertDesktop;

[ExcludeFromCodeCoverage]
public static class ServiceProviderFactory
{
	private const string DefaultLoggerCategory = "SnowConvertDesktop";

	private const string JobsLogName = "jobs.log";

	private const string DefaultJobsLogPath = "snow-convert-ai-jobs.log";

	private const string ProductName = "SnowConvert-AI";

	private const string AppType = "desktop";

	private const string AppTypeTag = "appType";

	public static ServiceProvider CreateJobServiceProvider(IIsolationController controller, StartupOptions options, LicensingConfiguration configuration)
	{
		return new ServiceCollection().AddSingleton(controller).AddSingleton(options).AddTelemetryServices(options, configuration)
			.AddSerilogLogging(options)
			.AddApplicationCoreServices()
			.BuildServiceProvider();
	}

	private static IServiceCollection AddSerilogLogging(this IServiceCollection services, StartupOptions options)
	{
		LogEventLevel minimumLevel = ((options.Environment == "dev") ? LogEventLevel.Debug : LogEventLevel.Information);
		string path = (string.IsNullOrWhiteSpace(options.LogFilesDirectory) ? "snow-convert-ai-jobs.log" : Path.Combine(options.LogFilesDirectory, "jobs.log"));
		Logger logger = new LoggerConfiguration().MinimumLevel.Is(minimumLevel).WriteTo.File(path, LogEventLevel.Verbose, "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}", null, 1073741824L, null, buffered: false, shared: false, null, RollingInterval.Infinite, rollOnFileSizeLimit: false, 31).CreateLogger();
		services.AddLogging(delegate(ILoggingBuilder loggingBuilder)
		{
			loggingBuilder.AddSerilog(logger, dispose: true);
		});
		services.AddSingleton((IServiceProvider serviceProvider) => serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("SnowConvertDesktop"));
		return services;
	}

	private static IServiceCollection AddTelemetryServices(this IServiceCollection services, StartupOptions options, LicensingConfiguration configuration)
	{
		services.AddSingleton((Func<IServiceProvider, ITelemetryClient>)((IServiceProvider p) => new TelemetryClient(options.SessionId, new TelemetryConfiguration("SnowConvert-AI", options.InstrumentationKey, configuration.TelemetryApiUrl)
		{
			IsTelemetryEnabled = options.HasPermissionToReportTelemetryData
		})));
		Dictionary<string, string> commonTags = new Dictionary<string, string> { ["appType"] = "desktop" };
		services.AddTransient<ITelemetryService, TelemetryService>((IServiceProvider p) => new TelemetryService(options.SessionId, p.GetService<ITelemetryClient>(), commonTags));
		return services;
	}
}
