using System;

namespace Snowflake.DataMigrator.Core.DataWriters;

public class DataFileWriterException : Exception
{
	public DataFileWriterException(string message)
		: base(message)
	{
	}

	public DataFileWriterException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
