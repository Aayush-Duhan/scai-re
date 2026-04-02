using System.Collections.Generic;
using System.Threading.Tasks;
using Parquet.Schema;

namespace Snowflake.DataMigrator.Core.Infrastructure.FileSystem;

public interface IParquetFileSystemService : IFileSystemService
{
	Task WriteParquetFile(string path, ParquetSchema parquetSchema, List<Dictionary<string, object?>> tableRows);
}
