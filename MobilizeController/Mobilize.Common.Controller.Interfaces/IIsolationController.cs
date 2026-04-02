using System;
using System.Collections.Generic;
using Mobilize.Common.Contracts.AssessmentModel;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Contracts.Controller;
using Mobilize.Common.Contracts.Licensing;
using Mobilize.Common.Controller.Model;

namespace Mobilize.Common.Controller.Interfaces;

public interface IIsolationController : IController, IDisposable, IAssessmentModelHolder
{
	ITrialModeManager TrialModeManager { get; }

	bool HasPermissionToReportTelemetryData { get; set; }

	bool HasPermissionToUploadAssessmentData { get; set; }

	bool ChangeActiveCodeProcessor(string newIsolatedCodeProcessorName, ExecutionMode executionMode, bool isDemoMode, bool isReset = false);

	bool ResetActiveCodeProcessor(ExecutionMode executionMode, bool isDemoMode);

	IEnumerable<ILicenseModel> GetInstalledLicenses();

	Dictionary<string, List<string>> GetCustomFeaturesFlags();

	new Status ActivateOrInstallLicense(string licenseKey);

	Status ActivateOrInstallLicenseFromFile(string licenseFilePath);

	ILicenseModel GetLicenseModelByKey(string licenseKey);

	ILicenseModel GetLicenseModelByFilePath(string licenseFilePath);

	string[] GetFolderContent(string folderPath, IEnumerable<string>? supportedExtensions = null);

	AppVersionInfo GetAppVersionInfo();
}
