using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Contracts.Controller;
using Mobilize.Common.Contracts.Fingerprint;
using Mobilize.Common.Contracts.Licensing;
using Mobilize.Common.Utils.LoggerUtils;
using Mobilize.Product.Licensing.LicenseModel.ErrorHandling;
using Mobilize.Product.Licensing.Manager.DTOs;
using Mobilize.Product.Licensing.Manager.Interfaces;
using Mobilize.Product.Licensing.Manager.Interfaces.Cryptography;
using Mobilize.Product.Licensing.Manager.Services;
using Mobilize.Product.Licensing.Manager.Utils;

namespace Mobilize.Common.Controller.Licensing;

[Obfuscation(Exclude = false, ApplyToMembers = true)]
public class NullLicenseManager : BaseLicenseManager
{
	private readonly ILicenseModel dummyLicenseModel = new NullLicenseModel();

	private readonly ILogger logger;

	private readonly IProfileManager profileManager;

	public override ILicenseModel ActiveLicenseModel => dummyLicenseModel;

	public NullLicenseManager(ILogger logger, IPublicCryptoService cryptoService, IProfileManager profileManager, LicenseSettings licenseSettings)
		: base(new LicenseFileManager(cryptoService), new LicenseApiManager(licenseSettings.APIUrl, cryptoService))
	{
		this.profileManager = profileManager;
		this.logger = logger;
	}

	public override bool TryApplyWorkloadToActiveLicense(long units, out IError error)
	{
		string message = "The product does not require a license, the workload will not be applied.";
		string errorMessage;
		bool flag = LogMessage(message, out errorMessage);
		error = HandleErrorWhileLoggingMessageIfNecessary(flag, message, errorMessage);
		return flag;
	}

	public override bool CreateConversionLicense(RequestConversionLicenseDto requestConversionLicenseDto, [MaybeNullWhen(true)] out IError error)
	{
		throw new NotImplementedException();
	}

	public override bool TryInstallAndActivateLicense(string licenseKey, out IError error, bool isUpdating)
	{
		string message = "The product does not require a license, there is no license to install or activate.";
		string errorMessage;
		bool flag = LogMessage(message, out errorMessage);
		error = HandleErrorWhileLoggingMessageIfNecessary(flag, message, errorMessage);
		return flag;
	}

	public override bool TryInstallAndActivateLicenseFromFile(string licenseFilePath, out IError error)
	{
		throw new NotSupportedException();
	}

	public override bool TryLoadActiveLicense(out ILicenseModel licenseModel, out IError error)
	{
		licenseModel = dummyLicenseModel;
		string message = "The product does not require a license, there is not an active license.";
		string errorMessage;
		bool flag = LogMessage(message, out errorMessage);
		error = HandleErrorWhileLoggingMessageIfNecessary(flag, message, errorMessage);
		return flag;
	}

	public override bool TryValidateActiveLicense(CodeDescriptor inputCodeDescriptor, ExecutionMode requestedExecutionMode, IFingerprint fingerprint, out IError error)
	{
		string message = "The product does not require a license, there is not a license to validate.";
		string errorMessage;
		bool flag = LogMessage(message, out errorMessage);
		error = HandleErrorWhileLoggingMessageIfNecessary(flag, message, errorMessage);
		return flag;
	}

	[ExcludeFromCodeCoverage]
	public override bool TryValidateOnlineLicenseForExecution(string licenseKey, CodeDescriptor inputCodeDescriptor, ExecutionMode requestedExecutionMode, IFingerprint fingerprint, out IError error)
	{
		string message = "The product does not require a license, there is not a license to validate.";
		string errorMessage;
		bool flag = LogMessage(message, out errorMessage);
		error = HandleErrorWhileLoggingMessageIfNecessary(flag, message, errorMessage);
		return flag;
	}

	private bool LogMessage(string message, out string errorMessage)
	{
		logger.LogInfo(message);
		errorMessage = string.Empty;
		return true;
	}

	private IError HandleErrorWhileLoggingMessageIfNecessary(bool loggingSucceeded, string message, string errorMessage)
	{
		if (loggingSucceeded)
		{
			return null;
		}
		return LicensingErrorFactory.CreateUnexpectedLicensingError(new ApplicationException($"There was an error while logging the following message: \"{message}\" because \"{errorMessage}\""));
	}

	[ExcludeFromCodeCoverage]
	public override bool TryInstallAndActivateFreeLicenseByProperty(string propertyName, string propertyValue, out IError error)
	{
		string message = "The product does not require a license, there is no license to install or activate by property.";
		string errorMessage;
		bool flag = LogMessage(message, out errorMessage);
		error = HandleErrorWhileLoggingMessageIfNecessary(flag, message, errorMessage);
		return flag;
	}

	[ExcludeFromCodeCoverage]
	public override bool TryCreateFreeProductLicense(string email, out IError error)
	{
		string message = "The product does not require a license, the workload will not be applied.";
		string errorMessage;
		bool flag = LogMessage(message, out errorMessage);
		error = HandleErrorWhileLoggingMessageIfNecessary(flag, message, errorMessage);
		return flag;
	}

	[ExcludeFromCodeCoverage]
	public override bool TryApplyWorkloadForOnlineLicense(long units, string licenseKey, bool discount, out IError error)
	{
		throw new NotSupportedException("NullLicenseManager cannot apply workload for online licenses.");
	}

	public override IEnumerable<ILicenseModel> GetInstalledLicenses()
	{
		return profileManager.GetInstalledLicenses();
	}
}
