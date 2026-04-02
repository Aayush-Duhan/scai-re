using Mobilize.Common.Contracts.Licensing;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Jobs.Services.Licensing;

public interface ILicensingService
{
	Result<ILicenseModel> GetActiveLicense();

	Result<ILicenseModel> ActivateOfflineLicense(string licensePath);
}
