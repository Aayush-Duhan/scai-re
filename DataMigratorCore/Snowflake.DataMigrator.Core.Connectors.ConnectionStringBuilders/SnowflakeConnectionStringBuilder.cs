using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;
using Snowflake.DataMigrator.Core.Infrastructure;

namespace Snowflake.DataMigrator.Core.Connectors.ConnectionStringBuilders;

public class SnowflakeConnectionStringBuilder : IConnectionStringBuilder
{
	private const string SSO_AUTHENTICATOR = "externalbrowser";

	private const string KEY_PAIR_AUTHENTICATOR = "snowflake_jwt";

	private const string MFA_AUTHENTICATOR = "username_password_mfa";

	private const string PAT_AUTHENTICATOR = "programmatic_access_token";

	private readonly HashSet<string> _validAuthenticators = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "username_password_mfa", "externalbrowser", "snowflake_jwt", "programmatic_access_token" };

	public string Account { get; }

	public string User { get; }

	public string? Warehouse { get; }

	public string? Database { get; }

	public string Authenticator { get; }

	public string? Schema { get; }

	public string? Password { get; }

	public string? Role { get; }

	public string? Host { get; }

	public string? Port { get; }

	public string? Scheme { get; }

	public string? PrivateKeyPath { get; }

	public string? PrivateKeyPassPhrase { get; }

	public string? InsecureMode { get; }

	public string? ProgrammaticAccessToken { get; }

	public SnowflakeConnectionStringBuilder(string connectionString)
	{
		if (string.IsNullOrWhiteSpace(connectionString))
		{
			throw new ArgumentException("Connection string cannot be null or empty.", "connectionString");
		}
		DbConnectionStringBuilder builder = new DbConnectionStringBuilder
		{
			ConnectionString = connectionString
		};
		Account = SnowflakeIdentifierHelper.NormalizeIdentifier(GetValue(builder, "account", required: true));
		User = SnowflakeIdentifierHelper.NormalizeIdentifier(GetValue(builder, "user", required: true));
		Warehouse = NormalizeIdentifierIfPresent(GetValue(builder, "warehouse", required: false));
		Database = NormalizeIdentifierIfPresent(GetValue(builder, "database", required: false));
		Port = GetValue(builder, "port", required: false);
		Scheme = GetValue(builder, "scheme", required: false);
		PrivateKeyPath = GetValue(builder, "private_key_file", required: false);
		PrivateKeyPassPhrase = GetValue(builder, "private_key_passphrase", required: false);
		Authenticator = GetValue(builder, "authenticator", required: true);
		InsecureMode = GetValue(builder, "insecuremode", required: false);
		Schema = NormalizeIdentifierIfPresent(GetValue(builder, "schema", required: false));
		Password = GetValue(builder, "password", required: false);
		Host = GetValue(builder, "host", required: false);
		Role = NormalizeIdentifierIfPresent(GetValue(builder, "role", required: false));
		ProgrammaticAccessToken = GetValue(builder, "token", required: false);
		if (!IsValidAuthenticator())
		{
			throw new ArgumentException("Invalid Authenticator. Must be 'username_password_mfa', 'externalbrowser', 'programmatic_access_token', or 'snowflake_jwt'.");
		}
	}

	private static string? NormalizeIdentifierIfPresent(string? identifier)
	{
		if (identifier == null)
		{
			return null;
		}
		return SnowflakeIdentifierHelper.NormalizeIdentifier(identifier);
	}

	private static string? GetValue(DbConnectionStringBuilder builder, string key, bool required)
	{
		if (builder.TryGetValue(key, out object value))
		{
			return value?.ToString();
		}
		if (required)
		{
			throw new ArgumentException("The connection string must contain a value for '" + key + "'.");
		}
		return null;
	}

	public string Build()
	{
		if (string.Equals(Authenticator, "snowflake_jwt", StringComparison.OrdinalIgnoreCase))
		{
			return BuildKeyPairAuthenticator();
		}
		if (string.Equals(Authenticator, "programmatic_access_token", StringComparison.OrdinalIgnoreCase))
		{
			return BuildProgrammaticAccessTokenAuthenticator();
		}
		StringBuilder stringBuilder = new StringBuilder($"account={Account};user={User};authenticator={Authenticator}");
		if (!string.IsNullOrWhiteSpace(Warehouse))
		{
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(11, 1, stringBuilder2);
			handler.AppendLiteral(";warehouse=");
			handler.AppendFormatted(Warehouse);
			stringBuilder2.Append(ref handler);
		}
		if (string.Equals(Authenticator, "externalbrowser", StringComparison.OrdinalIgnoreCase))
		{
			stringBuilder.Append(";CLIENT_STORE_TEMPORARY_CREDENTIAL=true");
		}
		AppendCommonParameters(stringBuilder);
		return stringBuilder.ToString();
	}

	private void AppendCommonParameters(StringBuilder sb)
	{
		if (!string.IsNullOrWhiteSpace(Database))
		{
			StringBuilder stringBuilder = sb;
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(4, 1, stringBuilder);
			handler.AppendLiteral(";db=");
			handler.AppendFormatted(Database);
			stringBuilder2.Append(ref handler);
		}
		if (!string.IsNullOrWhiteSpace(Schema))
		{
			StringBuilder stringBuilder = sb;
			StringBuilder stringBuilder3 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(8, 1, stringBuilder);
			handler.AppendLiteral(";schema=");
			handler.AppendFormatted(Schema);
			stringBuilder3.Append(ref handler);
		}
		if (!string.IsNullOrWhiteSpace(Password))
		{
			StringBuilder stringBuilder = sb;
			StringBuilder stringBuilder4 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(10, 1, stringBuilder);
			handler.AppendLiteral(";password=");
			handler.AppendFormatted(Password);
			stringBuilder4.Append(ref handler);
		}
		if (!string.IsNullOrWhiteSpace(Host))
		{
			StringBuilder stringBuilder = sb;
			StringBuilder stringBuilder5 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(8, 1, stringBuilder);
			handler.AppendLiteral(";host=\"");
			handler.AppendFormatted(Host);
			handler.AppendLiteral("\"");
			stringBuilder5.Append(ref handler);
		}
		if (!string.IsNullOrWhiteSpace(Port))
		{
			StringBuilder stringBuilder = sb;
			StringBuilder stringBuilder6 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(6, 1, stringBuilder);
			handler.AppendLiteral(";port=");
			handler.AppendFormatted(Port);
			stringBuilder6.Append(ref handler);
		}
		if (!string.IsNullOrWhiteSpace(Scheme))
		{
			StringBuilder stringBuilder = sb;
			StringBuilder stringBuilder7 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(8, 1, stringBuilder);
			handler.AppendLiteral(";scheme=");
			handler.AppendFormatted(Scheme);
			stringBuilder7.Append(ref handler);
		}
		if (!string.IsNullOrWhiteSpace(Role))
		{
			StringBuilder stringBuilder = sb;
			StringBuilder stringBuilder8 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(6, 1, stringBuilder);
			handler.AppendLiteral(";role=");
			handler.AppendFormatted(Role);
			stringBuilder8.Append(ref handler);
		}
		if (!string.IsNullOrWhiteSpace(InsecureMode) && InsecureMode.Equals("true", StringComparison.OrdinalIgnoreCase))
		{
			sb.Append(";insecuremode=true");
		}
	}

	private string BuildKeyPairAuthenticator()
	{
		if (string.IsNullOrWhiteSpace(PrivateKeyPath))
		{
			throw new ArgumentException("private_key_file is required for key pair authenticator.");
		}
		StringBuilder stringBuilder = new StringBuilder($"account={Account};user={User};authenticator={"snowflake_jwt"}");
		StringBuilder stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler;
		if (!string.IsNullOrWhiteSpace(Warehouse))
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(11, 1, stringBuilder2);
			handler.AppendLiteral(";warehouse=");
			handler.AppendFormatted(Warehouse);
			stringBuilder3.Append(ref handler);
		}
		AppendCommonParameters(stringBuilder);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(20, 1, stringBuilder2);
		handler.AppendLiteral(";private_key_file=\"");
		handler.AppendFormatted(PrivateKeyPath);
		handler.AppendLiteral("\"");
		stringBuilder4.Append(ref handler);
		if (!string.IsNullOrWhiteSpace(PrivateKeyPassPhrase))
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(19, 1, stringBuilder2);
			handler.AppendLiteral(";private_key_pwd=\"");
			handler.AppendFormatted(PrivateKeyPassPhrase);
			handler.AppendLiteral("\"");
			stringBuilder5.Append(ref handler);
		}
		return stringBuilder.ToString();
	}

	private string BuildProgrammaticAccessTokenAuthenticator()
	{
		if (string.IsNullOrWhiteSpace(ProgrammaticAccessToken))
		{
			throw new ArgumentException("token argument is required for programmatic access token authenticator.");
		}
		StringBuilder stringBuilder = new StringBuilder($"account={Account};user={User};authenticator={"programmatic_access_token"};token={ProgrammaticAccessToken}");
		if (!string.IsNullOrWhiteSpace(Warehouse))
		{
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(11, 1, stringBuilder2);
			handler.AppendLiteral(";warehouse=");
			handler.AppendFormatted(Warehouse);
			stringBuilder2.Append(ref handler);
		}
		AppendCommonParameters(stringBuilder);
		return stringBuilder.ToString();
	}

	private bool IsValidAuthenticator()
	{
		return _validAuthenticators.Contains(Authenticator);
	}
}
