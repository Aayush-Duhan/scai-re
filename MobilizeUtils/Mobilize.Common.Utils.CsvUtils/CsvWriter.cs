using System;
using System.Collections.Generic;
using System.IO;

namespace Mobilize.Common.Utils.CsvUtils;

public sealed class CsvWriter : IDisposable
{
	private readonly object @lock;

	private readonly string outputFilePath;

	private List<string> additionalOutputPaths;

	private StreamWriter writer;

	public CsvWriter(string outputFilePath)
	{
		this.outputFilePath = outputFilePath;
		writer = null;
		@lock = new object();
	}

	public CsvWriter(Stream stream)
	{
		outputFilePath = string.Empty;
		writer = new StreamWriter(stream);
		@lock = new object();
	}

	public static void WriteAll(string filename, IEnumerable<string[]> rows)
	{
		using CsvWriter csvWriter = new CsvWriter(filename);
		csvWriter.WriteMany(rows);
	}

	public void Dispose()
	{
		writer?.Dispose();
	}

	public void WriteRow(string[] values, FileMode fileMode = FileMode.Create)
	{
		if (values == null)
		{
			throw new ArgumentNullException("values");
		}
		lock (@lock)
		{
			if (writer == null)
			{
				writer = new StreamWriter(new FileStream(outputFilePath, fileMode, FileAccess.Write, FileShare.ReadWrite));
			}
			CsvOperations.WriteRow(values, writer);
			writer.Flush();
			ReplicateToAdditionalPaths(values, fileMode);
		}
	}

	public void WriteMany(IEnumerable<string[]> rows)
	{
		foreach (string[] row in rows)
		{
			WriteRow(row);
		}
	}

	public void SetAdditionalOutPutPaths(List<string> paths)
	{
		additionalOutputPaths = paths;
	}

	private void ReplicateToAdditionalPaths(string[] values, FileMode fileMode)
	{
		if (additionalOutputPaths == null || additionalOutputPaths.Count <= 0)
		{
			return;
		}
		foreach (string additionalOutputPath in additionalOutputPaths)
		{
			if (additionalOutputPath == null || string.IsNullOrEmpty(additionalOutputPath.Replace(" ", string.Empty)))
			{
				continue;
			}
			using StreamWriter streamWriter = new StreamWriter(new FileStream(additionalOutputPath, fileMode, FileAccess.Write, FileShare.ReadWrite));
			try
			{
				CsvOperations.WriteRow(values, streamWriter);
				streamWriter.Flush();
			}
			finally
			{
				if (streamWriter != null)
				{
					streamWriter.Flush();
					streamWriter.Close();
				}
			}
		}
	}
}
