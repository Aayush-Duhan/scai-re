using System.Collections.Generic;
using System.IO.Abstractions;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Contracts.Controller;
using Mobilize.Common.Contracts.Licensing;
using Mobilize.Common.Controller.Extensions;
using Mobilize.Common.Controller.Initialization;
using Mobilize.Common.Controller.Interfaces;
using Mobilize.Common.Controller.Licensing;
using Mobilize.Common.Controller.Model;
using Mobilize.Common.Controller.Services;
using Mobilize.Common.Controller.Telemetry;
using Mobilize.Common.Controller.TrialMode;
using Mobilize.Common.Controller.Utilities;
using Mobilize.Common.Utils.LoggerUtils;
using Mobilize.Product.Licensing.Manager;
using Mobilize.Product.Licensing.Manager.Interfaces;
using Mobilize.Product.Licensing.Manager.Interfaces.Cryptography;
using Mobilize.Product.Licensing.Manager.Services;
using Snowflake.SnowConvert.Contracts.Telemetry;

namespace Mobilize.Common.Controller;

public class ControllerDependenciesInitializer
{
	private const string SnowflakeApiBaseUrl = "/api/snowflake";

	private readonly IController controller;

	private readonly ControllerSettings settings;

	private readonly LoggerManager loggerManager;

	private readonly bool isDemoMode;

	public ControllerDependenciesInitializer(IController controller, ControllerSettings settings, LoggerManager loggerManager, bool isDemoMode = false)
	{
		this.controller = controller;
		this.settings = settings;
		this.loggerManager = loggerManager;
		this.isDemoMode = isDemoMode;
	}

	public ControllerDependencies SetupDependencies(ControllerDependencies dependencies, bool alwaysUseLicenseManager = false, ITelemetryEventDescriptor telemetryEventDescriptor = null)
	{
		if (dependencies == null)
		{
			dependencies = new ControllerDependencies();
		}
		ControllerDependencies controllerDependencies = dependencies;
		if (controllerDependencies.ControllerLogger == null)
		{
			ILogger logger = (controllerDependencies.ControllerLogger = loggerManager.CreateAndInitializeLoggerForController());
		}
		controllerDependencies = dependencies;
		if (controllerDependencies.CryptographyService == null)
		{
			IPublicCryptoService publicCryptoService = (controllerDependencies.CryptographyService = CryptoService.CreatePublicCryptoService(settings.KeySuite));
		}
		controllerDependencies = dependencies;
		if (controllerDependencies.ProfileManager == null)
		{
			IProfileManager profileManager = (controllerDependencies.ProfileManager = new ProfileManager(dependencies.CryptographyService, settings.LicenseSettings.IsDev));
		}
		ExecutionDataEnvironment executionEnvironmentData = new ExecutionEnvironment(dependencies.ControllerLogger).GetExecutionEnvironmentData(controller.SessionId);
		controllerDependencies = dependencies;
		if (controllerDependencies.ControllerMonitor == null)
		{
			Mobilize.Common.Controller.Interfaces.IControllerMonitor controllerMonitor = (controllerDependencies.ControllerMonitor = CreateControllerMonitor(executionEnvironmentData, telemetryEventDescriptor));
		}
		controllerDependencies = dependencies;
		if (controllerDependencies.AssessmentModelManager == null)
		{
			AssessmentModelManager assessmentModelManager = (controllerDependencies.AssessmentModelManager = CreateAssessmentModelManager(executionEnvironmentData));
		}
		controllerDependencies = dependencies;
		if (controllerDependencies.FileSystemValidator == null)
		{
			IFileSystemValidator fileSystemValidator = (controllerDependencies.FileSystemValidator = CreateFileSystemValidator());
		}
		controllerDependencies = dependencies;
		if (controllerDependencies.LicenseManager == null)
		{
			ILicenseManager licenseManager = (controllerDependencies.LicenseManager = CreateLicenseManager(dependencies.ControllerLogger, dependencies.CryptographyService, dependencies.ProfileManager, alwaysUseLicenseManager));
		}
		controllerDependencies = dependencies;
		if (controllerDependencies.Uploader == null)
		{
			IUploader uploader = (controllerDependencies.Uploader = CreateUploader(dependencies.ControllerLogger));
		}
		controllerDependencies = dependencies;
		if (controllerDependencies.FingerprintManager == null)
		{
			IFingerprintManager fingerprintManager = (controllerDependencies.FingerprintManager = new FingerprintManager());
		}
		controllerDependencies = dependencies;
		if (controllerDependencies.TrialModeManager == null)
		{
			ITrialModeManager trialModeManager = (controllerDependencies.TrialModeManager = new TrialModeManager(settings.ShouldEncryptedFilesBeGeneratedInAssessmentMode, settings.PipeName));
		}
		controllerDependencies = dependencies;
		if (controllerDependencies.InitializationManager == null)
		{
			InitializationManager initializationManager = (controllerDependencies.InitializationManager = new InitializationManager(dependencies.ControllerLogger));
		}
		controllerDependencies = dependencies;
		if (controllerDependencies.InitializationTasks == null)
		{
			ICollection<IInitializationTask> collection = (controllerDependencies.InitializationTasks = CreateInitializationTasks(settings.AssessmentApiUri, new HttpClientWrapper(), dependencies.ControllerLogger));
		}
		return dependencies;
	}

	private static ICollection<IInitializationTask> CreateInitializationTasks(string assessmentApiUri, IHttpClient httpClient, ILogger logger)
	{
		IConversionStatusService conversionStatusService = CreateConversionStatusService(assessmentApiUri, httpClient, logger, "ConversionStatusPySpark.csv", "/api/snowflake/GetConversionStatusPySpark");
		IConversionStatusService conversionStatusService2 = CreateConversionStatusService(assessmentApiUri, httpClient, logger, "ConversionStatusSclSpark.csv", "/api/snowflake/GetConversionStatusSclSpark");
		return new List<IInitializationTask>
		{
			new ConversionStatusUpdateTask(conversionStatusService, logger),
			new ConversionStatusUpdateTask(conversionStatusService2, logger)
		};
	}

	private static IConversionStatusService CreateConversionStatusService(string assessmentApiUri, IHttpClient httpClient, ILogger logger, string fileName, string apiEndpoint)
	{
		FilePathProvider filePathProvider = new FilePathProvider(new FileSystem());
		CsvService csvService = new CsvService(logger);
		return new ConversionStatusService(assessmentApiUri, httpClient, logger, filePathProvider, csvService, fileName, apiEndpoint);
	}

	private IUploader CreateUploader(ILogger logger)
	{
		return new Uploader(settings.AssessmentApiUri, logger, settings.HasPermissionToUploadAssessmentData);
	}

	private Mobilize.Common.Controller.Interfaces.IControllerMonitor CreateControllerMonitor(ExecutionDataEnvironment executionDataEnvironment, ITelemetryEventDescriptor telemetryEventDescriptor)
	{
		return new ControllerMonitor(settings.InstrumentationKey, settings.TelemetryApiUri, executionDataEnvironment, settings.CodeProcessorProduct.GetDescriptor(), settings.HasPermissionToUploadTelemetryData, null, telemetryEventDescriptor);
	}

	private ILicenseManager CreateLicenseManager(ILogger logger, IPublicCryptoService cryptoService, IProfileManager profileManager, bool alwaysUseLicenseManager = false)
	{
		if (isDemoMode)
		{
			return new DemoLicenseManager(logger, cryptoService, profileManager, settings.LicenseSettings, settings.SerializedDemoFingerprints);
		}
		if (settings.CodeProcessorProduct.RequiresLicense || alwaysUseLicenseManager)
		{
			return new LicenseManager(settings.LicenseSettings, cryptoService);
		}
		return new NullLicenseManager(logger, cryptoService, profileManager, settings.LicenseSettings);
	}

	private FileSystemValidator CreateFileSystemValidator()
	{
		List<string> list = new List<string>();
		ICodeProcessorWorker[] codeProcessorWorkers = settings.CodeProcessorWorkers;
		foreach (ICodeProcessorWorker codeProcessorWorker in codeProcessorWorkers)
		{
			list.AddRange(codeProcessorWorker.SupportedExtensions);
		}
		return new FileSystemValidator(new ProductSettings
		{
			Name = settings.CodeProcessorProduct.Name,
			SupportedExtensions = list
		});
	}

	private AssessmentModelManager CreateAssessmentModelManager(ExecutionDataEnvironment executionDataEnvironment)
	{
		return new AssessmentModelManager(executionDataEnvironment, controller, settings);
	}
}
