using System.Collections.Generic;
using System.Threading.Tasks;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeExtraction.Models;

namespace Snowflake.SnowConvert.Jobs.Services.FileManagement;

public interface IObjectDefinitionFileManager
{
	Task<ObjectFileResult> WriteObjectDefinitionToFileAsync(ObjectDefinitionInternalResult ddlInternalResult, string basePath, DbType dbType, bool includeUseDatabasePrefix = true);

	string GetExpectedFilePath(ObjectSelector selector, string basePath);

	Task EnsureDirectoryStructureAsync(string basePath);

	IEnumerable<string> GetUdfHelperFilePaths(string deploymentPath);
}
