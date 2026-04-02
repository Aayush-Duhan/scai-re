using System;

namespace Snowflake.DataMigrator.Core.DataTypeMappers;

public class SqlServerToParquetTypeMapper : IDataTypeMapper
{
	public Type MapType(string sourceType)
	{
		return MapSqlTypeToParquet(sourceType);
	}

	private static Type MapSqlTypeToParquet(string sqlType)
	{
		switch (sqlType.ToLower())
		{
		case "bit":
			return typeof(bool);
		case "tinyint":
			return typeof(byte);
		case "int":
			return typeof(int);
		case "bigint":
			return typeof(long);
		case "smallint":
			return typeof(short);
		case "float":
			return typeof(double);
		case "decimal":
		case "numeric":
		case "money":
		case "smallmoney":
			return typeof(decimal);
		case "real":
			return typeof(float);
		case "datetime":
		case "datetime2":
		case "smalldatetime":
		case "datetimeoffset":
			return typeof(DateTime);
		case "date":
			return typeof(DateOnly);
		case "time":
			return typeof(TimeSpan);
		case "xml":
		case "varchar":
		case "sysname":
		case "nvarchar":
		case "ntext":
		case "nchar":
		case "text":
		case "char":
			return typeof(string);
		case "binary":
		case "image":
		case "timestamp":
		case "varbinary":
			return typeof(byte[]);
		case "sql_variant":
			return typeof(string);
		case "geography":
			return typeof(byte[]);
		case "uniqueidentifier":
			return typeof(Guid);
		default:
			throw new NotSupportedException("The SQL data type '" + sqlType + "' is not supported.");
		}
	}
}
