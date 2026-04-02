using System;
using System.IO;
using Mobilize.Common.AssessmentModel.Reader;
using Mobilize.Common.AssessmentModel.Writer;
using Mobilize.Common.Contracts.AssessmentModel;
using Mobilize.Common.Contracts.Controller;

namespace Mobilize.Common.Controller;

public class AssessmentModelManager
{
	public bool IsOutputFolderAvailable { get; set; }

	public string AssessmentModelOutputPath { get; }

	public IAssessmentModelWriter AssessmentModelWriter { get; }

	public IAssessmentModelReader AssessmentModelReader { get; }

	public AssessmentModelManager(ExecutionDataEnvironment executionDataEnvironment, IController controller, ControllerSettings controllerSettings)
	{
		AssessmentModelOutputPath = SetAssessmentModelOutputPath(controllerSettings);
		IsOutputFolderAvailable = true;
		try
		{
			if (!Directory.Exists(AssessmentModelOutputPath))
			{
				Directory.CreateDirectory(AssessmentModelOutputPath);
			}
		}
		catch (UnauthorizedAccessException)
		{
			IsOutputFolderAvailable = false;
		}
		if (IsOutputFolderAvailable)
		{
			AssessmentModelWriter = new AssessmentModelWriter(controller, executionDataEnvironment, AssessmentModelOutputPath);
			AssessmentModelReader = new AssessmentModelReader(AssessmentModelOutputPath);
		}
	}

	private static string SetAssessmentModelOutputPath(ControllerSettings controllerSettings)
	{
		return Path.Combine(controllerSettings.PathForSessionData, "AssessmentModel");
	}
}
