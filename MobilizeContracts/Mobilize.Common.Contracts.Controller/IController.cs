using System;
using System.Collections.Generic;
using Mobilize.Common.Contracts.AssessmentModel;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Contracts.Licensing;
using Mobilize.Common.Utils.Progress;
using Newtonsoft.Json.Linq;
using Snowflake.SnowConvert.Contracts.Telemetry;

namespace Mobilize.Common.Contracts.Controller;

public interface IController : IDisposable, IAssessmentModelHolder
{
	IProgressDescriptor ProgressDescriptor { get; }

	IProgressDescriptor ScopeValidationProgressDescriptor { get; }

	ITelemetryEventDescriptor TelemetryEventDescriptor { get; }

	IFileSystemValidator FileSystemValidator { get; }

	Guid SessionId { get; }

	string GetCodeProcessorVersion();

	ControllerValidationResult ValidateAndGetCodeDescriptor(ProductExecutionParameters productExecutionParameters, string licenseKey = null);

	ControllerExecutionResult Execute(ProductExecutionParameters productExecutionParameters);

	IEnumerable<IScopeValidationResult> ValidateScope(ProductExecutionParameters productExecutionParameters);

	bool CancelCodeProcessorExecution();

	Status ActivateOrInstallLicense(string licenseKey);

	Status ActivateOrInstallFreeLicenseByProperty(string propertyName, string propertyValue);

	ILicenseModel GetActiveLicense();

	bool Upload(string userEmail = "");

	ILicenseModel UseFreeLicenseManager();

	bool CreateFreeProductLicense(string ownerEmail);

	bool TryGenerateDatasets(string catalogName, long catalogVersion, JObject configuration, out string datasetsAsJson);

	bool CreateConversionLicense(RequestConversionLicenseDto requestConversionLicenseDto);

	Status CreateConversionLicenseV2(RequestConversionLicenseDto requestConversionLicenseDto);
}
