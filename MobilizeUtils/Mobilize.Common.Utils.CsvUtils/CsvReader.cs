using System;
using System.Collections.Generic;
using System.IO;

namespace Mobilize.Common.Utils.CsvUtils;

public sealed class CsvReader : IDisposable
{
	private readonly object @lock;

	private readonly StreamReader reader;

	public bool EOF => reader.EndOfStream;

	public CsvReader(string filename)
		: this(new FileStream(filename, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
	{
	}

	public CsvReader(Stream stream)
	{
		reader = new StreamReader(stream);
		@lock = new object();
	}

	public static IEnumerable<string[]> ReadAll(string filename)
	{
		using CsvReader csvReader = new CsvReader(filename);
		foreach (string[] item in csvReader.ReadToEnd())
		{
			yield return item;
		}
	}

	public void Dispose()
	{
		if (reader != null)
		{
			reader.Dispose();
		}
	}

	public string[] ReadRow()
	{
		lock (@lock)
		{
			return CsvOperations.ReadRow(reader);
		}
	}

	public IEnumerable<string[]> ReadToEnd()
	{
		while (!reader.EndOfStream)
		{
			yield return CsvOperations.ReadRow(reader);
		}
	}
}
