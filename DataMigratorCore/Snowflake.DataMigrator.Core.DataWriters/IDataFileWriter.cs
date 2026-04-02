using System.Collections.Generic;
using System.Threading.Tasks;
using Snowflake.DataMigrator.Core.Infrastructure;

namespace Snowflake.DataMigrator.Core.DataWriters;

public interface IDataFileWriter
{
	Task<string> CreateDataFileAsync(List<Dictionary<string, object?>> tableRows, TableMetadata tableMetadata, long? batchId);
}
