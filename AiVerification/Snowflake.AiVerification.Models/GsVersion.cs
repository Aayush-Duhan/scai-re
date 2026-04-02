using System.CodeDom.Compiler;
using System.Text.RegularExpressions;
using System.Text.RegularExpressions.Generated;

namespace Snowflake.AiVerification.Models;

public readonly struct GsVersion
{
	public int Major { get; }

	public int Minor { get; }

	public int Patch { get; }

	public GsVersion(int major, int minor, int patch, string internalId = "")
	{
		_003CinternalId_003EP = internalId;
		Major = major;
		Minor = minor;
		Patch = patch;
	}

	public string ToVersionString()
	{
		return $"{Major}.{Minor}.{Patch} {_003CinternalId_003EP}";
	}

	public bool IsGreaterThan(GsVersion other)
	{
		if (Major > other.Major)
		{
			return true;
		}
		if (Major < other.Major)
		{
			return false;
		}
		if (Minor > other.Minor)
		{
			return true;
		}
		if (Minor < other.Minor)
		{
			return false;
		}
		return Patch > other.Patch;
	}

	public static GsVersion FromVersionString(string versionString)
	{
		Match match = GsVersionRegex().Match(versionString);
		int major = int.Parse(match.Groups[1].Value);
		int minor = int.Parse(match.Groups[2].Value);
		int patch = int.Parse(match.Groups[3].Value);
		return new GsVersion(major, minor, patch);
	}

	[GeneratedRegex("(\\d+)\\.(\\d+)\\.(\\d+)\\s*(.*)")]
	[GeneratedCode("System.Text.RegularExpressions.Generator", "9.0.13.10609")]
	private static Regex GsVersionRegex()
	{
		return _003CRegexGenerator_g_003EF99197FD6FAEC826A996EAB02AFCBD905F60F9D740041F01482DB164A167A975C__GsVersionRegex_0.Instance;
	}
}
