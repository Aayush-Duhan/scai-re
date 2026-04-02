using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mobilize.Common.Contracts.AssessmentModel;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Contracts.Controller;
using Mobilize.Common.Contracts.Licensing;
using Mobilize.Common.Controller.Interfaces;
using Mobilize.Common.Controller.Model;
using Mobilize.Common.Controller.Utilities;
using Mobilize.Product.Licensing.Manager.DTOs;

namespace Mobilize.Common.Controller;

public class IsolationController : Controller, IIsolationController, IController, IDisposable, IAssessmentModelHolder
{
	private readonly bool additionalWorkersLast;

	private readonly IVersionInfoProvider versionInfoProvider;

	private readonly Dictionary<string, IsolatedCodeProcessorFactory> mapIsolatedCodeProcessors;

	private bool disposed;

	private IIsolatedCodeProcessor? activeIsolatedCodeProcessor;

	private string? currentIsolatedCodeProcessorName;

	private ExecutionMode currentExecutionMode;

	private bool currentIsDemoMode;

	private readonly Func<List<ICodeProcessorWorker>> additionalWorkersFactory;

	private List<ICodeProcessorWorker> currentWorkers;

	public IsolationController(IsolationControllerSettings isolationControllerSettings, IVersionInfoProvider versionInfoProvider, ControllerDependencies? controllerDependencies = null, bool enableInitializationTasks = false)
		: base(isolationControllerSettings, controllerDependencies, enableInitializationTasks)
	{
		this.versionInfoProvider = versionInfoProvider;
		currentWorkers = new List<ICodeProcessorWorker>();
		disposed = false;
		activeIsolatedCodeProcessor = null;
		currentIsolatedCodeProcessorName = null;
		additionalWorkersFactory = isolationControllerSettings.AdditionalWorkersFactory ?? new Func<List<ICodeProcessorWorker>>(CreateEmptyWorkersList);
		mapIsolatedCodeProcessors = new Dictionary<string, IsolatedCodeProcessorFactory>();
		foreach (IsolatedCodeProcessorFactory isolatedCodeProcessor in isolationControllerSettings.IsolatedCodeProcessors)
		{
			mapIsolatedCodeProcessors.Add(isolatedCodeProcessor.Name, isolatedCodeProcessor);
		}
		currentExecutionMode = ExecutionMode.Conversion;
		currentIsDemoMode = false;
		additionalWorkersLast = isolationControllerSettings.ExecuteAdditionalWorkersLast;
	}

	public bool ChangeActiveCodeProcessor(string newIsolatedCodeProcessorName, ExecutionMode executionMode, bool isDemoMode, bool isReset = false)
	{
		if (!isReset && currentIsolatedCodeProcessorName == newIsolatedCodeProcessorName && currentExecutionMode == executionMode && currentIsDemoMode == isDemoMode)
		{
			return true;
		}
		if (!TryDisposeCodeProcessors().Result)
		{
			return false;
		}
		if (!mapIsolatedCodeProcessors.TryGetValue(newIsolatedCodeProcessorName, out IsolatedCodeProcessorFactory value) || value == null)
		{
			return false;
		}
		activeIsolatedCodeProcessor = value.Initialize(executionMode);
		StartActiveIsolatedCodeProcessor(isDemoMode);
		currentIsolatedCodeProcessorName = newIsolatedCodeProcessorName;
		currentExecutionMode = executionMode;
		currentIsDemoMode = isDemoMode;
		dependencies.ControllerMonitor.ReportChangeActiveCodeProcessor(currentIsolatedCodeProcessorName);
		return true;
	}

	public bool ResetActiveCodeProcessor(ExecutionMode executionMode, bool isDemoMode)
	{
		if (currentIsolatedCodeProcessorName == null)
		{
			return false;
		}
		return ChangeActiveCodeProcessor(currentIsolatedCodeProcessorName, executionMode, isDemoMode, isReset: true);
	}

	private void StartActiveIsolatedCodeProcessor(bool isDemoMode)
	{
		try
		{
			if (activeIsolatedCodeProcessor != null)
			{
				activeIsolatedCodeProcessor.StartConnection();
				ICodeProcessorProduct codeProcessorProduct = activeIsolatedCodeProcessor;
				currentWorkers = additionalWorkersFactory();
				if (additionalWorkersLast)
				{
					currentWorkers.Insert(0, activeIsolatedCodeProcessor);
				}
				else
				{
					currentWorkers.Add(activeIsolatedCodeProcessor);
				}
				LicenseSettings licenseSettings = activeIsolatedCodeProcessor.LicenseSettings;
				UpdateController(codeProcessorProduct, currentWorkers.ToArray(), licenseSettings, isDemoMode, CreateFileSystemValidator(codeProcessorProduct, activeIsolatedCodeProcessor.SupportedExtensions));
			}
		}
		catch (Exception value)
		{
			throw new CodeProcessorException($"Failed to start isolated code processor. Exception: {value}");
		}
	}

	private static IFileSystemValidator CreateFileSystemValidator(ICodeProcessorProduct product, IEnumerable<string> supportedExtensions)
	{
		return new FileSystemValidator(new ProductSettings
		{
			Name = product.Name,
			SupportedExtensions = supportedExtensions
		});
	}

	public string[] GetFolderContent(string folderPath, IEnumerable<string>? supportedExtensions = null)
	{
		return FileSystemManager.GetFolderContent(folderPath, supportedExtensions);
	}

	private async Task<bool> TryDisposeCodeProcessors()
	{
		if (activeIsolatedCodeProcessor == null)
		{
			return true;
		}
		try
		{
			bool activeIsolatedCodeProcessorDisconnected = await activeIsolatedCodeProcessor.Disconnect();
			foreach (ICodeProcessorWorker currentWorker in currentWorkers)
			{
				if (currentWorker is IAsyncDisposable asyncDisposable)
				{
					await asyncDisposable.DisposeAsync();
				}
			}
			return activeIsolatedCodeProcessorDisconnected;
		}
		catch
		{
			return false;
		}
	}

	public IEnumerable<ILicenseModel> GetInstalledLicenses()
	{
		return from license in dependencies.LicenseManager.GetInstalledLicenses()
			where license.ExecutionMode == ExecutionMode.Conversion
			select license;
	}

	public ILicenseModel? GetLicenseModelByKey(string licenseKey)
	{
		if (!dependencies.LicenseManager.GetLicenseModelByKey(licenseKey, out ILicenseModel queriedLicenseModel))
		{
			return null;
		}
		return queriedLicenseModel;
	}

	public ILicenseModel? GetLicenseModelByFilePath(string licenseFilePath)
	{
		if (dependencies.LicenseManager.GetLicenseModelByFilePath(licenseFilePath, out ILicenseModel queriedLicenseModel))
		{
			return queriedLicenseModel;
		}
		return null;
	}

	public AppVersionInfo GetAppVersionInfo()
	{
		return versionInfoProvider.GetVersionInfo();
	}

	protected override void Dispose(bool disposing)
	{
		if (!disposed)
		{
			base.Dispose(disposing);
			TryDisposeCodeProcessors().Wait();
			disposed = true;
		}
	}

	protected override bool AreThereValidExtensions()
	{
		return executableCodeProcessorWorkers.Contains(activeIsolatedCodeProcessor);
	}

	private static List<ICodeProcessorWorker> CreateEmptyWorkersList()
	{
		return new List<ICodeProcessorWorker>();
	}
}
