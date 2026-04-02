using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Threading.Tasks;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Contracts.Controller;
using Mobilize.Common.Contracts.Licensing;
using Mobilize.Common.Controller.Extensions;
using Mobilize.Common.Controller.Interfaces;
using Mobilize.Common.Controller.Model;
using Mobilize.Common.TelemetryMonitor;
using Mobilize.Common.TelemetryMonitor.Interfaces;
using Mobilize.Common.Utils.LoggerUtils;
using Snowflake.SnowConvert.Contracts.Telemetry;

namespace Mobilize.Common.Controller.Telemetry;

public class ControllerMonitor : Mobilize.Common.Controller.Interfaces.IControllerMonitor, IDisposable
{
	private readonly ITelemetryService telemetryService;

	private readonly ExecutionDataEnvironment environmentData;

	private bool executionFinished;

	private ITelemetryEventDescriptor telemetryEventDescriptor;

	public bool IsTelemetryEnabled
	{
		get
		{
			return telemetryService.IsTelemetryEnabled;
		}
		set
		{
			telemetryService.IsTelemetryEnabled = value;
		}
	}

	public ControllerMonitor(string instrumentationKey, string telemetryApiUrl, ExecutionDataEnvironment environmentData, CodeProcessorDescriptor codeProcessor, bool isTelemetryEnabled, ILogger logger = null, ITelemetryEventDescriptor telemetryEventDescriptor = null)
	{
		try
		{
			this.environmentData = environmentData;
			string name = codeProcessor.Name;
			TelemetryConfiguration config = new TelemetryConfiguration(name, instrumentationKey, telemetryApiUrl, null, null, logger)
			{
				PathForLocalStorage = ControllerSettings.GenerateMainPathForAppTelemetry(),
				IsTelemetryEnabled = isTelemetryEnabled
			};
			string sessionId = this.environmentData.SessionId.ToString();
			telemetryService = new TelemetryService(sessionId, new TelemetryClient(sessionId, config, logger), new Dictionary<string, string>
			{
				{ "Product", name },
				{ "OS", environmentData.OS },
				{ "OSVersion", environmentData.OSVersion }
			});
			this.telemetryEventDescriptor = telemetryEventDescriptor;
		}
		catch (UnauthorizedAccessException)
		{
			Console.Error.WriteLine("telemetryDataDirectoryNoAvailable:" + ControllerSettings.GetSupportFolderPath());
		}
	}

	public ControllerMonitor(ExecutionDataEnvironment environmentData, ITelemetryService telemetryService, CodeProcessorDescriptor codeProcessor, bool isTelemetryEnabled, ITelemetryEventDescriptor telemetryEventDescriptor)
	{
		this.environmentData = environmentData;
		this.telemetryService = telemetryService;
		this.telemetryService.IsTelemetryEnabled = isTelemetryEnabled;
		this.telemetryEventDescriptor = telemetryEventDescriptor;
	}

	public void ReportRequestExecutionEvent(string codeProcessorExecutionId, CodeProcessorDescriptor codeProcessorProductDescriptor)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		try
		{
			dictionary.Add("Execution id", codeProcessorExecutionId);
			dictionary.Add("Code processor name", codeProcessorProductDescriptor.Name);
			dictionary.Add("Code processor version", codeProcessorProductDescriptor.Version);
			telemetryEventDescriptor.UpdateState("Request Execution", dictionary);
			telemetryService.TrackEvent("Request Execution", dictionary);
		}
		catch (Exception ex)
		{
			dictionary.Add("Error Message", ex.Message);
			telemetryEventDescriptor.UpdateState("Request Execution Failed", dictionary);
			telemetryService.TrackEvent("Request Execution Failed", dictionary);
			telemetryService.TrackException(ex, dictionary);
		}
	}

	public void ReportExecutionStartedEvent(string codeProcessorExecutionId, CodeProcessorDescriptor codeProcessorWorkerDescriptor)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			{ "Execution id", codeProcessorExecutionId },
			{ "Code processor worker name", codeProcessorWorkerDescriptor.Name },
			{ "Code processor worker version", codeProcessorWorkerDescriptor.Version }
		};
		telemetryEventDescriptor.UpdateState("Execution started", dictionary);
		telemetryService.TrackEvent("Execution started", dictionary);
	}

	public void ReportExecutionFinishedEvent(string codeProcessorExecutionId, CodeProcessorDescriptor codeProcessorWorkerDescriptor, float totalExecutionTime, ExecutionStatus executionStatus)
	{
		if (!executionFinished)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>
			{
				{ "Execution id", codeProcessorExecutionId },
				{
					"State",
					executionStatus.FinalResult.ToString()
				}
			};
			if (executionStatus.exceptionReport != null)
			{
				dictionary.Add("Execution exception", executionStatus.exceptionReport.Message);
			}
			dictionary.Add("Elapsed time", Convert.ToString(totalExecutionTime / 1000f, CultureInfo.InvariantCulture));
			telemetryEventDescriptor.UpdateState("Execution finalized", dictionary);
			telemetryService.TrackEvent("Execution finalized", dictionary);
			executionFinished = true;
			Task.Run(delegate
			{
				telemetryService.Flush();
			});
		}
	}

	public void ReportLicenseValidationEvent(string codeProcessorExecutionId, string licenseKey, bool wasSuccessful, string errorMessage = null)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			{ "Execution id", codeProcessorExecutionId },
			{ "License key", licenseKey },
			{
				"License validation result",
				Convert.ToString(wasSuccessful)
			}
		};
		if (!string.IsNullOrEmpty(errorMessage))
		{
			dictionary.Add("License message", errorMessage);
		}
		telemetryEventDescriptor.UpdateState("License validation", dictionary);
		telemetryService.TrackEvent("License validation", dictionary);
	}

	public void ReportLicenseActivationEvent(string codeProcessorExecutionId, string licenseKey, bool wasSuccessful, string errorMessage = null)
	{
		ReportLicenseActivationEvent(codeProcessorExecutionId, "License Key", licenseKey, wasSuccessful, errorMessage);
	}

	public void ReportLicenseActivationFromPathEvent(string codeProcessorExecutionId, string licensePath, bool wasSuccessful, string errorMessage = null)
	{
		ReportLicenseActivationEvent(codeProcessorExecutionId, "License File Path", licensePath, wasSuccessful, errorMessage);
	}

	private void ReportLicenseActivationEvent(string codeProcessorExecutionId, string licenseDataType, string licenseData, bool wasSuccessful, string errorMessage = null)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			{ "Execution id", codeProcessorExecutionId },
			{ licenseDataType, licenseData },
			{
				"License change result",
				Convert.ToString(wasSuccessful)
			}
		};
		if (!string.IsNullOrEmpty(errorMessage))
		{
			dictionary.Add("License message", errorMessage);
		}
		telemetryEventDescriptor.UpdateState("License activation", dictionary);
		telemetryService.TrackEvent("License activation", dictionary);
	}

	public void ReportLicenseDataEvent(string codeProcessorExecutionId, ILicenseModel data)
	{
		telemetryEventDescriptor.UpdateState("License data", data.GetFriendlyRestrictions());
		telemetryService.TrackEvent("License data", data.GetFriendlyRestrictions());
	}

	public void ReportParametersValidationEvent(string codeProcessorExecutionId, bool wasSuccessful, string requestedExecutionMode, Dictionary<string, string> additionalParameters, string errorMessage = null)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			{ "Execution id", codeProcessorExecutionId },
			{ "Execution mode", requestedExecutionMode },
			{
				"Parameters validation result",
				wasSuccessful.ToString()
			}
		};
		if (!string.IsNullOrEmpty(errorMessage))
		{
			dictionary.Add("Error message", errorMessage);
		}
		foreach (KeyValuePair<string, string> additionalParameter in additionalParameters)
		{
			dictionary[additionalParameter.Key] = additionalParameter.Value;
		}
		telemetryEventDescriptor.UpdateState("Parameters validation", dictionary);
		telemetryService.TrackEvent("Parameters validation", dictionary);
	}

	public void ReportCodeMetricsEvent(string codeProcessorExecutionId, CodeDescriptor codeDescriptor)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			{ "Execution id", codeProcessorExecutionId },
			{
				"Total units",
				codeDescriptor.Units.ToString()
			},
			{
				"Total file bytes",
				codeDescriptor.AllFileBytes.ToString()
			},
			{ "Unit type", codeDescriptor.UnitsType },
			{
				"Projects count",
				codeDescriptor.ProjectDescriptors.Count().ToString()
			}
		};
		telemetryEventDescriptor.UpdateState("Code metrics", dictionary);
		telemetryService.TrackEvent("Code metrics", dictionary);
	}

	public void ReportErrorEvent(string codeProcessorExecutionId, Exception exception, string details = null)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (!string.IsNullOrEmpty(codeProcessorExecutionId))
		{
			dictionary.Add("Execution id", codeProcessorExecutionId);
		}
		if (!string.IsNullOrEmpty(details))
		{
			dictionary.Add("Error details", details);
		}
		telemetryService.TrackException(exception, dictionary);
	}

	public void ReportErrorEvent(Exception exception, string details = null)
	{
		ReportErrorEvent(string.Empty, exception, details);
	}

	public void ReportAssessmentUploadBeginning()
	{
		telemetryEventDescriptor.UpdateState("Starting assessment upload", new Dictionary<string, string>());
		telemetryService.TrackEvent("Starting assessment upload", new Dictionary<string, string>());
	}

	public void ReportAssessmentUploadResults(UploaderResult result, string error = null)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string> { 
		{
			"Result",
			result.ToString()
		} };
		if (error != null)
		{
			dictionary["Error"] = error;
		}
		telemetryEventDescriptor.UpdateState("Finished assessment upload", dictionary);
		telemetryService.TrackEvent("Finished assessment upload", dictionary);
	}

	public Dictionary<string, string> CollectSessionData(CodeProcessorDescriptor codeProcessor)
	{
		MemoryMetrics memoryMetrics = GetMemoryMetrics();
		return new Dictionary<string, string>
		{
			{ "Entry assembly", environmentData.EntryAssemblyName },
			{ "Entry assembly version", environmentData.EntryAssemblyVersion },
			{ "Controller version", environmentData.ControllerVersion },
			{ "Operating system", environmentData.OS },
			{ "Operating system version", environmentData.OSVersion },
			{ "Code Processor version", codeProcessor.Version },
			{ "Code processor name", codeProcessor.Name },
			{
				"Computer name",
				Environment.MachineName
			},
			{
				"System CPU",
				RuntimeInformation.ProcessArchitecture.ToString()
			},
			{
				"Run as admin",
				IsAdmin().ToString()
			},
			{
				"Total memory",
				memoryMetrics.Total.ToString(CultureInfo.InvariantCulture)
			},
			{
				"Memory used",
				memoryMetrics.Used.ToString(CultureInfo.InvariantCulture)
			},
			{
				"Memory free",
				memoryMetrics.Free.ToString(CultureInfo.InvariantCulture)
			}
		};
	}

	public void ReportFingerprintEvent(string codeProcessorExecutionId, string fingerprint)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			{ "Execution id", codeProcessorExecutionId },
			{
				"Fingerprint",
				fingerprint.ToLower()
			}
		};
		telemetryEventDescriptor.UpdateState("Fingerprint of the input code", dictionary);
		telemetryService.TrackEvent("Fingerprint of the input code", dictionary);
	}

	public void ReportChangeActiveCodeProcessor(string codeProcessorName)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("CodeProcessorName", codeProcessorName);
		telemetryEventDescriptor.UpdateState("Set Code Processor", dictionary);
		telemetryService.TrackEvent("Set Code Processor", dictionary);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		EndSession();
	}

	private void EndSession()
	{
		telemetryService.Dispose();
	}

	private static MemoryMetrics GetMemoryMetrics()
	{
		MemoryMetricClient memoryMetricClient = new MemoryMetricClient();
		try
		{
			return memoryMetricClient.GetMetrics();
		}
		catch
		{
			return new MemoryMetrics();
		}
	}

	private static bool IsAdmin()
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			return new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);
		}
		return false;
	}
}
