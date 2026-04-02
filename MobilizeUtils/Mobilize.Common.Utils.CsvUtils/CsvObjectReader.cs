using System;
using System.Collections.Generic;

namespace Mobilize.Common.Utils.CsvUtils;

public sealed class CsvObjectReader<T> : IDisposable where T : class
{
	private readonly CsvReader csvReader;

	private readonly ITableRecordConverter<T> converter;

	private bool headerSkipped;

	public bool EOF => csvReader.EOF;

	public CsvObjectReader(CsvReader csvReader, ITableRecordConverter<T> converter)
	{
		this.csvReader = csvReader;
		this.converter = converter;
	}

	public CsvObjectReader(string filename, ITableRecordConverter<T> converter)
		: this(new CsvReader(filename), converter)
	{
	}

	public static IEnumerable<T> ReadAll(string filename, ITableRecordConverter<T> converter)
	{
		using CsvObjectReader<T> csvObjectReader = new CsvObjectReader<T>(filename, converter);
		foreach (T item in csvObjectReader.ReadToEnd())
		{
			yield return item;
		}
	}

	public void Dispose()
	{
		if (csvReader != null)
		{
			csvReader.Dispose();
		}
	}

	public string[] GetColumnNames()
	{
		return converter.ColumnNames;
	}

	public T ReadRow()
	{
		if (!headerSkipped && converter.UseHeader)
		{
			csvReader.ReadRow();
			headerSkipped = true;
		}
		return converter.StringArrayToObject(csvReader.ReadRow());
	}

	public IEnumerable<T> ReadToEnd()
	{
		while (!csvReader.EOF)
		{
			yield return ReadRow();
		}
	}
}
