using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mobilize.Common.Utils.CsvUtils;

public static class CsvOperations
{
	private static readonly char[] SpecialCsvChars = new char[4] { ',', '\r', '\n', '"' };

	public static void WriteRow(string[] row, StreamWriter writer)
	{
		writer.WriteLine(GenerateWritableRecord(row));
	}

	public static string[] ReadRow(StreamReader reader)
	{
		if (reader.EndOfStream)
		{
			throw new EndOfStreamException("Cannot read row because the stream is finished");
		}
		return GetRowFromStream(reader);
	}

	private static string GenerateWritableRecord(string[] fields)
	{
		return string.Join(",", fields.Select((string x) => NormalizeCsvField(x)));
	}

	private static string NormalizeCsvField(string field)
	{
		if (field == null)
		{
			return string.Empty;
		}
		if (field.Any((char c) => SpecialCsvChars.Contains(c)))
		{
			field = field.Replace("\"", "\"\"");
			field = $"\"{field}\"";
		}
		return field;
	}

	private static string[] GetRowFromStream(StreamReader reader)
	{
		List<string> list = new List<string>();
		while (true)
		{
			list.Add(ReadColumnData(reader));
			if (reader.Peek() != 44)
			{
				break;
			}
			reader.Read();
		}
		ConsumeLineFeed(reader);
		return list.ToArray();
	}

	private static void ConsumeLineFeed(StreamReader reader)
	{
		if (reader.Peek() == 13)
		{
			reader.Read();
			if (reader.Peek() == 10)
			{
				reader.Read();
			}
		}
		else if (reader.Peek() == 10)
		{
			reader.Read();
			if (reader.Peek() == 13)
			{
				reader.Read();
			}
		}
	}

	private static string ReadColumnData(StreamReader reader)
	{
		if (reader.Peek() == 34)
		{
			reader.Read();
			return ReadValueUntilQuote(reader);
		}
		return ReadValueUntilCommaOrLineFeed(reader);
	}

	private static string ReadValueUntilCommaOrLineFeed(StreamReader reader)
	{
		StringBuilder stringBuilder = new StringBuilder();
		while (!reader.EndOfStream && IsValid((char)reader.Peek()))
		{
			stringBuilder.Append((char)reader.Read());
		}
		return stringBuilder.ToString();
		static bool IsValid(char nextChar)
		{
			if (nextChar != ',' && nextChar != '\r')
			{
				return nextChar != '\n';
			}
			return false;
		}
	}

	private static string ReadValueUntilQuote(StreamReader reader)
	{
		StringBuilder stringBuilder = new StringBuilder();
		while (!reader.EndOfStream)
		{
			char c = (char)reader.Read();
			if (c == '"')
			{
				if (reader.Peek() != 34)
				{
					break;
				}
				reader.Read();
			}
			stringBuilder.Append(c);
		}
		return stringBuilder.ToString();
	}
}
