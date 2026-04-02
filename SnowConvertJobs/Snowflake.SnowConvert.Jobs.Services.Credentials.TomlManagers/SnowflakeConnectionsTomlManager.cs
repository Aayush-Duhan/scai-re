using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Infrastructure;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.TomlManagers;

public class SnowflakeConnectionsTomlManager : SnowflakeTomlFileManagerBase<ConnectionsTomlModel>
{
	protected override string FileName => "connections.toml";

	public SnowflakeConnectionsTomlManager(IHomeDirectoryProvider homeDirectoryProvider, TomlReaderService reader, TomlWriterService writer, ILogger<SnowflakeConnectionsTomlManager> logger)
		: base(homeDirectoryProvider, reader, writer, (ILogger)logger)
	{
	}
}
