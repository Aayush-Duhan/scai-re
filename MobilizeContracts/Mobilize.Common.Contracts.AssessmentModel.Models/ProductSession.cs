using System;
using Mobilize.Common.Contracts.Controller;

namespace Mobilize.Common.Contracts.AssessmentModel.Models;

public class ProductSession
{
	public Guid SessionId { get; private set; }

	public string AssesmentModelVersion { get; private set; }

	public string EntryAssemblyName { get; private set; }

	public string EntryAssemblyVersion { get; private set; }

	public string OS { get; private set; }

	public string OSVersion { get; private set; }

	public string ControllerVersion { get; private set; }

	public string LicenseId { get; set; }

	public ProductSession(ExecutionDataEnvironment environmentData, string assessmentModelVersion, string licenseId = "")
	{
		AssesmentModelVersion = assessmentModelVersion;
		SessionId = environmentData.SessionId;
		EntryAssemblyName = environmentData.EntryAssemblyName;
		EntryAssemblyVersion = environmentData.EntryAssemblyVersion;
		OS = environmentData.OS;
		OSVersion = environmentData.OSVersion;
		ControllerVersion = environmentData.ControllerVersion;
		LicenseId = licenseId;
	}
}
