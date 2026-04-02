using System;
using System.Threading.Tasks;
using Snowflake.SnowConvert.Databases.Snowflake.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Services.Interfaces;

public interface IExtendedFileTransferService
{
	Task GetFileAsync(SnowflakeIdentifier sourceStageIdentifier, string sourceFilePath, string targetDirectoryPath, int retries = 2);

	Task GetDirectoryAsync(SnowflakeIdentifier sourceStageIdentifier, string sourceDirectoryPath, string targetDirectoryPath, int retries = 2);

	Task PutFileAsync(string sourceFilePath, SnowflakeIdentifier targetStageIdentifier, string targetDirectoryPath, int retries = 2);

	Task PutDirectoryAsync(string sourceDirectoryPath, SnowflakeIdentifier targetStage, string targetDirectoryPath, Predicate<string>? filter = null, int retries = 2);
}
