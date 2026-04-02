using Newtonsoft.Json;

namespace Snowflake.SmaDataSource.interfaces;

public interface ICredentials
{
	[JsonProperty(PropertyName = "databaseType")]
	string? DatabaseType { get; set; }
}
