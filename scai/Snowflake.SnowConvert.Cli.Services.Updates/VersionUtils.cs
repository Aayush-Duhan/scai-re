using System;

namespace Snowflake.SnowConvert.Cli.Services.Updates;

public static class VersionUtils
{
	public static bool IsNewerVersion(string currentVersion, string remoteVersion)
	{
		SemanticVersion current = ParseSemanticVersion(currentVersion);
		SemanticVersion remote = ParseSemanticVersion(remoteVersion);
		return CompareSemanticVersions(current, remote) > 0;
	}

	public static SemanticVersion ParseSemanticVersion(string versionString)
	{
		versionString = versionString.TrimStart('v', 'V');
		string[] prereleaseIdentifiers = null;
		int num = versionString.IndexOf('-');
		string input;
		if (num > 0)
		{
			input = versionString.Substring(0, num);
			string text = versionString;
			int num2 = num + 1;
			string text2 = text.Substring(num2, text.Length - num2);
			int num3 = text2.IndexOf('+');
			if (num3 >= 0)
			{
				text2 = text2.Substring(0, num3);
			}
			prereleaseIdentifiers = text2.Split('.');
		}
		else
		{
			int num4 = versionString.IndexOf('+');
			input = ((num4 >= 0) ? versionString.Substring(0, num4) : versionString);
		}
		return new SemanticVersion(Version.Parse(input), prereleaseIdentifiers);
	}

	private static int CompareSemanticVersions(SemanticVersion current, SemanticVersion remote)
	{
		int num = remote.BaseVersion.CompareTo(current.BaseVersion);
		if (num != 0)
		{
			return num;
		}
		bool flag = current.PrereleaseIdentifiers != null && current.PrereleaseIdentifiers.Length != 0;
		bool flag2 = remote.PrereleaseIdentifiers != null && remote.PrereleaseIdentifiers.Length != 0;
		if (!flag && !flag2)
		{
			return 0;
		}
		if (!flag && flag2)
		{
			return -1;
		}
		if (flag && !flag2)
		{
			return 1;
		}
		return ComparePrereleaseIdentifiers(current.PrereleaseIdentifiers, remote.PrereleaseIdentifiers);
	}

	private static int ComparePrereleaseIdentifiers(string[] current, string[] remote)
	{
		int num = Math.Min(current.Length, remote.Length);
		for (int i = 0; i < num; i++)
		{
			int num2 = CompareSingleIdentifier(current[i], remote[i]);
			if (num2 != 0)
			{
				return num2;
			}
		}
		return remote.Length.CompareTo(current.Length);
	}

	private static int CompareSingleIdentifier(string current, string remote)
	{
		int result;
		bool flag = int.TryParse(current, out result);
		int result2;
		bool flag2 = int.TryParse(remote, out result2);
		if (flag && flag2)
		{
			return result2.CompareTo(result);
		}
		if (flag)
		{
			return 1;
		}
		if (flag2)
		{
			return -1;
		}
		return string.Compare(remote, current, StringComparison.Ordinal);
	}
}
