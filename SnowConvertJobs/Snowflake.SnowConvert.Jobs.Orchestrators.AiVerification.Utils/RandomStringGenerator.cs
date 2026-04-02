using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Utils;

[ExcludeFromCodeCoverage]
public static class RandomStringGenerator
{
	public const string SymbolsUsedDuringGeneration = "?!$#@~%^&*()";

	private const string AllUppercaseLetters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

	private const string AllLowercaseLetters = "abcdefghijklmnopqrstuvwxyz";

	private const string AllDigits = "0123456789";

	private static readonly Random Rng = Random.Shared;

	public static string GenerateRandomPassword(int upperCaseLetters = 4, int lowercaseLetters = 4, int digits = 4, int symbols = 4)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(SampleCharacters("ABCDEFGHIJKLMNOPQRSTUVWXYZ", upperCaseLetters));
		stringBuilder.Append(SampleCharacters("abcdefghijklmnopqrstuvwxyz", lowercaseLetters));
		stringBuilder.Append(SampleCharacters("0123456789", digits));
		stringBuilder.Append(SampleCharacters("?!$#@~%^&*()", symbols));
		return ShuffleString(stringBuilder.ToString());
	}

	public static string GenerateRandomString(int length, bool allowUpperCaseLetters = true, bool allowLowerCaseLetters = true, bool allowDigits = true, bool allowSymbols = true)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (allowUpperCaseLetters)
		{
			stringBuilder.Append("ABCDEFGHIJKLMNOPQRSTUVWXYZ");
		}
		if (allowLowerCaseLetters)
		{
			stringBuilder.Append("abcdefghijklmnopqrstuvwxyz");
		}
		if (allowDigits)
		{
			stringBuilder.Append("0123456789");
		}
		if (allowSymbols)
		{
			stringBuilder.Append("?!$#@~%^&*()");
		}
		return SampleCharacters(stringBuilder.ToString(), length);
	}

	private static string SampleCharacters(string characters, int n)
	{
		return new string((from s in Enumerable.Repeat(characters, n)
			select s[Rng.Next(s.Length)]).ToArray());
	}

	private static string ShuffleString(string str)
	{
		char[] array = str.ToCharArray();
		int num = array.Length;
		while (num > 1)
		{
			num--;
			int num2 = Rng.Next(num + 1);
			ref char reference = ref array[num2];
			ref char reference2 = ref array[num];
			char c = array[num];
			char c2 = array[num2];
			reference = c;
			reference2 = c2;
		}
		return new string(array);
	}
}
