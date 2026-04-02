using System;
using System.Reflection;

namespace Mobilize.Common.Controller.Model;

[Serializable]
[Obfuscation(Exclude = true, ApplyToMembers = true)]
public class AppVersionInfo
{
	public string AppVersion { get; set; }

	public string SqlConversionCoreVersion { get; set; }

	public string GenericScannerVersion { get; set; }

	public string PythonConversionCoreVersion { get; set; }

	public string ScalaConversionCoreVersion { get; set; }

	public AppVersionInfo(string appVersion, string sqlConversionCoreVersion, string genericScannerVersion, string pythonConversionCoreVersion = null, string scalaConversionCoreVersion = null)
	{
		AppVersion = appVersion;
		SqlConversionCoreVersion = sqlConversionCoreVersion;
		GenericScannerVersion = genericScannerVersion;
		PythonConversionCoreVersion = pythonConversionCoreVersion;
		ScalaConversionCoreVersion = scalaConversionCoreVersion;
	}
}
