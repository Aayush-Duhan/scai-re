using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Snowflake.DataMigrator.Core.DbExecutors;
using Snowflake.DataMigrator.Core.Infrastructure.Dtos;
using Snowflake.DataMigrator.Core.Infrastructure.FileSystem;

namespace Snowflake.DataMigrator.Core.FileTransferServices;

public class SnowflakeStageFileTransferService([FromKeyedServices("snowflake")] IDbExecutor dbExecutor, IFileSystemService fileSystemService) : IFileTransferService
{
	private readonly string _successResultFromPutCommand = "UPLOADED";

	public async Task TransferFolderAsync(string folderPath, string destinationPath, string? filePattern = null, bool removeLocalAfterTransfer = true)
	{
		if (!fileSystemService.DirectoryExists(folderPath))
		{
			throw new DirectoryNotFoundException("Directory not found: " + folderPath);
		}
		string text = FormatPath(folderPath);
		string value = ((filePattern == null) ? (text + "/*.parquet") : (text + "/" + filePattern));
		string sql = $"PUT '{value}' @~/{destinationPath}/ AUTO_COMPRESS=TRUE OVERWRITE=TRUE";
		List<Dictionary<string, object>> source = await dbExecutor.ExecuteQuery(sql);
		List<SnowflakePutResponseDto> list = new List<SnowflakePutResponseDto>();
		list.AddRange(source.Select((Dictionary<string, object> r) => new SnowflakePutResponseDto
		{
			SourceFileName = (r["SourceFileName"]?.ToString() ?? string.Empty),
			DestinationFileName = (r["DestinationFileName"]?.ToString() ?? string.Empty),
			SourceFileSize = ((r["SourceFileSize"] != null) ? Convert.ToInt64(r["SourceFileSize"]) : 0),
			DestinationFileSize = ((r["DestinationFileSize"] != null) ? Convert.ToInt64(r["DestinationFileSize"]) : 0),
			SourceCompressionType = (r["SourceCompressionType"]?.ToString() ?? string.Empty),
			DestinationCompressionType = (r["DestinationCompressionType"]?.ToString() ?? string.Empty),
			ResultStatus = (r["ResultStatus"]?.ToString() ?? string.Empty),
			ErrorDetails = r["ErrorDetails"]?.ToString()
		}));
		if (removeLocalAfterTransfer)
		{
			list.ForEach(delegate(SnowflakePutResponseDto response)
			{
				fileSystemService.DeleteFile(Path.Combine(folderPath, response.SourceFileName));
			});
		}
		if (list.Any((SnowflakePutResponseDto r) => r.ResultStatus != _successResultFromPutCommand))
		{
			string text2 = list.FirstOrDefault((SnowflakePutResponseDto r) => r.ErrorDetails != null)?.ErrorDetails;
			throw new Exception("PUT command failed. Error: " + text2);
		}
	}

	private static string FormatPath(string path)
	{
		string text = path.Replace("\\", "/");
		if (Environment.OSVersion.Platform != PlatformID.Win32NT)
		{
			return "file:///" + text;
		}
		return "file://" + text;
	}
}
