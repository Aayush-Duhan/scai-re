using System.Collections.Generic;
using Mobilize.Common.Contracts.Controller;
using Mobilize.Common.Contracts.Licensing;
using Mobilize.Common.Controller.Initialization;
using Mobilize.Common.Controller.Interfaces;
using Mobilize.Common.Controller.Utilities;
using Mobilize.Common.Utils.LoggerUtils;
using Mobilize.Product.Licensing.Manager.Interfaces;
using Mobilize.Product.Licensing.Manager.Interfaces.Cryptography;

namespace Mobilize.Common.Controller;

public class ControllerDependencies
{
	private ConcurrentLogger concurrentLogger;

	public ILogger ControllerLogger
	{
		get
		{
			return concurrentLogger;
		}
		set
		{
			if (value != null)
			{
				if (concurrentLogger == null)
				{
					concurrentLogger = new ConcurrentLogger(value);
				}
				else
				{
					concurrentLogger.UpdateInternalLogger(value);
				}
			}
		}
	}

	public IFileSystemValidator FileSystemValidator { get; set; }

	public ILicenseManager LicenseManager { get; set; }

	public Mobilize.Common.Controller.Interfaces.IControllerMonitor ControllerMonitor { get; set; }

	public AssessmentModelManager AssessmentModelManager { get; set; }

	public IUploader Uploader { get; set; }

	public IFingerprintManager FingerprintManager { get; set; }

	public IPublicCryptoService CryptographyService { get; set; }

	public IProfileManager ProfileManager { get; set; }

	public object LockObject => concurrentLogger.LockObject;

	public ITrialModeManager TrialModeManager { get; set; }

	public ICollection<IInitializationTask> InitializationTasks { get; set; }

	public InitializationManager InitializationManager { get; set; }

	public ControllerDependencies(ILogger controllerLogger = null, IFileSystemValidator fileSystemValidator = null, ILicenseManager licenseManager = null, Mobilize.Common.Controller.Interfaces.IControllerMonitor controllerMonitor = null, AssessmentModelManager assessmentModelManager = null, IUploader uploader = null, IFingerprintManager fingerprintManager = null, ITrialModeManager trialModeManager = null, IProfileManager profileManager = null, ICollection<IInitializationTask> initializationTasks = null, InitializationManager initializationManager = null)
	{
		ControllerLogger = controllerLogger;
		FileSystemValidator = fileSystemValidator;
		LicenseManager = licenseManager;
		ControllerMonitor = controllerMonitor;
		AssessmentModelManager = assessmentModelManager;
		Uploader = uploader;
		FingerprintManager = fingerprintManager;
		TrialModeManager = trialModeManager;
		ProfileManager = profileManager;
		InitializationTasks = initializationTasks;
		InitializationManager = initializationManager;
	}
}
