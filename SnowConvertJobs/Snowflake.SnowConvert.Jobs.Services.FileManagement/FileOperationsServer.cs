using System.Diagnostics.CodeAnalysis;
using Mobilize.Common.ElectronCGIAdapter;
using Newtonsoft.Json.Linq;
using Snowflake.SnowConvert.Jobs.Services.FileManagement.Models;

namespace Snowflake.SnowConvert.Jobs.Services.FileManagement;

[ExcludeFromCodeCoverage]
public class FileOperationsServer(IFileSystemService fileSystemService) : ICgiServer
{
	private static class Messages
	{
		public const string CopyDirectory = "copyDirectory";
	}

	public string Prefix => "file-operations";

	public void SubscribeConnection(IExecutionConnection connection)
	{
		SubscribeCopyDirectory(connection);
	}

	private void SubscribeCopyDirectory(IExecutionConnection connection)
	{
		connection.OnAsync("copyDirectory", async delegate(JObject parameters)
		{
			CopyOperationParams copyOperationParams = new CopyOperationParams
			{
				Source = (parameters["source"]?.Value<string>() ?? string.Empty),
				Destination = (parameters["destination"]?.Value<string>() ?? string.Empty),
				ExcludePath = parameters["excludePath"]?.Value<string>()
			};
			return await fileSystemService.CopyDirectoryAsync(copyOperationParams);
		});
	}
}
