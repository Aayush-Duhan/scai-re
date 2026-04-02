using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Controller.Configuration;
using Mobilize.Common.Controller.Utilities;
using Mobilize.Product.Licensing.Manager.DTOs;
using Mobilize.Product.Licensing.Manager.Interfaces.Cryptography;

namespace Mobilize.Common.Controller;

public class ControllerSettings
{
	private const string CompanyName = "Snowflake Inc";

	public Guid SessionId { get; }

	public bool UseSessionIdAsExecutionId { get; }

	public string InstrumentationKey { get; }

	public ICodeProcessorProduct CodeProcessorProduct { get; set; }

	public ICodeProcessorWorker[] CodeProcessorWorkers { get; set; }

	public LicenseSettings LicenseSettings { get; set; }

	public IPublicKeySuite KeySuite { get; }

	public string AssessmentApiUri { get; }

	public string TelemetryApiUri { get; }

	public string PipeName { get; }

	public LogConfiguration LogConfiguration { get; }

	public HashSet<string> NamesOfProcessorsThatWillUploadOutput { get; }

	public string PathForSessionData { get; }

	public bool IsPathForSessionDataAvailable { get; set; }

	public bool HasPermissionToUploadTelemetryData { get; set; }

	public bool HasPermissionToUploadAssessmentData { get; set; }

	public bool ShouldEncryptedFilesBeGeneratedInAssessmentMode { get; set; }

	public IEnumerable<byte[]> SerializedDemoFingerprints { get; }

	public ControllerSettings(Guid sessionId, string instrumentationKey, ICodeProcessor codeProcessor, LicenseSettings licenseSettings, string assessmentApiUri, string telemetryApiUri, string pipeName, IPublicKeySuite keySuite, LogConfiguration? logConfiguration = null, bool hasPermissionToUploadTelemetryData = true, bool hasPermissionToUploadAssessmentData = true, bool shouldEncryptedFilesBeGeneratedInAssessmentMode = false, IEnumerable<byte[]>? serializedDemoFingerprints = null, bool useSessionIdAsExecutionId = false)
	{
		SessionId = sessionId;
		InstrumentationKey = instrumentationKey;
		CodeProcessorProduct = codeProcessor;
		CodeProcessorWorkers = new ICodeProcessorWorker[1] { codeProcessor };
		LicenseSettings = licenseSettings;
		KeySuite = keySuite;
		PipeName = pipeName;
		AssessmentApiUri = assessmentApiUri;
		TelemetryApiUri = telemetryApiUri;
		LogConfiguration = logConfiguration ?? Mobilize.Common.Controller.Configuration.LogConfiguration.Default;
		NamesOfProcessorsThatWillUploadOutput = new HashSet<string>();
		PathForSessionData = GeneratePathForSessionData(sessionId, codeProcessor, out var isDirectoryAvailable);
		IsPathForSessionDataAvailable = isDirectoryAvailable;
		HasPermissionToUploadAssessmentData = hasPermissionToUploadAssessmentData;
		HasPermissionToUploadTelemetryData = hasPermissionToUploadTelemetryData;
		ShouldEncryptedFilesBeGeneratedInAssessmentMode = shouldEncryptedFilesBeGeneratedInAssessmentMode;
		SerializedDemoFingerprints = serializedDemoFingerprints ?? Array.Empty<byte[]>();
		UseSessionIdAsExecutionId = useSessionIdAsExecutionId;
	}

	public ControllerSettings(Guid sessionId, string instrumentationKey, ICodeProcessorProduct codeProcessorProduct, IEnumerable<ICodeProcessorWorker> codeProcessorWorkers, LicenseSettings licenseSettings, string assessmentApiUri, string telemetryApiUri, string pipeName, IPublicKeySuite keySuite, LogConfiguration? logConfiguration = null, bool hasPermissionToUploadTelemetryData = true, bool hasPermissionToUploadAssessmentData = true, bool shouldEncryptedFilesBeGeneratedInAssessmentMode = false, IEnumerable<byte[]>? serializedDemoFingerprints = null, bool useSessionIdAsExecutionId = false)
	{
		SessionId = sessionId;
		InstrumentationKey = instrumentationKey;
		CodeProcessorProduct = codeProcessorProduct;
		CodeProcessorWorkers = codeProcessorWorkers.ToArray();
		LicenseSettings = licenseSettings;
		LogConfiguration = logConfiguration ?? Mobilize.Common.Controller.Configuration.LogConfiguration.Default;
		AssessmentApiUri = assessmentApiUri;
		TelemetryApiUri = telemetryApiUri;
		KeySuite = keySuite;
		PipeName = pipeName;
		NamesOfProcessorsThatWillUploadOutput = new HashSet<string>();
		PathForSessionData = GeneratePathForSessionData(sessionId, codeProcessorProduct, out var isDirectoryAvailable);
		IsPathForSessionDataAvailable = isDirectoryAvailable;
		HasPermissionToUploadAssessmentData = hasPermissionToUploadAssessmentData;
		HasPermissionToUploadTelemetryData = hasPermissionToUploadTelemetryData;
		ShouldEncryptedFilesBeGeneratedInAssessmentMode = shouldEncryptedFilesBeGeneratedInAssessmentMode;
		SerializedDemoFingerprints = serializedDemoFingerprints ?? Array.Empty<byte[]>();
		UseSessionIdAsExecutionId = useSessionIdAsExecutionId;
	}

	public static string GenerateMainPathForAppTelemetry()
	{
		string supportFolderPath = GetSupportFolderPath();
		if (!Directory.Exists(supportFolderPath))
		{
			Directory.CreateDirectory(supportFolderPath);
		}
		return Path.Combine(supportFolderPath, "telemetry.sqlite");
	}

	public static string GetSupportFolderPath()
	{
		string applicationDataFolder = OperativeSystemPlatformUtil.GetApplicationDataFolder();
		SnowflakeAppDataCompatibility(applicationDataFolder);
		return Path.Combine(applicationDataFolder, "Snowflake Inc", "Support");
	}

	private static void SnowflakeAppDataCompatibility(string appDataPath)
	{
		try
		{
			string text = Path.Combine(appDataPath, "Mobilize.Net");
			if (!Directory.Exists(text))
			{
				return;
			}
			string[] array = new string[3] { "Licenses", "ActiveLicense", "Support" };
			foreach (string text2 in array)
			{
				if (Directory.Exists(Path.Combine(text, text2)))
				{
					FileSystemManager.CopyFilesRecursively(new DirectoryInfo(Path.Combine(text, text2)), new DirectoryInfo(Path.Combine(appDataPath, "Snowflake Inc", text2)), overwrite: true);
				}
			}
			Directory.Delete(text, recursive: true);
		}
		catch
		{
		}
	}

	public void AddNameOfProcessorThatWillUploadOutput(string name)
	{
		NamesOfProcessorsThatWillUploadOutput.Add(name);
	}

	private static string GeneratePathForSessionData(Guid sessionId, ICodeProcessorProduct codeProcessorProduct, out bool isDirectoryAvailable)
	{
		isDirectoryAvailable = true;
		string applicationDataFolder = OperativeSystemPlatformUtil.GetApplicationDataFolder();
		string name = codeProcessorProduct.Name;
		string text = Path.Combine(applicationDataFolder, "Snowflake Inc", name, sessionId.ToString());
		try
		{
			Directory.CreateDirectory(text);
		}
		catch (UnauthorizedAccessException)
		{
			isDirectoryAvailable = false;
		}
		return text;
	}
}
