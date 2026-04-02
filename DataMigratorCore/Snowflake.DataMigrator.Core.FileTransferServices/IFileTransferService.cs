using System.Threading.Tasks;

namespace Snowflake.DataMigrator.Core.FileTransferServices;

public interface IFileTransferService
{
	Task TransferFolderAsync(string folderPath, string destinationPath, string? filePattern = null, bool removeLocalAfterTransfer = true);
}
