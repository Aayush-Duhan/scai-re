using System;
using System.Diagnostics.CodeAnalysis;

namespace Snowflake.DataMigrator.Core.Infrastructure.IO;

[ExcludeFromCodeCoverage(Justification = "Simple class that doesn't need to be tested.")]
public class StandardInputOutputService : IStandardInputOutputService
{
	public void WriteLine(string value)
	{
		Console.WriteLine(value);
	}
}
