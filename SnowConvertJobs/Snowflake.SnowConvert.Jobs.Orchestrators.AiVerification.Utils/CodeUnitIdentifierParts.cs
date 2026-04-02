using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Utils;

[ExcludeFromCodeCoverage]
public class CodeUnitIdentifierParts
{
	public string? Database { get; set; }

	public string? Schema { get; set; }

	public string Name { get; set; } = string.Empty;

	public string? Parameters { get; set; }

	public string GetNameVariation(bool includeDatabase = true, bool includeSchema = true, bool includeQuotes = true, bool includeParameters = true)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (includeDatabase && Database != null)
		{
			stringBuilder.Append(includeQuotes ? Database : RemoveQuotes(Database));
			stringBuilder.Append('.');
		}
		if (includeSchema && Schema != null)
		{
			stringBuilder.Append(includeQuotes ? Schema : RemoveQuotes(Schema));
			stringBuilder.Append('.');
		}
		stringBuilder.Append(includeQuotes ? Name : RemoveQuotes(Name));
		if (includeParameters && Parameters != null)
		{
			stringBuilder.Append(Parameters);
		}
		return stringBuilder.ToString();
	}

	public IEnumerable<string> GetAllNameVariations()
	{
		bool[] booleanValues = new bool[2] { true, false };
		bool[] array = booleanValues;
		foreach (bool includeDatabase in array)
		{
			bool[] array2 = booleanValues;
			foreach (bool includeSchema in array2)
			{
				bool[] array3 = booleanValues;
				foreach (bool includeQuotes in array3)
				{
					bool[] array4 = booleanValues;
					foreach (bool includeParameters in array4)
					{
						yield return GetNameVariation(includeDatabase, includeSchema, includeQuotes, includeParameters);
					}
				}
			}
		}
	}

	public string GetFullName()
	{
		return GetNameVariation();
	}

	private static string RemoveQuotes(string text)
	{
		if (text.StartsWith('"'))
		{
			string text2 = text;
			text = text2.Substring(1, text2.Length - 1);
		}
		if (text.EndsWith('"'))
		{
			string text2 = text;
			text = text2.Substring(0, text2.Length - 1);
		}
		return text;
	}

	public static CodeUnitIdentifierParts FromIdentifier(string codeUnitIdentifier)
	{
		CodeUnitIdentifierParts codeUnitIdentifierParts = new CodeUnitIdentifierParts();
		int num = codeUnitIdentifier.IndexOf('(');
		if (num > -1)
		{
			string text = codeUnitIdentifier;
			int num2 = num;
			codeUnitIdentifierParts.Parameters = text.Substring(num2, text.Length - num2);
			codeUnitIdentifier = codeUnitIdentifier.Substring(0, num);
		}
		string[] array = codeUnitIdentifier.Split('.');
		switch (array.Length)
		{
		case 3:
			codeUnitIdentifierParts.Database = array[0];
			codeUnitIdentifierParts.Schema = array[1];
			codeUnitIdentifierParts.Name = array[2];
			break;
		case 2:
			codeUnitIdentifierParts.Schema = array[0];
			codeUnitIdentifierParts.Name = array[1];
			break;
		default:
			codeUnitIdentifierParts.Name = codeUnitIdentifier;
			break;
		}
		return codeUnitIdentifierParts;
	}

	public static CodeUnitIdentifierParts FromCodeUnit(AiVerificationCodeUnit codeUnit)
	{
		return FromIdentifier(codeUnit.Id);
	}
}
