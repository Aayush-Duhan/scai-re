using System.Collections.Generic;
using System.IO;
using System.Linq;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Contracts.Controller;
using Mobilize.Common.Contracts.Fingerprint;
using Mobilize.Common.Utils.LoggerUtils;
using Mobilize.Fingerprint;
using Mobilize.Product.Licensing.LicenseModel;
using Mobilize.Product.Licensing.Manager.DTOs;
using Mobilize.Product.Licensing.Manager.Interfaces;
using Mobilize.Product.Licensing.Manager.Interfaces.Cryptography;
using Mobilize.Product.Licensing.Manager.Services;

namespace Mobilize.Common.Controller.Licensing;

public class DemoLicenseManager : NullLicenseManager
{
	private readonly IReadOnlyList<Mobilize.Fingerprint.Fingerprint> validFingerprints;

	private readonly LicenseManagerBasicDataValidator basicDataValidator;

	public DemoLicenseManager(ILogger logger, IPublicCryptoService cryptoService, IProfileManager profileManager, LicenseSettings licenseSettings, IEnumerable<byte[]> validFingerprintsBytes)
		: base(logger, cryptoService, profileManager, licenseSettings)
	{
		validFingerprints = LoadValidFingerprints(validFingerprintsBytes);
		basicDataValidator = new LicenseManagerBasicDataValidator();
	}

	private static IReadOnlyList<Mobilize.Fingerprint.Fingerprint> LoadValidFingerprints(IEnumerable<byte[]> byteArrays)
	{
		return byteArrays.Select(LoadFingerprintFromBytes).ToList();
	}

	private static Mobilize.Fingerprint.Fingerprint LoadFingerprintFromBytes(byte[] bytes)
	{
		using MemoryStream stream = new MemoryStream(bytes);
		return Mobilize.Fingerprint.Fingerprint.DeserializeFromStream(stream);
	}

	public override bool TryValidateActiveLicense(CodeDescriptor inputCodeDescriptor, ExecutionMode requestedExecutionMode, IFingerprint fingerprint, out IError error)
	{
		error = null;
		return true;
	}

	private bool DoFingerprintsMatch(Mobilize.Fingerprint.Fingerprint expectedFingerprint, Mobilize.Fingerprint.Fingerprint actualFingerprint)
	{
		try
		{
			basicDataValidator.ValidateFingerprint(actualFingerprint, expectedFingerprint);
			return true;
		}
		catch (LicensingException ex)
		{
			if (ex.Error.Kind == ErrorKind.InvalidFingerprint)
			{
				return false;
			}
			throw;
		}
	}
}
