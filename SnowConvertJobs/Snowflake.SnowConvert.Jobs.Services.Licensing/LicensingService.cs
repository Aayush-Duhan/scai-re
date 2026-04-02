using Mobilize.Common.Contracts.Controller;
using Mobilize.Common.Contracts.Licensing;
using Mobilize.Common.Controller.Interfaces;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Jobs.Services.Licensing;

public class LicensingService : ILicensingService
{
	private readonly IIsolationController controller;

	public LicensingService(IIsolationController controller)
	{
		this.controller = controller;
	}

	public Result<ILicenseModel> GetActiveLicense()
	{
		ILicenseModel activeLicense = controller.GetActiveLicense();
		if (activeLicense == null)
		{
			return Result<ILicenseModel>.Failure("LGN0001");
		}
		return Result<ILicenseModel>.Success(activeLicense);
	}

	public Result<ILicenseModel> ActivateOfflineLicense(string licensePath)
	{
		Status status = controller.ActivateOrInstallLicenseFromFile(licensePath);
		if (!status.Successful)
		{
			return Result<ILicenseModel>.Failure("LGN0002", ("ErrorKind", status.Error.Kind), ("ErrorSeverity", status.Error.Severity), ("ErrorMessage", status.Error.Message));
		}
		return Result<ILicenseModel>.Success(controller.GetLicenseModelByFilePath(licensePath));
	}
}
