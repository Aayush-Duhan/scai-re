using System;
using System.Threading.Tasks;
using Snowflake.AiVerification.Models;

namespace Snowflake.AiVerification.Interfaces;

public interface IExtendedFileTransferService
{
	Task GetFileAsync(SnowflakeIdentifier sourceStageIdentifier, string sourceFilePath, string targetDirectoryPath, int retries = 2);

	Task PutFileAsync(string sourceFilePath, SnowflakeIdentifier targetStageIdentifier, string targetDirectoryPath, int retries = 2);

	Task PutDirectoryAsync(string sourceDirectoryPath, SnowflakeIdentifier targetStage, string targetDirectoryPath, Predicate<string>? filter = null, int retries = 2);
}
