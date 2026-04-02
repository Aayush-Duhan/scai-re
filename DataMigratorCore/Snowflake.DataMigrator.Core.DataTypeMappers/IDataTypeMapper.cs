using System;

namespace Snowflake.DataMigrator.Core.DataTypeMappers;

public interface IDataTypeMapper
{
	Type MapType(string sourceType);
}
