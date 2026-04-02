using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Mobilize.Common.Controller;
using Mobilize.Common.ElectronCGIAdapter;
using Snowflake.AiVerification;
using Snowflake.Chatbot;
using Snowflake.SmaDataSource;
using Snowflake.SnowConvert.Jobs.Controller;
using Snowflake.SnowConvert.Jobs.Controller.Configuration;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeConversion;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeDeployment;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeExtraction;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataMigration;
using Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation;
using Snowflake.SnowConvert.Jobs.Orchestrators.MetadataExtraction;
using Snowflake.SnowConvert.Jobs.Orchestrators.SmaConversion;
using Snowflake.SnowConvert.Jobs.Services.ConversionSettings;
using Snowflake.SnowConvert.Jobs.Services.Credentials;
using Snowflake.SnowConvert.Jobs.Services.FileManagement;
using Snowflake.SnowConvert.Jobs.Services.PathValidation;
using Snowflake.SnowConvert.Jobs.Services.Telemetry;

namespace Snowflake.SnowConvertDesktop;

public static class SnowConvertDesktopRunner
{
	[ExcludeFromCodeCoverage]
	public static void Run(string[] args)
	{
		ILogger logger = null;
		try
		{
			StartupOptions startupOptions = StartupOptions.ParseStartupOptions(args);
			using IsolationController isolationController = ControllerBuilder.BuildController(startupOptions.Environment, startupOptions, useSessionIdAsExecutionId: false, throwCodeProcessorExceptions: false, useStandardOutputFromChildrenProcesses: false, skipLicenseValidation: true);
			LicensingConfiguration configuration = ControllerBuilder.BuildLicensingConfiguration(startupOptions.Environment);
			ServiceProvider serviceProvider = ServiceProviderFactory.CreateJobServiceProvider(isolationController, startupOptions, configuration);
			logger = serviceProvider.GetService<ILogger>();
			logger?.LogInformation("SnowConvertDesktop .NET process started (Session ID = {sessionId}, Environment = {env})", startupOptions.SessionId, startupOptions.Environment);
			List<ICgiServer> additionalServers = PrepareAdditionalCgiServers(serviceProvider, isolationController);
			ElectronAdapter.InitializeIsolationController(isolationController, additionalServers);
		}
		catch (Exception ex)
		{
			logger?.LogError(ex, "SnowConvertDesktop .NET process crashed with an unhandled exception");
			Console.Error.WriteLine("Error trying to execute the SnowCodeProcessor.\n" + ex.Message + "\n" + ex.StackTrace);
		}
	}

	[ExcludeFromCodeCoverage]
	private static List<ICgiServer> PrepareAdditionalCgiServers(ServiceProvider serviceProvider, IsolationController controller)
	{
		ICredentialsManager requiredService = serviceProvider.GetRequiredService<ICredentialsManager>();
		CredentialsServer requiredService2 = serviceProvider.GetRequiredService<CredentialsServer>();
		ConversionSettingsServer requiredService3 = serviceProvider.GetRequiredService<ConversionSettingsServer>();
		CodeExtractionServer requiredService4 = serviceProvider.GetRequiredService<CodeExtractionServer>();
		MetadataExtractionServer requiredService5 = serviceProvider.GetRequiredService<MetadataExtractionServer>();
		CodeConversionServer requiredService6 = serviceProvider.GetRequiredService<CodeConversionServer>();
		CodeDeploymentServer requiredService7 = serviceProvider.GetRequiredService<CodeDeploymentServer>();
		DataMigrationServer requiredService8 = serviceProvider.GetRequiredService<DataMigrationServer>();
		DataValidationServer requiredService9 = serviceProvider.GetRequiredService<DataValidationServer>();
		TelemetryServer requiredService10 = serviceProvider.GetRequiredService<TelemetryServer>();
		PathValidationServer requiredService11 = serviceProvider.GetRequiredService<PathValidationServer>();
		FileOperationsServer requiredService12 = serviceProvider.GetRequiredService<FileOperationsServer>();
		SmaConversionServer requiredService13 = serviceProvider.GetRequiredService<SmaConversionServer>();
		int num = 15;
		List<ICgiServer> list = new List<ICgiServer>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<ICgiServer> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = requiredService2;
		num2++;
		span[num2] = requiredService3;
		num2++;
		span[num2] = new AiVerificationServerV2(requiredService);
		num2++;
		span[num2] = requiredService6;
		num2++;
		span[num2] = requiredService4;
		num2++;
		span[num2] = requiredService5;
		num2++;
		span[num2] = requiredService7;
		num2++;
		span[num2] = requiredService8;
		num2++;
		span[num2] = requiredService9;
		num2++;
		span[num2] = requiredService10;
		num2++;
		span[num2] = requiredService11;
		num2++;
		span[num2] = requiredService12;
		num2++;
		span[num2] = requiredService13;
		num2++;
		span[num2] = new ChatbotServer();
		num2++;
		span[num2] = new DataSourceServer();
		return list;
	}
}
