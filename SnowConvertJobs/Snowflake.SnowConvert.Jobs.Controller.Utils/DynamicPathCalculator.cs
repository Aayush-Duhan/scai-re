using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Snowflake.SnowConvert.Jobs.Controller.Utils;

public static class DynamicPathCalculator
{
	private const string SolutionFolderName = "Snowflake.SnowConvertDesktop";

	private static bool IsRunningOnWindows => RuntimeInformation.IsOSPlatform(OSPlatform.Windows);

	public static string? GetAbsolutePathForFile(IsolatedCodeProcessorType isolatedCodeProcessorType, string fileName, bool isExecutable = false)
	{
		string text = isolatedCodeProcessorType switch
		{
			IsolatedCodeProcessorType.Dummy => "Snowflake.SnowConvertDesktop.Dummy", 
			IsolatedCodeProcessorType.Python => "Snowflake.SnowConvertDesktop.Python", 
			_ => "Snowflake.SnowConvertDesktop.Sql", 
		};
		string text2 = isolatedCodeProcessorType switch
		{
			IsolatedCodeProcessorType.Dummy => "dummy", 
			IsolatedCodeProcessorType.Python => "python", 
			_ => "sql", 
		};
		global::_003C_003Ey__InlineArray7<string> buffer = default(global::_003C_003Ey__InlineArray7<string>);
		global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray7<string>, string>(ref buffer, 0) = "..";
		global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray7<string>, string>(ref buffer, 1) = "..";
		global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray7<string>, string>(ref buffer, 2) = "..";
		global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray7<string>, string>(ref buffer, 3) = "Snowflake.SnowConvertDesktop";
		global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray7<string>, string>(ref buffer, 4) = text;
		global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray7<string>, string>(ref buffer, 5) = "artifacts";
		global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray7<string>, string>(ref buffer, 6) = fileName;
		string text3 = Path.Combine(global::_003CPrivateImplementationDetails_003E.InlineArrayAsReadOnlySpan<global::_003C_003Ey__InlineArray7<string>, string>(in buffer, 7));
		global::_003C_003Ey__InlineArray7<string> buffer2 = default(global::_003C_003Ey__InlineArray7<string>);
		global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray7<string>, string>(ref buffer2, 0) = "..";
		global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray7<string>, string>(ref buffer2, 1) = "..";
		global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray7<string>, string>(ref buffer2, 2) = "..";
		global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray7<string>, string>(ref buffer2, 3) = "..";
		global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray7<string>, string>(ref buffer2, 4) = text;
		global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray7<string>, string>(ref buffer2, 5) = "artifacts";
		global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray7<string>, string>(ref buffer2, 6) = fileName;
		string text4 = Path.Combine(global::_003CPrivateImplementationDetails_003E.InlineArrayAsReadOnlySpan<global::_003C_003Ey__InlineArray7<string>, string>(in buffer2, 7));
		string text5 = Path.Combine("..", text2, fileName);
		string text6 = Path.Combine(text2, fileName);
		string[] array = new string[4] { text5, text6, text3, text4 };
		foreach (string path in array)
		{
			string text7 = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path));
			if (isExecutable && IsRunningOnWindows)
			{
				text7 += ".exe";
			}
			if (File.Exists(text7))
			{
				return text7;
			}
		}
		return null;
	}

	public static string? GetAbsolutePathForFile(string fileName)
	{
		string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
		if (!File.Exists(text))
		{
			return null;
		}
		return text;
	}
}
