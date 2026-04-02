using System;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using Newtonsoft.Json.Linq;
using Snowflake.SnowConvert.Databases.Abstractions;
using Tomlyn.Model;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

public abstract class BaseSqlServerCredentials : DbCredentials
{
	public override DbType DbType => DbType.SqlServer;

	public required string Database { get; set; }

	public required string ServerUrl { get; set; }

	public string? Port { get; set; }

	public bool? TrustServerCertificate { get; set; }

	public bool? Encrypt { get; set; }

	public abstract SqlServerAuthMethod AuthMethod { get; }

	[ExcludeFromCodeCoverage]
	public new static BaseSqlServerCredentials DeserializeSubclass(JObject json)
	{
		SqlServerAuthMethod sqlServerAuthMethod = json["authMethod"].ToObject<SqlServerAuthMethod>();
		return sqlServerAuthMethod switch
		{
			SqlServerAuthMethod.Standard => json.ToObject<StandardSqlServerCredentials>(), 
			SqlServerAuthMethod.Windows => json.ToObject<WindowsSqlServerCredentials>(), 
			_ => throw new NotSupportedException($"Unsupported SQL Server auth method: {sqlServerAuthMethod}"), 
		};
	}

	protected StringBuilder BuildBaseConnectionString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler;
		if (!string.IsNullOrWhiteSpace(Port))
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 2, stringBuilder2);
			handler.AppendLiteral("Server=");
			handler.AppendFormatted(ServerUrl);
			handler.AppendLiteral(",");
			handler.AppendFormatted(Port);
			handler.AppendLiteral(";");
			stringBuilder3.Append(ref handler);
		}
		else
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(8, 1, stringBuilder2);
			handler.AppendLiteral("Server=");
			handler.AppendFormatted(ServerUrl);
			handler.AppendLiteral(";");
			stringBuilder4.Append(ref handler);
		}
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(10, 1, stringBuilder2);
		handler.AppendLiteral("Database=");
		handler.AppendFormatted(Database);
		handler.AppendLiteral(";");
		stringBuilder5.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
		handler.AppendLiteral("TrustServerCertificate=");
		handler.AppendFormatted(TrustServerCertificate?.ToString().ToLower() ?? "false");
		handler.AppendLiteral(";");
		stringBuilder6.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
		handler.AppendLiteral("Encrypt=");
		handler.AppendFormatted(Encrypt?.ToString().ToLower() ?? "false");
		handler.AppendLiteral(";");
		stringBuilder7.Append(ref handler);
		return stringBuilder;
	}

	protected TomlTable BuildBaseToml()
	{
		TomlTable tomlTable = new TomlTable
		{
			["user"] = base.Username,
			["server_url"] = ServerUrl,
			["database"] = Database
		};
		if (base.ConnectionTimeout.HasValue)
		{
			tomlTable["connection_timeout"] = base.ConnectionTimeout.Value;
		}
		if (!string.IsNullOrEmpty(Port))
		{
			tomlTable["port"] = Port;
		}
		if (TrustServerCertificate.HasValue)
		{
			tomlTable["trust_server_certificate"] = TrustServerCertificate.Value;
		}
		if (Encrypt.HasValue)
		{
			tomlTable["encrypt"] = Encrypt.Value;
		}
		return tomlTable;
	}

	public static BaseSqlServerCredentials? FromToml(TomlTable table)
	{
		try
		{
			string? value = table["auth_method"]?.ToString();
			string username = table["user"]?.ToString() ?? string.Empty;
			object value2;
			int? connectionTimeout = (table.TryGetValue("connection_timeout", out value2) ? new int?(Convert.ToInt32(value2)) : ((int?)null));
			if (!EnumMemberParser.TryParse<SqlServerAuthMethod>(value, ignoreCase: true, out var result))
			{
				return null;
			}
			return result switch
			{
				SqlServerAuthMethod.Standard => CreateStandardSqlServerCredentials(table, username, connectionTimeout), 
				SqlServerAuthMethod.Windows => CreateWindowsSqlServerCredentials(table, username, connectionTimeout), 
				_ => null, 
			};
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static StandardSqlServerCredentials CreateStandardSqlServerCredentials(TomlTable table, string username, int? connectionTimeout)
	{
		object value;
		object value2;
		object value3;
		object value4;
		object value5;
		object value6;
		return new StandardSqlServerCredentials
		{
			Username = username,
			ConnectionTimeout = connectionTimeout,
			ServerUrl = ((!table.TryGetValue("server_url", out value)) ? string.Empty : (value?.ToString() ?? string.Empty)),
			Database = ((!table.TryGetValue("database", out value2)) ? string.Empty : (value2?.ToString() ?? string.Empty)),
			Password = ((!table.TryGetValue("password", out value3)) ? string.Empty : (value3?.ToString() ?? string.Empty)),
			Port = ((!table.TryGetValue("port", out value4)) ? null : value4?.ToString()),
			TrustServerCertificate = (table.TryGetValue("trust_server_certificate", out value5) ? new bool?(Convert.ToBoolean(value5)) : ((bool?)null)),
			Encrypt = (table.TryGetValue("encrypt", out value6) ? new bool?(Convert.ToBoolean(value6)) : ((bool?)null))
		};
	}

	private static WindowsSqlServerCredentials CreateWindowsSqlServerCredentials(TomlTable table, string username, int? connectionTimeout)
	{
		object value;
		object value2;
		object value3;
		object value4;
		object value5;
		return new WindowsSqlServerCredentials
		{
			Username = username,
			ConnectionTimeout = connectionTimeout,
			ServerUrl = ((!table.TryGetValue("server_url", out value)) ? string.Empty : (value?.ToString() ?? string.Empty)),
			Database = ((!table.TryGetValue("database", out value2)) ? string.Empty : (value2?.ToString() ?? string.Empty)),
			Port = ((!table.TryGetValue("port", out value3)) ? null : value3?.ToString()),
			TrustServerCertificate = (table.TryGetValue("trust_server_certificate", out value4) ? new bool?(Convert.ToBoolean(value4)) : ((bool?)null)),
			Encrypt = (table.TryGetValue("encrypt", out value5) ? new bool?(Convert.ToBoolean(value5)) : ((bool?)null))
		};
	}
}
