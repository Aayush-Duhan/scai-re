using System;
using System.Collections.Generic;
using System.Linq;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Snowflake.Chatbot.helpers;

public static class WordDocHelper
{
	public static string GetTextFromWordDocument(string docxFilePath)
	{
		string empty = string.Empty;
		using WordprocessingDocument wordprocessingDocument = WordprocessingDocument.Open(docxFilePath, isEditable: false);
		MainDocumentPart mainDocumentPart = wordprocessingDocument.MainDocumentPart;
		if (mainDocumentPart?.Document?.Body == null)
		{
			return empty;
		}
		IEnumerable<Paragraph> source = mainDocumentPart.Document.Body.Descendants<Paragraph>();
		return string.Join(Environment.NewLine, source.Select((Paragraph p) => p.InnerText));
	}
}
