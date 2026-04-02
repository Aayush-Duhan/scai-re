using Newtonsoft.Json.Linq;

namespace Mobilize.Common.Controller.Interfaces;

public interface IUploader
{
	bool HasPermissionToUploadAssessmentData { get; set; }

	UploaderResult Upload(string outputPath, string productExecutionId, string productName, string productVersion, ProjectData projectData, out string reason, string licenseId = "");

	bool GenerateDatasets(string outputPath, string catalogName, long catalogVersion, JObject configuration, out string jsonResponse);
}
