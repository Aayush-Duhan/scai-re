using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace Mobilize.Common.Utils.CsvUtils;

public sealed class CsvObjectWriter<T> : IDisposable where T : class
{
	private readonly CsvWriter csvWriter;

	private readonly ITableRecordConverter<T> converter;

	private readonly object lockObject;

	private bool headerWritten;

	public CsvObjectWriter(CsvWriter csvWriter, ITableRecordConverter<T> converter)
	{
		this.csvWriter = csvWriter;
		this.converter = converter;
		lockObject = new object();
	}

	public CsvObjectWriter(string filename, ITableRecordConverter<T> converter)
		: this(new CsvWriter(filename), converter)
	{
	}

	public static void WriteAll(string filename, ITableRecordConverter<T> converter, IEnumerable<T> objects)
	{
		using CsvObjectWriter<T> csvObjectWriter = new CsvObjectWriter<T>(filename, converter);
		csvObjectWriter.WriteMany(objects);
	}

	public void Dispose()
	{
		if (csvWriter != null)
		{
			csvWriter.Dispose();
		}
	}

	public void WriteRow(T obj)
	{
		string[] array = converter.ObjectToStringArray(obj);
		if (array != null)
		{
			WriteHeaderIfRequired();
			csvWriter.WriteRow(array);
		}
	}

	public void AppendRow(T obj)
	{
		string[] array = converter.ObjectToStringArray(obj);
		if (array != null)
		{
			csvWriter.WriteRow(array, FileMode.Append);
		}
	}

	public void WriteMany(IEnumerable<T> objects)
	{
		foreach (T @object in objects)
		{
			WriteRow(@object);
		}
	}

	[ExcludeFromCodeCoverage]
	public void SetAdditionalOutputPaths(List<string> paths)
	{
		csvWriter?.SetAdditionalOutPutPaths(paths);
	}

	private void WriteHeaderIfRequired()
	{
		if (headerWritten || !converter.UseHeader)
		{
			return;
		}
		lock (lockObject)
		{
			if (!headerWritten && converter.UseHeader)
			{
				csvWriter.WriteRow(converter.ColumnNames);
				headerWritten = true;
			}
		}
	}
}
