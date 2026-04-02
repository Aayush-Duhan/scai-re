using System;
using System.Collections.Generic;
using System.Linq;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Controller.Configuration;
using Mobilize.Common.Controller.Utilities;
using Mobilize.Product.Licensing.Manager.Interfaces.Cryptography;

namespace Mobilize.Common.Controller;

public class IsolationControllerSettings : ControllerSettings
{
	public List<IsolatedCodeProcessorFactory> IsolatedCodeProcessors { get; }

	public Func<List<ICodeProcessorWorker>>? AdditionalWorkersFactory { get; }

	public bool ExecuteAdditionalWorkersLast { get; }

	public IsolationControllerSettings(Guid sessionId, string instrumentationKey, ICodeProcessor initialCodeProcessor, List<IsolatedCodeProcessorFactory> isolatedCodeProcessors, string assessmentApiUri, string telemetryApiUri, string pipeName, bool hasPermissionToUploadTelemetryData, bool hasPermissionToUploadAssessmentData, IPublicKeySuite keySuite, Func<List<ICodeProcessorWorker>>? additionalWorkersFactory = null, LogConfiguration? logConfiguration = null, bool shouldEncryptedFilesBeGeneratedInAssessmentMode = false, IEnumerable<byte[]>? serializedDemoFingerprints = null, bool useSessionIdAsExecutionId = false, bool executeAdditionalWorkersLast = false)
		: base(sessionId, instrumentationKey, initialCodeProcessor, isolatedCodeProcessors.First().LicenseSettings, assessmentApiUri, telemetryApiUri, pipeName, keySuite, logConfiguration, hasPermissionToUploadTelemetryData, hasPermissionToUploadAssessmentData, shouldEncryptedFilesBeGeneratedInAssessmentMode, serializedDemoFingerprints, useSessionIdAsExecutionId)
	{
		IsolatedCodeProcessors = isolatedCodeProcessors;
		AdditionalWorkersFactory = additionalWorkersFactory;
		ExecuteAdditionalWorkersLast = executeAdditionalWorkersLast;
	}
}
