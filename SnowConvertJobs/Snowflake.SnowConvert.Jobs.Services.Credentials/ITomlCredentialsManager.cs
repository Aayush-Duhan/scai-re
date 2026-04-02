using System.Threading.Tasks;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials;

public interface ITomlCredentialsManager : ICredentialsManager
{
	Task<DbCredentials?> GetDefaultCredentials(DbType dbType);

	Task<Result> SetDefaultCredentials(DbType dbType, string connectionId);
}
