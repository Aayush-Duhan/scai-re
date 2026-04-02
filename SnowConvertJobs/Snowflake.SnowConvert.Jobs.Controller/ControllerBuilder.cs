using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Controller;
using Mobilize.Common.Controller.Utilities;
using Mobilize.Product.Licensing.Manager.DTOs;
using Snowflake.SnowConvert.Jobs.Controller.Configuration;
using Snowflake.SnowConvert.Jobs.Controller.Utils;
using Snowflake.SnowConvertDesktop.Common.Utils;

namespace Snowflake.SnowConvert.Jobs.Controller;

public class ControllerBuilder
{
	private static readonly Random Rng = new Random();

	private static string RandomString(int length)
	{
		return new string((from s in Enumerable.Repeat("ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789", length)
			select s[Rng.Next(s.Length)]).ToArray());
	}

	private static IsolationControllerSettings BuildIsolationControllerSettings(LicensingConfiguration config, StartupOptions startupOptions, ICodeProcessor initialProduct, List<IsolatedCodeProcessorFactory> factories, bool useSessionIdAsExecutionId)
	{
		return new IsolationControllerSettings(Guid.Parse(startupOptions.SessionId), assessmentApiUri: config.AssessmentApiUrl, telemetryApiUri: config.TelemetryApiUrl, pipeName: config.PipeName, keySuite: new KeySuite
		{
			SerializedRsaPublicKey = config.SerializedRsaPublicKey,
			AesKey = Convert.FromBase64String(config.Base64AesKey)
		}, shouldEncryptedFilesBeGeneratedInAssessmentMode: !startupOptions.IsSmaMode, instrumentationKey: startupOptions.InstrumentationKey, initialCodeProcessor: initialProduct, isolatedCodeProcessors: factories, hasPermissionToUploadTelemetryData: startupOptions.HasPermissionToReportTelemetryData, hasPermissionToUploadAssessmentData: startupOptions.HasPermissionToReportAssessmentData, additionalWorkersFactory: AdditionalCodeProcessorsFactory, logConfiguration: null, serializedDemoFingerprints: null, useSessionIdAsExecutionId: useSessionIdAsExecutionId, executeAdditionalWorkersLast: true);
	}

	public static List<ICodeProcessorWorker> AdditionalCodeProcessorsFactory()
	{
		int num = 1;
		List<ICodeProcessorWorker> list = new List<ICodeProcessorWorker>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<ICodeProcessorWorker> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = new GenericScannerWrapper();
		return list;
	}

	public static IsolationController BuildController(string environment, StartupOptions startupOptions, bool useSessionIdAsExecutionId = false, bool throwCodeProcessorExceptions = false, bool useStandardOutputFromChildrenProcesses = false, bool skipLicenseValidation = false)
	{
		LicensingConfiguration licensingConfiguration = BuildLicensingConfiguration(environment);
		string text = RandomString(3);
		licensingConfiguration.PipeName = (licensingConfiguration.PipeName + text).Substring(0, 6);
		CommonProcessVariables.PipeName = licensingConfiguration.PipeName;
		SnowConvertDesktopProduct initialProduct = new SnowConvertDesktopProduct();
		List<IsolatedCodeProcessorFactory> factories = CodeProcessorFactoryBuilder.CreateAllFactories(licensingConfiguration, environment, throwCodeProcessorExceptions, useStandardOutputFromChildrenProcesses, skipLicenseValidation);
		return new IsolationController(BuildIsolationControllerSettings(licensingConfiguration, startupOptions, initialProduct, factories, useSessionIdAsExecutionId), new VersionInfoProvider(), null, enableInitializationTasks: true);
	}

	public static LicensingConfiguration BuildLicensingConfiguration(string environment)
	{
		LicensingConfiguration licensingConfiguration;
		if (!(environment == "prod"))
		{
			if (environment == "stage")
			{
				licensingConfiguration = new ProdConfiguration();
				licensingConfiguration.Environment = "stage";
			}
			else
			{
				licensingConfiguration = new DevConfiguration();
				licensingConfiguration.Environment = "dev";
			}
		}
		else
		{
			licensingConfiguration = new ProdConfiguration();
			licensingConfiguration.Environment = "prod";
		}
		return licensingConfiguration;
	}
}
