namespace Mobilize.Common.Contracts.AssessmentModel.Models;

public class ParseErrorEntry
{
	public string ErrorMessage { get; }

	public string File { get; }

	public int Line { get; }

	public int Column { get; }

	public int CharCount { get; }

	public string NodeType { get; }

	public string[] ColumnNames => new string[6] { "ErrorMessage", "File", "Line", "Column", "CharCount", "NodeType" };

	public string[] CsvFields => new string[6]
	{
		ErrorMessage,
		File,
		Line.ToString(),
		Column.ToString(),
		CharCount.ToString(),
		NodeType
	};

	public ParseErrorEntry(string errorMessage, string file, int line, int column, int charCount, string nodeType = null)
	{
		ErrorMessage = errorMessage;
		File = file;
		Line = line;
		Column = column;
		CharCount = charCount;
		NodeType = nodeType;
	}

	public override string ToString()
	{
		return $"ParseErrorEntry=(ErrorMessage={ErrorMessage}, File={File}, Line={Line}, Column={Column}, CharCount={CharCount}, NodeType={NodeType})";
	}
}
