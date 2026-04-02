using System;
using System.Collections.Generic;
using System.Linq;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Contracts.Controller;
using Mobilize.Common.Contracts.Fingerprint;
using Mobilize.Common.Contracts.Licensing;
using Mobilize.Common.Controller.ErrorHandling;
using Mobilize.Common.Controller.Extensions;
using Mobilize.Common.Controller.Utilities;

namespace Mobilize.Common.Controller;

public class ControllerValidator
{
	private readonly ControllerDependencies dependencies;

	private readonly ControllerSettings settings;

	private readonly string codeProcessorProductId;

	private CodeDescriptor codeDescriptor;

	public ControllerValidator(string codeProcessorProductId, ControllerDependencies dependencies, ControllerSettings settings)
	{
		this.codeProcessorProductId = codeProcessorProductId;
		this.dependencies = dependencies;
		this.settings = settings;
	}

	public ControllerValidationResult ValidateAndGetCodeDescriptor(ProductExecutionParameters productExecutionParameters, out CodeDescriptor codeDescriptor, out IFingerprint inputCodeFingerprint, string licenseKey)
	{
		codeDescriptor = null;
		inputCodeFingerprint = null;
		Status status;
		if (TryValidateParameters(productExecutionParameters, out var error))
		{
			this.codeDescriptor = (codeDescriptor = TryGetCodeDescriptor(productExecutionParameters, out var error2));
			if (this.codeDescriptor == null)
			{
				status = new Status(error2);
			}
			else
			{
				inputCodeFingerprint = CalculateFingerprint(productExecutionParameters.InputPath, codeDescriptor);
				status = ValidateLicense(productExecutionParameters, codeDescriptor, inputCodeFingerprint, licenseKey);
			}
		}
		else
		{
			status = new Status(error);
		}
		return new ControllerValidationResult
		{
			codeDescriptor = codeDescriptor,
			status = status
		};
	}

	private Status ValidateLicense(ProductExecutionParameters productExecutionParameters, CodeDescriptor codeDescriptor, IFingerprint inputCodeFingerprint, string licenseKey)
	{
		if (!string.IsNullOrEmpty(licenseKey))
		{
			return TryValidateOnlineLicenseForExecution(licenseKey, this.codeDescriptor, productExecutionParameters.ExecutionMode, inputCodeFingerprint);
		}
		return ValidateActiveLicense(codeDescriptor, productExecutionParameters.ExecutionMode, inputCodeFingerprint);
	}

	private bool TryValidateParameters(ProductExecutionParameters productExecutionParameters, out IError error)
	{
		try
		{
			string errorMessage = string.Empty;
			if (ValidateParameters(productExecutionParameters, ref errorMessage))
			{
				error = null;
				return true;
			}
			error = new InvalidParametersError(errorMessage);
			return false;
		}
		catch (Exception ex)
		{
			string details = "There was an exception trying to validate parameters";
			dependencies.ControllerLogger.LogError(ex, details);
			error = new InvalidParametersError(ex.Message);
			return false;
		}
	}

	private CodeDescriptor TryGetCodeDescriptor(ProductExecutionParameters productExecutionParameters, out IError error)
	{
		try
		{
			error = null;
			return GetCodeDescriptor(productExecutionParameters.InputPath);
		}
		catch (Exception ex)
		{
			string details = "There was an exception getting the code descriptor";
			dependencies.ControllerLogger.LogError(ex, details);
			error = new InvalidCodeDescriptorError(ex.Message);
			return null;
		}
	}

	private IFingerprint CalculateFingerprint(string inputPath, CodeDescriptor codeDescriptor)
	{
		dependencies.ControllerLogger.LogDebug("Calculating fingerprint");
		IFingerprint fingerprint = dependencies.FingerprintManager.CreateFingerprintFromCodeDescriptor(inputPath, codeDescriptor);
		dependencies.ControllerLogger.LogDebug("Fingerprint information " + fingerprint.ToString());
		dependencies.ControllerMonitor.ReportFingerprintEvent(codeProcessorProductId, fingerprint.ToString());
		return fingerprint;
	}

	public bool CanWorkerBeExecuted(IEnumerable<string> supportedExtensions)
	{
		if (!supportedExtensions.Contains(".*"))
		{
			return supportedExtensions.Any((string x) => codeDescriptor != null && codeDescriptor.FoundExtensions.Contains(x));
		}
		return true;
	}

	private bool ValidateParameters(ProductExecutionParameters productExecutionParameters, ref string errorMessage)
	{
		dependencies.ControllerLogger.LogInfo("Starting to validate parameters");
		dependencies.ControllerLogger.LogInfo("Parameters to validate: " + productExecutionParameters.GetSummary());
		bool flag = settings.CodeProcessorProduct.ValidateParameters(productExecutionParameters, ref errorMessage);
		dependencies.ControllerLogger.LogInfo("Validation of parameters: " + (flag ? "Success" : "Fail"));
		if (!string.IsNullOrEmpty(errorMessage))
		{
			dependencies.ControllerLogger.LogError(errorMessage);
		}
		dependencies.ControllerMonitor.ReportParametersValidationEvent(codeProcessorProductId, flag, productExecutionParameters.ExecutionMode.ToString(), productExecutionParameters.AdditionalParameters, errorMessage);
		return flag;
	}

	private CodeDescriptor GetCodeDescriptor(string inputPath)
	{
		dependencies.ControllerLogger.LogDebug("Getting code descriptor");
		CodeDescriptor result = settings.CodeProcessorProduct.GetCodeDescriptor(inputPath);
		dependencies.ControllerLogger.LogDebug("Code descriptor information" + result.GetSummary());
		dependencies.ControllerMonitor.ReportCodeMetricsEvent(codeProcessorProductId, result);
		return result;
	}

	private Status ValidateActiveLicense(CodeDescriptor codeDescriptor, ExecutionMode requestedExecutionMode, IFingerprint fingerprint)
	{
		ILicenseModel activeLicenseModel = dependencies.LicenseManager.ActiveLicenseModel;
		dependencies.ControllerLogger.LogInfo("Starting to validate active license");
		IError error;
		Status status = ((!dependencies.LicenseManager.TryValidateActiveLicense(codeDescriptor, requestedExecutionMode, fingerprint, out error)) ? new Status(error) : Status.CreateSuccessfulValidationStatus());
		dependencies.ControllerLogger.LogInfo("Active license validation: " + status.Message);
		if (activeLicenseModel != null)
		{
			dependencies.ControllerLogger.LogDebug("License information" + activeLicenseModel.GetSummary());
			dependencies.ControllerMonitor.ReportLicenseDataEvent(codeProcessorProductId, PersonalIdentifiableInformationValidator.AnonymizeLicenseModel(activeLicenseModel));
			dependencies.ControllerMonitor.ReportLicenseValidationEvent(codeProcessorProductId, activeLicenseModel.GUID, status.Successful, status.Message);
		}
		return status;
	}

	private Status TryValidateOnlineLicenseForExecution(string licenseKey, CodeDescriptor inputCodeDescriptor, ExecutionMode requestedExecutionMode, IFingerprint fingerprint)
	{
		dependencies.ControllerLogger.LogInfo("Starting to try to validate online license for execution");
		if (dependencies.LicenseManager.TryValidateOnlineLicenseForExecution(licenseKey, inputCodeDescriptor, requestedExecutionMode, fingerprint, out IError error))
		{
			return Status.CreateSuccessfulValidationStatus();
		}
		return new Status(error);
	}
}
