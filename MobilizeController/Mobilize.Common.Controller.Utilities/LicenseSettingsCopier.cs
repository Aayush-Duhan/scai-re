using Mobilize.Product.Licensing.Manager.DTOs;

namespace Mobilize.Common.Controller.Utilities;

public static class LicenseSettingsCopier
{
	public static LicenseSettings CopyLicenseSettings(LicenseSettings original)
	{
		return new LicenseSettings
		{
			Product = original.Product,
			APIUrl = original.APIUrl
		};
	}
}
