using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Contracts.Controller;
using Mobilize.Common.Contracts.Fingerprint;
using Mobilize.Common.Utils.LoggerUtils;
using Mobilize.Product.Licensing.Manager;
using Mobilize.Product.Licensing.Manager.DTOs;
using Mobilize.Product.Licensing.Manager.Interfaces;
using Mobilize.Product.Licensing.Manager.Interfaces.Cryptography;

namespace Mobilize.Common.Controller.Licensing;

[Obfuscation(Exclude = false, ApplyToMembers = true)]
public class FreeLicenseManager : LicenseManager
{
	private readonly NullLicenseManager nullLicenseManager;

	public FreeLicenseManager(ILogger logger, IPublicCryptoService publicCryptoService, IProfileManager profileManager, LicenseSettings licenseSettings)
		: base(licenseSettings, publicCryptoService)
	{
		nullLicenseManager = new NullLicenseManager(logger, publicCryptoService, profileManager, licenseSettings);
	}

	public override bool TryApplyWorkloadToActiveLicense(long units, [MaybeNullWhen(true)] out IError error)
	{
		return nullLicenseManager.TryApplyWorkloadToActiveLicense(units, out error);
	}

	public override bool TryValidateActiveLicense(CodeDescriptor inputCodeDescriptor, ExecutionMode requestedExecutionMode, IFingerprint fingerprint, out IError error)
	{
		return nullLicenseManager.TryValidateActiveLicense(inputCodeDescriptor, requestedExecutionMode, fingerprint, out error);
	}
}
