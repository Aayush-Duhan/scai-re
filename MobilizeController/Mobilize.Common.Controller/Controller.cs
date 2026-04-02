using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using Mobilize.Common.Contracts.AssessmentModel;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Contracts.Controller;
using Mobilize.Common.Contracts.Fingerprint;
using Mobilize.Common.Contracts.Licensing;
using Mobilize.Common.Controller.ErrorHandling;
using Mobilize.Common.Controller.Extensions;
using Mobilize.Common.Controller.Interfaces;
using Mobilize.Common.Controller.Licensing;
using Mobilize.Common.Controller.Utilities;
using Mobilize.Common.Utils.LoggerUtils;
using Mobilize.Common.Utils.Progress;
using Mobilize.Product.Licensing.LicenseModel;
using Mobilize.Product.Licensing.LicenseModel.ErrorHandling;
using Mobilize.Product.Licensing.Manager;
using Mobilize.Product.Licensing.Manager.DTOs;
using Newtonsoft.Json.Linq;
using Snowflake.SnowConvert.Contracts.Telemetry;
using Snowflake.SnowConvert.TelemetryMonitor.Utils;

namespace Mobilize.Common.Controller;

[Serializable]
public class Controller : IController, IDisposable, IAssessmentModelHolder
{
	private ControllerSettings settings;

	private readonly LoggerManager loggerManager;

	private readonly ControllerErrorManager errorHandler;

	private readonly object lockObj;

	private CodeDescriptor codeDescriptor;

	private IFingerprint fingerprint;

	private ControllerExecuter controllerExecuter;

	private IProgressDescriptor progressDescriptor;

	private ILicenseModel licenseModel;

	protected ICodeProcessorWorker[] executableCodeProcessorWorkers;

	protected ControllerDependencies dependencies;

	protected readonly string codeProcessorProductId;

	protected ControllerValidator controllerValidator;

	private const string DefaultAccessLevel = "General Availability";

	private const string DefaultAccessLevelPrefix = "AL_General Availability";

	private const string InternalAccessLevel = "AL_Internal";

	private const string PrivatePreviewAccessLevel = "AL_Private Preview";

	private const string PublicPreviewAccessLevel = "AL_Public Preview";

	private static readonly Dictionary<string, int> AccessLevel = new Dictionary<string, int>
	{
		{ "AL_Internal", 1 },
		{ "AL_Private Preview", 2 },
		{ "AL_Public Preview", 3 },
		{ "AL_General Availability", 4 }
	};

	public IProgressDescriptor ProgressDescriptor => progressDescriptor;

	public IProgressDescriptor ScopeValidationProgressDescriptor { get; private set; }

	public ITelemetryEventDescriptor TelemetryEventDescriptor { get; }

	public IFileSystemValidator FileSystemValidator => dependencies.FileSystemValidator;

	public ITrialModeManager TrialModeManager => dependencies.TrialModeManager;

	public Guid SessionId => settings.SessionId;

	public string SessionDataDirectory => settings.PathForSessionData;

	public bool IsSessionDataDirectoryAvailable
	{
		get
		{
			return settings.IsPathForSessionDataAvailable;
		}
		set
		{
			settings.IsPathForSessionDataAvailable = value;
		}
	}

	public IAssessmentModelReader AssessmentModelReader => dependencies.AssessmentModelManager.AssessmentModelReader;

	public string AssessmentModelPath => dependencies.AssessmentModelManager.AssessmentModelOutputPath;

	public bool HasPermissionToReportTelemetryData
	{
		get
		{
			return dependencies.ControllerMonitor.IsTelemetryEnabled;
		}
		set
		{
			dependencies.ControllerMonitor.IsTelemetryEnabled = value;
		}
	}

	public bool HasPermissionToUploadAssessmentData
	{
		get
		{
			return dependencies.Uploader.HasPermissionToUploadAssessmentData;
		}
		set
		{
			dependencies.Uploader.HasPermissionToUploadAssessmentData = value;
		}
	}

	public Controller(ControllerSettings settings, ControllerDependencies dependencies = null, bool enableInitializationTasks = false)
	{
		codeProcessorProductId = Guid.NewGuid().ToString();
		this.settings = settings;
		loggerManager = new LoggerManager(this.settings, CodeProcessorErrorHandler);
		TelemetryEventDescriptor = new TelemetryEventDescriptor();
		this.dependencies = new ControllerDependenciesInitializer(this, this.settings, loggerManager).SetupDependencies(dependencies, alwaysUseLicenseManager: false, TelemetryEventDescriptor);
		if (this.dependencies.ControllerLogger != null)
		{
			this.dependencies.ControllerLogger.LogEventOcurred += ControllerErrorHandler;
			this.settings.CodeProcessorProduct.Logger = this.dependencies.ControllerLogger;
		}
		lockObj = new object();
		errorHandler = new ControllerErrorManager(this.dependencies.ControllerMonitor, this.dependencies.AssessmentModelManager.AssessmentModelWriter);
		controllerValidator = new ControllerValidator(codeProcessorProductId, this.dependencies, this.settings);
		controllerExecuter = new ControllerExecuter(this.dependencies, this.settings, loggerManager, codeDescriptor, SessionId, errorHandler, fingerprint);
		if (enableInitializationTasks)
		{
			this.dependencies.InitializationManager.StartAsyncInitialization(this.dependencies.InitializationTasks);
		}
	}

	protected void UpdateController(ICodeProcessorProduct newProduct, ICodeProcessorWorker[] newWorkers, LicenseSettings newLicenseSettings, bool isDemoMode = false, IFileSystemValidator fileSystemValidator = null)
	{
		lock (dependencies.LockObject)
		{
			settings.CodeProcessorProduct = newProduct;
			settings.CodeProcessorWorkers = newWorkers;
			settings.LicenseSettings = newLicenseSettings;
			TryToDisposeSingleUseDependencies();
			Mobilize.Common.Controller.Interfaces.IControllerMonitor controllerMonitor = dependencies.ControllerMonitor;
			IFingerprintManager fingerprintManager = dependencies.FingerprintManager;
			ControllerDependencies controllerDependencies = new ControllerDependencies(null, fileSystemValidator, null, controllerMonitor, null, null, fingerprintManager, dependencies.TrialModeManager, null, null, dependencies.InitializationManager);
			dependencies = new ControllerDependenciesInitializer(this, settings, loggerManager, isDemoMode).SetupDependencies(controllerDependencies);
			settings.CodeProcessorProduct.Logger = dependencies.ControllerLogger;
			controllerValidator = new ControllerValidator(codeProcessorProductId, dependencies, settings);
			controllerExecuter = new ControllerExecuter(dependencies, settings, loggerManager, codeDescriptor, SessionId, errorHandler, fingerprint);
		}
	}

	public string GetCodeProcessorVersion()
	{
		return settings.CodeProcessorProduct.GetVersion();
	}

	public ControllerExecutionResult Execute(ProductExecutionParameters productExecutionParameters)
	{
		dependencies.InitializationManager.WaitForInitializationCompletion();
		dependencies.InitializationManager.ApplyInitializationResults(productExecutionParameters.AdditionalParameters);
		controllerExecuter = new ControllerExecuter(dependencies, settings, loggerManager, codeDescriptor, SessionId, errorHandler, fingerprint);
		SetLicenseKeyInAssessmentModel();
		SetOwnerNameAndLicenseInExecutionParameters(productExecutionParameters);
		SetAccessLevel(productExecutionParameters);
		ControllerExecutionResult result = controllerExecuter.Execute(codeProcessorProductId, productExecutionParameters, executableCodeProcessorWorkers, settings.CodeProcessorProduct.IsAssessmentAutomaticallyUploaded);
		TryToDisposeSingleUseDependencies(productExecutionParameters);
		return result;
	}

	public IEnumerable<IScopeValidationResult> ValidateScope(ProductExecutionParameters productExecutionParameters)
	{
		List<IScopeValidationResult> list = new List<IScopeValidationResult>();
		foreach (ICodeProcessorWorker item in executableCodeProcessorWorkers.Where((ICodeProcessorWorker worker) => worker.MustValidateScope))
		{
			WorkerExecutionParameters workerExecutionParameters = ExecutionParametersManager.CreateCodeProcessorWorkerExecutionParameters(item, productExecutionParameters, productExecutionParameters.ExecutionMode, new ExecutionMetadata(licenseModel?.GUID ?? string.Empty, SessionId.ToString(), DateTime.Now.ToString(CultureInfo.InvariantCulture)));
			list.Add(item.ValidateScope(workerExecutionParameters));
		}
		return list;
	}

	private void TryToDisposeSingleUseDependencies(ProductExecutionParameters executionParameters)
	{
		string realControllerLogPath = dependencies.ControllerLogger.LogFilePath;
		TryToDisposeSingleUseDependencies();
		TryAndIgnoreExceptions(delegate
		{
			string name = new FileInfo(realControllerLogPath).Name;
			File.Copy(realControllerLogPath, Path.Combine(ExecutionParametersManager.GetLogsPathForController(executionParameters), name), overwrite: true);
		});
	}

	private void TryToDisposeSingleUseDependencies()
	{
		TryAndIgnoreExceptions(delegate
		{
			dependencies.ControllerLogger.Dispose();
		});
	}

	private void SetOwnerNameAndLicenseInExecutionParameters(ProductExecutionParameters productExecutionParameters)
	{
		ILicenseModel activeLicenseModel = dependencies.LicenseManager.ActiveLicenseModel;
		if (activeLicenseModel != null && !string.IsNullOrEmpty(activeLicenseModel.GUID))
		{
			productExecutionParameters.AdditionalParameters["OwnerName"] = activeLicenseModel.OwnerName;
			productExecutionParameters.AdditionalParameters["LicenseKey"] = activeLicenseModel.GUID;
		}
	}

	private void SetAccessLevel(ProductExecutionParameters productExecutionParameters)
	{
		string key = GetCustomFeaturesFlags().First().Key;
		if (key != null)
		{
			productExecutionParameters.AdditionalParameters["AccessLevel"] = key;
		}
	}

	public Dictionary<string, List<string>> GetCustomFeaturesFlags()
	{
		IReadOnlyList<ILicenseModel> installedLicenses = dependencies.ProfileManager.GetInstalledLicenses();
		foreach (ILicenseModel item in installedLicenses)
		{
			dependencies.LicenseManager.TryInstallAndActivateLicense(item.GUID, out IError _, isUpdating: true);
		}
		if (installedLicenses.Count > 0)
		{
			ILicenseModel licenseWithHighPriority = GetLicenseWithHighPriority(installedLicenses);
			if (licenseWithHighPriority != null)
			{
				Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
				string text = "AL_";
				dictionary.Add(GetAccessLevel(licenseWithHighPriority).Substring(text.Length), GetFeaturesFlags(licenseWithHighPriority));
				return dictionary;
			}
		}
		return new Dictionary<string, List<string>> { 
		{
			"General Availability",
			new List<string>()
		} };
	}

	private ILicenseModel GetLicenseWithHighPriority(IReadOnlyList<ILicenseModel> licenses)
	{
		string key = "AL_General Availability";
		ILicenseModel licenseModel = licenses.OrderByDescending((ILicenseModel lic) => lic.EndDate).First();
		foreach (ILicenseModel license in licenses)
		{
			string accessLevel = GetAccessLevel(license);
			if (AccessLevel[accessLevel] == AccessLevel[key] && license.AllowedCustomFeatures.Count > licenseModel.AllowedCustomFeatures.Count)
			{
				licenseModel = license;
			}
			if (AccessLevel[accessLevel] < AccessLevel[key])
			{
				key = accessLevel;
				licenseModel = license;
			}
		}
		return licenseModel;
	}

	private List<string> GetFeaturesFlags(ILicenseModel license)
	{
		string value = "AL_";
		List<string> list = new List<string>();
		foreach (string allowedCustomFeature in license.AllowedCustomFeatures)
		{
			if (!allowedCustomFeature.StartsWith(value))
			{
				list.Add(allowedCustomFeature);
			}
		}
		return list;
	}

	private string GetAccessLevel(ILicenseModel license)
	{
		string value = "AL_";
		foreach (string allowedCustomFeature in license.AllowedCustomFeatures)
		{
			if (allowedCustomFeature.StartsWith(value))
			{
				return allowedCustomFeature;
			}
		}
		return "AL_General Availability";
	}

	[ExcludeFromCodeCoverage]
	public bool CancelCodeProcessorExecution()
	{
		try
		{
			ICodeProcessorWorker[] array = executableCodeProcessorWorkers;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Cancel();
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	public Status ActivateOrInstallLicense(string licenseKey)
	{
		return ActivateOrInstallLicense(licenseKey, dependencies.LicenseManager);
	}

	public Status ActivateOrInstallLicenseFromFile(string licenseFilePath)
	{
		return ActivateOrInstallLicenseFromFile(licenseFilePath, dependencies.LicenseManager);
	}

	public Status ActivateOrInstallLicenseFromFile(string licensePath, string productName)
	{
		LicenseSettings licenseSettings = LicenseSettingsCopier.CopyLicenseSettings(settings.LicenseSettings);
		licenseSettings.Product = productName;
		ILicenseManager licenseManager = new LicenseManager(licenseSettings, dependencies.CryptographyService);
		return ActivateOrInstallLicenseFromFile(licensePath, licenseManager);
	}

	private Status ActivateOrInstallLicense(string licenseKey, ILicenseManager licenseManager)
	{
		string text;
		if (licenseKey.Length < 4)
		{
			text = string.Empty;
		}
		else
		{
			int length = licenseKey.Length;
			int num = length - 4;
			text = licenseKey.Substring(num, length - num);
		}
		string text2 = text;
		IError error;
		return ActivateOrInstallLicense(licenseKey, licenseManager, "Starting to install license with key that ends with: " + text2, "There was an exception trying to install the license: ", (ILicenseManager innerLicenseManager, string innerLicenseKey) => (innerLicenseManager.TryInstallAndActivateLicense(innerLicenseKey, out error), error), delegate(Mobilize.Common.Controller.Interfaces.IControllerMonitor innerControllerMonitor, string innerLicenseKey, bool successfulAction, string message)
		{
			innerControllerMonitor.ReportLicenseActivationEvent(codeProcessorProductId, innerLicenseKey, successfulAction, message);
		});
	}

	private Status ActivateOrInstallLicense(string licenseData, ILicenseManager licenseManager, string processStartMessage, string errorMessagePrefix, Func<ILicenseManager, string, (bool, IError)> licenseActivatorFunction, Action<Mobilize.Common.Controller.Interfaces.IControllerMonitor, string, bool, string> reportLicenseActivationEvent)
	{
		try
		{
			dependencies.ControllerLogger.LogInfo(processStartMessage);
			var (flag, error) = licenseActivatorFunction(licenseManager, licenseData);
			Status status;
			if (flag)
			{
				dependencies.ControllerLogger.LogInfo("License installation result: Success");
				dependencies.AssessmentModelManager.AssessmentModelWriter.SetLicenseId(licenseManager.ActiveLicenseModel?.GUID ?? string.Empty);
				status = new Status(null);
			}
			else
			{
				dependencies.ControllerLogger.LogInfo("License installation result: Failed\nLicense installation message: " + error.Message);
				status = new Status(error);
			}
			reportLicenseActivationEvent(dependencies.ControllerMonitor, licenseData, status.Successful, status.Message);
			return status;
		}
		catch (LicensingException ex)
		{
			dependencies.ControllerLogger.LogError(ex.Message, errorMessagePrefix + licenseData);
			return new Status(ex.Error);
		}
		catch (Exception ex2)
		{
			dependencies.ControllerLogger.LogError(ex2.Message, errorMessagePrefix + licenseData);
			return new Status(LicensingErrorFactory.CreateUnexpectedLicensingError(ex2));
		}
	}

	private Status ActivateOrInstallLicenseFromFile(string licenseFilePath, ILicenseManager licenseManager)
	{
		IError error;
		return ActivateOrInstallLicense(licenseFilePath, licenseManager, "Starting to install license from file path: " + licenseFilePath, "There was an exception trying to install the license from file path: ", (ILicenseManager innerLicenseManager, string innerLicenseFilePath) => (licenseManager.TryInstallAndActivateLicenseFromFile(innerLicenseFilePath, out error), error), delegate(Mobilize.Common.Controller.Interfaces.IControllerMonitor innerControllerMonitor, string innerLicenseFilePath, bool successfulAction, string message)
		{
			dependencies.ControllerMonitor.ReportLicenseActivationFromPathEvent(codeProcessorProductId, innerLicenseFilePath, successfulAction, message);
		});
	}

	public ILicenseModel GetActiveLicense()
	{
		try
		{
			dependencies.ControllerLogger.LogDebug("Getting license");
			if (!dependencies.LicenseManager.TryLoadActiveLicense(out ILicenseModel result, out IError error))
			{
				dependencies.ControllerLogger.LogDebug("License information" + "\n\tStatus: Failed" + "\n\tMessage: " + error.Message);
			}
			else
			{
				dependencies.ControllerLogger.LogDebug("License information" + "\n\tStatus: Successful");
			}
			return result;
		}
		catch (Exception exception)
		{
			dependencies.ControllerLogger.LogError(exception, "There was an exception trying to get an active license");
			return null;
		}
	}

	public ControllerValidationResult ValidateAndGetCodeDescriptor(ProductExecutionParameters productExecutionParameters, string licenseKey = null)
	{
		try
		{
			settings.LicenseSettings.IsOnlineValidation = !string.IsNullOrEmpty(licenseKey);
			CodeDescriptor codeDescriptor;
			IFingerprint inputCodeFingerprint;
			ControllerValidationResult result = controllerValidator.ValidateAndGetCodeDescriptor(productExecutionParameters, out codeDescriptor, out inputCodeFingerprint, licenseKey);
			this.codeDescriptor = codeDescriptor;
			fingerprint = inputCodeFingerprint;
			if (!result.status.Successful)
			{
				return result;
			}
			if (settings.LicenseSettings.IsOnlineValidation)
			{
				SetLicenseKeyInAssessmentModel(dependencies.LicenseManager.ActiveLicenseModel);
			}
			CalculateProgressDescriptor();
			CalculateScopeValidationProgressDescriptor();
			if (AreThereValidExtensions())
			{
				return result;
			}
			IError error = new InvalidCodeDescriptorError("Extensions not found to execute with this tool");
			result.status = new Status(error);
			return result;
		}
		catch (Exception exception)
		{
			dependencies.ControllerLogger.LogError(exception, "There was an error while validating and getting the code descriptor");
			throw;
		}
	}

	protected virtual bool AreThereValidExtensions()
	{
		return executableCodeProcessorWorkers.Any();
	}

	public bool Upload(string userEmail = "")
	{
		return Upload(uploadLogsAndOutput: true, userEmail);
	}

	public bool Upload(bool uploadLogsAndOutput, string userEmail = "")
	{
		return controllerExecuter.Upload(userEmail, "", "", uploadLogsAndOutput);
	}

	public bool TryGenerateDatasets(string catalogName, long catalogVersion, JObject configuration, out string datasetsAsJson)
	{
		return controllerExecuter.TryGenerateDatasets(catalogName, catalogVersion, configuration, out datasetsAsJson);
	}

	public bool CreateConversionLicense(RequestConversionLicenseDto requestConversionLicenseDto)
	{
		return CreateConversionLicenseV2(requestConversionLicenseDto).Successful;
	}

	public Status CreateConversionLicenseV2(RequestConversionLicenseDto requestConversionLicenseDto)
	{
		dependencies.ControllerLogger.LogInfo("Conversion license creation has been requested.");
		if (!dependencies.LicenseManager.CreateConversionLicense(requestConversionLicenseDto, out IError error))
		{
			dependencies.ControllerLogger.LogError(error.Message, "An error occurred trying to create a conversion license.");
			return new Status(error);
		}
		dependencies.ControllerLogger.LogInfo("Conversion license created successfully.");
		return new Status(null);
	}

	public Status ActivateOrInstallFreeLicenseByProperty(string propertyName, string propertyValue)
	{
		try
		{
			dependencies.ControllerLogger.LogInfo("Searching license to install by the property: " + propertyName);
			Status status;
			if (dependencies.LicenseManager.TryInstallAndActivateFreeLicenseByProperty(propertyName, propertyValue, out IError error))
			{
				dependencies.ControllerLogger.LogInfo("License installation result: Success");
				SetLicenseKeyInAssessmentModel();
				status = new Status(null);
			}
			else
			{
				dependencies.ControllerLogger.LogInfo("License installation result: Failed\nLicense installation message: " + error.Message);
				status = new Status(error);
			}
			dependencies.ControllerMonitor.ReportLicenseActivationEvent(codeProcessorProductId.ToString(), licenseModel?.GUID, status.Successful, status.Message);
			return status;
		}
		catch (LicensingException ex)
		{
			dependencies.ControllerLogger.LogError(ex.Message, "There was an exception trying to install the license by the property: " + propertyName);
			return new Status(ex.Error);
		}
		catch (Exception ex2)
		{
			dependencies.ControllerLogger.LogError(ex2.Message, "There was an exception trying to install the license by the property: " + propertyName);
			return new Status(LicensingErrorFactory.CreateUnexpectedLicensingError(ex2));
		}
	}

	public bool TryInstallFreeLicenseAndGetKey(string propertyName, string propertyValue, out string licenseKey, out IError error)
	{
		if (!dependencies.LicenseManager.TryInstallAndActivateFreeLicenseByProperty(propertyName, propertyValue, out error))
		{
			licenseKey = null;
			return false;
		}
		licenseKey = dependencies.LicenseManager.ActiveLicenseModel?.GUID;
		return true;
	}

	public ILicenseModel UseFreeLicenseManager()
	{
		dependencies.LicenseManager = new FreeLicenseManager(dependencies.ControllerLogger, dependencies.CryptographyService, dependencies.ProfileManager, settings.LicenseSettings);
		return GetActiveLicense();
	}

	public bool CreateFreeProductLicense(string ownerEmail)
	{
		dependencies.ControllerLogger.LogInfo("Free product license creation has been requested.");
		if (!dependencies.LicenseManager.TryCreateFreeProductLicense(ownerEmail, out IError error))
		{
			dependencies.ControllerLogger.LogError(error.Message, "An error occurred trying to create a free product license.");
			return false;
		}
		dependencies.ControllerLogger.LogInfo("Free product license created successfully.");
		return true;
	}

	public void ChangeActiveCodeProcessor(ICodeProcessor codeProcessor, LicenseSettings licenseSettings)
	{
		settings.LicenseSettings = licenseSettings;
		settings.CodeProcessorProduct = codeProcessor;
		settings.CodeProcessorWorkers = new ICodeProcessorWorker[1] { codeProcessor };
	}

	private void ControllerErrorHandler(object sender, LogEventOcurredEventArgs args)
	{
		if (args.Exception != null)
		{
			errorHandler.ReportControllerException(codeProcessorProductId, args.Exception, args.Details);
		}
		else if (args.Message != null)
		{
			errorHandler.ReportControllerError(codeProcessorProductId, args.Message, args.Details);
		}
	}

	private void CodeProcessorErrorHandler(object sender, LogEventOcurredEventArgs args)
	{
		lock (lockObj)
		{
			WorkerMetadata metadataOfWorkerAssociatedToLogger = loggerManager.GetMetadataOfWorkerAssociatedToLogger((ILogger)sender);
			if (args.Exception != null)
			{
				errorHandler.ReportCodeProcessorException(metadataOfWorkerAssociatedToLogger.ExecutionId, metadataOfWorkerAssociatedToLogger.CodeProcessorWorker.GetDescriptor(), args.Exception, args.Details);
			}
			else if (args.Message != null)
			{
				errorHandler.ReportCodeProcessorError(metadataOfWorkerAssociatedToLogger.ExecutionId, metadataOfWorkerAssociatedToLogger.CodeProcessorWorker.GetDescriptor(), args.Message, args.Details);
			}
		}
	}

	private void SetLicenseKeyInAssessmentModel()
	{
		licenseModel = GetActiveLicense();
		SetLicenseKeyInAssessmentModel(licenseModel);
	}

	private void SetLicenseKeyInAssessmentModel(ILicenseModel licenseModel)
	{
		if (licenseModel != null)
		{
			dependencies.AssessmentModelManager.AssessmentModelWriter.SetLicenseId(licenseModel.GUID);
		}
	}

	private void CalculateProgressDescriptor()
	{
		executableCodeProcessorWorkers = settings.CodeProcessorWorkers.Where((ICodeProcessorWorker worker) => CanWorkerBeExecuted(worker)).ToArray();
		if (settings.CodeProcessorWorkers.Length > 1)
		{
			IEnumerable<SubProgressDescriptor> subProgressDescriptors = executableCodeProcessorWorkers.Select((ICodeProcessorWorker x) => new SubProgressDescriptor(1f, x.ProgressDescriptor));
			progressDescriptor = new CompoundProgressDescriptor("Overall progress", subProgressDescriptors);
		}
		else
		{
			progressDescriptor = settings.CodeProcessorWorkers.First().ProgressDescriptor;
		}
	}

	private void CalculateScopeValidationProgressDescriptor()
	{
		List<ICodeProcessorWorker> list = executableCodeProcessorWorkers.Where((ICodeProcessorWorker worker) => worker.MustValidateScope).ToList();
		int count = list.Count;
		if (count <= 1)
		{
			if (count == 0)
			{
				SingleProgressDescriptor singleProgressDescriptor = (SingleProgressDescriptor)(ScopeValidationProgressDescriptor = new SingleProgressDescriptor("Overall progress"));
				singleProgressDescriptor.UpdateState(ProgressStatus.Completed);
			}
			else
			{
				ScopeValidationProgressDescriptor = list.First().ScopeValidationProgressDescriptor;
			}
		}
		else
		{
			ScopeValidationProgressDescriptor = new CompoundProgressDescriptor("Overall progress", list.Select((ICodeProcessorWorker worker) => new SubProgressDescriptor(1f, worker.ScopeValidationProgressDescriptor)));
		}
	}

	private bool CanWorkerBeExecuted(ICodeProcessorWorker worker)
	{
		bool num = controllerValidator.CanWorkerBeExecuted(worker.SupportedExtensions);
		if (!num)
		{
			string text = string.Join(",", worker.SupportedExtensions);
			dependencies.ControllerLogger.LogWarning("The code processor worker " + worker.Name + " cannot run because it didn't find any of the following supported extensions: " + text);
		}
		return num;
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			TryAndIgnoreExceptions(delegate
			{
				dependencies.ControllerMonitor.Dispose();
			});
			TryAndIgnoreExceptions(delegate
			{
				dependencies.ControllerLogger.Dispose();
			});
			TryAndIgnoreExceptions(delegate
			{
				dependencies.AssessmentModelManager.AssessmentModelWriter.FinalizeControllerExecution(new ExecutionStatus(FinalResult.Success));
			});
			TryAndIgnoreExceptions(delegate
			{
				dependencies.AssessmentModelManager.AssessmentModelWriter.Dispose();
			});
		}
	}

	protected static bool TryAndIgnoreExceptions(Action action)
	{
		try
		{
			action();
			return true;
		}
		catch
		{
			return false;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
