using System.Reflection;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Tomlyn.Model;

namespace Snowflake.SnowConvert.Cli.Commands.Connection;

public static class TomlSecretsMasker
{
	private const string MaskedValue = "***";

	public static TomlTable ToTomlWithMaskedSecrets(DbCredentials credentials)
	{
		return CloneWithMaskedSecrets(credentials).ToToml();
	}

	private static DbCredentials CloneWithMaskedSecrets(DbCredentials credentials)
	{
		DbCredentials dbCredentials = (DbCredentials)typeof(object).GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(credentials, null);
		PropertyInfo[] properties = credentials.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.GetCustomAttribute<SecretAttribute>() != null && propertyInfo.CanWrite && propertyInfo.GetValue(dbCredentials) is string value && !string.IsNullOrEmpty(value))
			{
				propertyInfo.SetValue(dbCredentials, "***");
			}
		}
		return dbCredentials;
	}
}
