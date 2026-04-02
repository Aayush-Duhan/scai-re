using System.Text.Json.Serialization;

namespace Snowflake.DataMigrator.Core.Infrastructure.Dtos;

public class DataMigratorJsonMessage<TMessageMetadata>
{
	public string ChannelName { get; } = "DataMigratorMessage";

	public string Code { get; }

	public TMessageMetadata Metadata { get; }

	[JsonConstructor]
	public DataMigratorJsonMessage(string code, TMessageMetadata metadata)
	{
		Code = code;
		Metadata = metadata;
	}
}
