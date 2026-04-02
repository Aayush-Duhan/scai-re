using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Mobilize.Common.Contracts.AssessmentModel;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Utils.LoggerUtils;
using Mobilize.Common.Utils.Progress;

namespace Snowflake.SnowConvert.Jobs.Controller;

[ExcludeFromCodeCoverage]
public class SnowConvertDesktopProduct : ICodeProcessor, ICodeProcessorProduct, ICodeProcessorWorker
{
	public string Name { get; } = "SnowConvertDesktop";

	public bool RequiresLicense { get; } = true;

	public IEnumerable<string> SupportedExtensions { get; } = new List<string>();

	public IProgressDescriptor? ProgressDescriptor { get; }

	public IProgressDescriptor ScopeValidationProgressDescriptor { get; }

	public ILogger? Logger { get; set; }

	public bool MustValidateScope => false;

	public bool IsAssessmentAutomaticallyUploaded { get; set; }

	public CodeDescriptor GetCodeDescriptor(string inputFolder)
	{
		throw new NotSupportedException();
	}

	public bool ValidateParameters(ProductExecutionParameters productExecutionParameters, ref string errorMessage)
	{
		return true;
	}

	public void Cancel()
	{
	}

	public CodeProcessorExecutionResult Execute(WorkerExecutionParameters workerExecutionParameters, ICodeModelWriter codeModelWriter, ICodeModelReader codeModelReader)
	{
		throw new NotSupportedException();
	}

	public IScopeValidationResult ValidateScope(WorkerExecutionParameters workerExecutionParameters)
	{
		throw new NotSupportedException();
	}
}
