using System;
using System.Collections.Generic;

namespace Snowflake.Chatbot.constants;

public class FileFormatStatements
{
	public static readonly string JsonFileFormat = "CREATE OR REPLACE FILE FORMAT json_format\nTYPE = JSON\nSTRIP_OUTER_ARRAY = TRUE;";

	private static readonly Lazy<IReadOnlyDictionary<string, string>> fileFormats = new Lazy<IReadOnlyDictionary<string, string>>(() => new Dictionary<string, string> { ["JsonFileFormat".ToUpper()] = JsonFileFormat });

	public static IReadOnlyDictionary<string, string> FileFormats => fileFormats.Value;
}
