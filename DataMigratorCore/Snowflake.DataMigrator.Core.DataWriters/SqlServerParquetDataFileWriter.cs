using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Parquet.Schema;
using Snowflake.DataMigrator.Core.Infrastructure;
using Snowflake.DataMigrator.Core.Infrastructure.Configuration;
using Snowflake.DataMigrator.Core.Infrastructure.FileSystem;

namespace Snowflake.DataMigrator.Core.DataWriters;

public sealed class SqlServerParquetDataFileWriter : DataFileWriter<IParquetFileSystemService>
{
	private readonly Dictionary<string, Func<ColumnMetadataSqlServer, Field>> fieldFactories = new Dictionary<string, Func<ColumnMetadataSqlServer, Field>> { 
	{
		"date",
		delegate(ColumnMetadataSqlServer columnMetadata)
		{
			string name = columnMetadata.Name;
			bool? isNullable = columnMetadata.IsNullable;
			return new DateTimeDataField(name, DateTimeFormat.Date, isAdjustedToUTC: true, null, isNullable);
		}
	} };

	protected override string FileExtension => "parquet";

	public SqlServerParquetDataFileWriter(IParquetFileSystemService fileSystemService, IMigrationConfigurationProvider migrationConfigurationProvider, ILogger<SqlServerParquetDataFileWriter> logger)
		: base(fileSystemService, migrationConfigurationProvider, (ILogger)logger)
	{
	}

	protected override async Task WriteDataAsync(string filePath, List<Dictionary<string, object?>> tableRows, TableMetadata tableMetadata)
	{
		ParquetSchema parquetSchema = CreateParquetSchema(tableMetadata);
		await base.FileSystemService.WriteParquetFile(filePath, parquetSchema, tableRows);
	}

	private ParquetSchema CreateParquetSchema(TableMetadata tableMetadata)
	{
		List<Field> list = new List<Field>();
		foreach (ColumnMetadataSqlServer item in tableMetadata.Columns.Cast<ColumnMetadataSqlServer>())
		{
			list.Add(CreateField(item));
		}
		return new ParquetSchema(list);
	}

	private Field CreateField(ColumnMetadataSqlServer columnMetadata)
	{
		if (!fieldFactories.TryGetValue(columnMetadata.SourceType, out Func<ColumnMetadataSqlServer, Field> value))
		{
			return new DataField(columnMetadata.Name, columnMetadata.ClrType, columnMetadata.IsNullable);
		}
		return value(columnMetadata);
	}
}
