using System.Text.Json;
using Snowflake.DataMigrator.Core.Infrastructure.Dtos;
using Snowflake.DataMigrator.Core.Infrastructure.IO;

namespace Snowflake.DataMigrator.Core.Infrastructure.Progress;

public abstract class JsonStandardOutputProgressReporter<TProgressMetadata> : StandardOutputProgressReporter<TProgressMetadata>
{
	protected JsonStandardOutputProgressReporter(IStandardInputOutputService standardInputOutputService)
		: base(standardInputOutputService)
	{
	}

	protected override string SerializeProgressMetadata(TProgressMetadata progressMetadata)
	{
		return JsonSerializer.Serialize(new DataMigratorJsonMessage<TProgressMetadata>(MessageCode, progressMetadata), new JsonSerializerOptions
		{
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase
		});
	}
}
