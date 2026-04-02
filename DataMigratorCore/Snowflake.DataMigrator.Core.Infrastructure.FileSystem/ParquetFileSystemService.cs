using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Threading.Tasks;
using Parquet.Schema;
using Parquet.Serialization;

namespace Snowflake.DataMigrator.Core.Infrastructure.FileSystem;

[ExcludeFromCodeCoverage]
public class ParquetFileSystemService : FileSystemService, IParquetFileSystemService, IFileSystemService
{
	public async Task WriteParquetFile(string path, ParquetSchema parquetSchema, List<Dictionary<string, object?>> tableRows)
	{
		await using FileStream outputFileStream = File.OpenWrite(path);
		await ParquetSerializer.SerializeAsync(parquetSchema, tableRows, outputFileStream);
		outputFileStream.Close();
	}
}
