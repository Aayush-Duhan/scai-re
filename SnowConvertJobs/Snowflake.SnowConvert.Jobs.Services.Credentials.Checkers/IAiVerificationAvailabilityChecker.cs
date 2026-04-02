using System.Threading.Tasks;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Snowflake.SnowConvertDesktop.Common.Utils;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.Checkers;

public interface IAiVerificationAvailabilityChecker
{
	Task<MaybeError<string>> CheckAiVerificationAvailabilityAsync(DbCredentials credentials);
}
