using System;
using System.Text.Json;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

namespace Snowflake.SnowConvert.Cli.Commands.Connection;

public static class ConnectionCommandUtils
{
	public static readonly JsonSerializerOptions JsonSerializerOptions = new JsonSerializerOptions
	{
		WriteIndented = true,
		PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
	};

	public static bool TryParseAndValidateDbType(string value, out DbType dbType)
	{
		if (Enum.TryParse<DbType>(value, ignoreCase: true, out dbType))
		{
			return DatabaseCapabilities.IsSourceDatabase(dbType);
		}
		return false;
	}

	public static string SerializeCredentialsToJsonWithMaskedSecrets(DbCredentials credentials)
	{
		return JsonSerializer.Serialize(TomlSecretsMasker.ToTomlWithMaskedSecrets(credentials), JsonSerializerOptions);
	}
}
