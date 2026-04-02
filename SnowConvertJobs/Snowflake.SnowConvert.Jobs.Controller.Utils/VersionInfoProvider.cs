using System;
using System.Diagnostics;
using System.Reflection;
using Mobilize.Common.Controller.Interfaces;
using Mobilize.Common.Controller.Model;

namespace Snowflake.SnowConvert.Jobs.Controller.Utils;

public class VersionInfoProvider : IVersionInfoProvider
{
	private const string Channel = "";

	private const string UnknownVersion = "Unknown";

	private static readonly Lazy<string> AppVersion = new Lazy<string>(() => AppendChannelName((Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "Unknown").Split('+')[0]));

	private static readonly Lazy<string> SqlConversionCoreVersion = new Lazy<string>(() => GetVersionForCodeProcessor(IsolatedCodeProcessorType.Teradata, "Mobilize.Snow.CodeProcessor.dll"));

	private static readonly Lazy<string> PythonConversionCoreVersion = new Lazy<string>(() => GetVersionForCodeProcessor(IsolatedCodeProcessorType.Python, "Snowflake.SnowConvert.PythonSnow.CodeProcessor.dll"));

	private static readonly Lazy<string> GenericScannerVersion = new Lazy<string>(() => ReadDllVersion(DynamicPathCalculator.GetAbsolutePathForFile("Mobilize.GenericScanner.Assessment.dll")) ?? "Unknown");

	public AppVersionInfo GetVersionInfo()
	{
		AppVersionInfo appVersionInfo = new AppVersionInfo(AppVersion.Value, SqlConversionCoreVersion.Value, GenericScannerVersion.Value);
		SetOptionalProperty(appVersionInfo, "PythonConversionCoreVersion", PythonConversionCoreVersion.Value);
		return appVersionInfo;
	}

	private static string AppendChannelName(string versionString)
	{
		if (string.IsNullOrEmpty(""))
		{
			return versionString;
		}
		return versionString + "-";
	}

	private static string GetVersionForCodeProcessor(IsolatedCodeProcessorType isolatedCodeProcessorType, string dllFileName)
	{
		return ReadDllVersion(DynamicPathCalculator.GetAbsolutePathForFile(isolatedCodeProcessorType, dllFileName)) ?? "Unknown";
	}

	private static string? ReadDllVersion(string? dllPath)
	{
		if (dllPath == null)
		{
			return null;
		}
		return FileVersionInfo.GetVersionInfo(dllPath).FileVersion;
	}

	private static void SetOptionalProperty(object target, string propertyName, string value)
	{
		PropertyInfo property = target.GetType().GetProperty(propertyName);
		if ((object)property != null && property.CanWrite)
		{
			property.SetValue(target, value);
		}
	}
}
