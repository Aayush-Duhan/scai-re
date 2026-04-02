using System.Collections.Generic;
using System.Threading.Tasks;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Snowflake.SnowConvertDesktop.Common.Utils;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials;

public interface ICredentialsManager
{
	string? GetConfigPathForDbType(DbType dbType);

	Task<MaybeError<string>> CreateOrEditCredentials(DbCredentialsToSave credentials, string? existingId = null);

	Task<DbCredentials?> LoadCredentialsAsync(QualifiedCredentialsId qualifiedId);

	Task<string?> LoadConnectionStringAsync(QualifiedCredentialsId qualifiedId);

	Task<Dictionary<string, DbCredentials>> ListCredentialsAsync(DbType dbType);

	Task<MaybeError<string>> TestCredentialsByIdAsync(QualifiedCredentialsId qualifiedId);

	Task<MaybeError<string>> TestCredentialsAsync(DbCredentials credentials);

	Task<MaybeError<string>> CheckAIVerificationAvailabilityAsync(DbCredentials credentials);
}
