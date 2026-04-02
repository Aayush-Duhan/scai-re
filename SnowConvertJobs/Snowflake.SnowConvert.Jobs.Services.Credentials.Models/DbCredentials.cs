using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Snowflake.SnowConvert.Databases.Abstractions;
using Tomlyn.Model;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

public abstract class DbCredentials
{
	public string? Id { get; set; }

	public abstract DbType DbType { get; }

	public required string Username { get; set; }

	public int? ConnectionTimeout { get; set; }

	[ExcludeFromCodeCoverage]
	public static DbCredentials DeserializeSubclass(JObject json)
	{
		DbType dbType = json["dbType"].ToObject<DbType>();
		return dbType switch
		{
			DbType.Snowflake => BaseSnowflakeCredentials.DeserializeSubclass(json), 
			DbType.SqlServer => BaseSqlServerCredentials.DeserializeSubclass(json), 
			DbType.Redshift => BaseRedshiftCredentials.DeserializeSubclass(json), 
			_ => throw new NotSupportedException($"Unsupported DbType: {dbType}"), 
		};
	}

	public abstract Task<string> ToConnectionString();

	public abstract TomlTable ToToml();
}
