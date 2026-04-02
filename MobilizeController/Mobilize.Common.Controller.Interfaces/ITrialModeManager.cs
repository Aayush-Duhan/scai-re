using System.Collections.Generic;
using Mobilize.Common.Controller.TrialMode;

namespace Mobilize.Common.Controller.Interfaces;

public interface ITrialModeManager
{
	byte[] TrialModePrivateKey { get; }

	bool ShouldEncryptedFilesBeGenerated { get; }

	string PipeName { get; }

	List<TrialModeObjectHeader>? GetObjectsIds(string inputPath, string outputPath, string reportsPath);

	TrialModeObject GetObject(string reportsPath, string objectId, string inputPath = "", string outputPath = "");
}
