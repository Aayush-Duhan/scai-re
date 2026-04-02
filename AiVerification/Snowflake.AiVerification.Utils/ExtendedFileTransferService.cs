using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Snowflake.AiVerification.Interfaces;
using Snowflake.AiVerification.Models;
using Snowflake.DataMigrator.Core.DbExecutors;
using Snowflake.DataMigrator.Core.Infrastructure.Dtos;
using Snowflake.SnowConvertDesktop.Common.Utils;

namespace Snowflake.AiVerification.Utils;

public class ExtendedFileTransferService(IDbExecutor dbExecutor) : IExtendedFileTransferService
{
	private const string SuccessResultFromPutCommand = "UPLOADED";

	private const string ResultStatusKey = "ResultStatus";

	private const string SuccessResultFromGetCommand = "DOWNLOADED";

	private const string ErrorDetailsKey = "ErrorDetails";

	private const int DefaultParallelSettingForUploads = 10;

	private const int MaxParallelConnectionToUseForUploads = 5;

	public async Task GetFileAsync(SnowflakeIdentifier sourceStageIdentifier, string sourceFilePath, string targetDirectoryPath, int retries = 2)
	{
		string getCommand = $"GET '{sourceStageIdentifier.AsIdentifierForStage}/{sourceFilePath}' '{FormatPath(targetDirectoryPath)}'";
		await ErrorManagement.Retry(async delegate
		{
			Directory.CreateDirectory(targetDirectoryPath);
			return CheckResultFromGet(await dbExecutor.ExecuteQuery(getCommand));
		}, retries + 1);
	}

	private static bool CheckResultFromGet(List<Dictionary<string, object?>> results)
	{
		if (results.Count == 0)
		{
			return false;
		}
		foreach (Dictionary<string, object> result in results)
		{
			result.TryGetValue("ResultStatus", out var value);
			result.TryGetValue("ErrorDetails", out var value2);
			if (value?.ToString() != "DOWNLOADED" && value2 != null)
			{
				return false;
			}
		}
		return true;
	}

	public async Task PutFileAsync(string sourceFilePath, SnowflakeIdentifier targetStageIdentifier, string targetDirectoryPath, int retries = 2)
	{
		string putCommand = $"PUT '{FormatPath(sourceFilePath)}' '{targetStageIdentifier.AsIdentifierForStage}/{FileSystemUtils.FormatStagePathFragment(targetDirectoryPath)}/' AUTO_COMPRESS=FALSE OVERWRITE=TRUE";
		await ErrorManagement.Retry(async delegate
		{
			List<SnowflakePutResponseDto> source = ProcessPutResults(await dbExecutor.ExecuteQuery(putCommand));
			if (source.Any((SnowflakePutResponseDto r) => r.ResultStatus != "UPLOADED"))
			{
				string text = source.FirstOrDefault((SnowflakePutResponseDto r) => r.ErrorDetails != null)?.ErrorDetails;
				throw new Exception("PUT command failed. Error: " + text);
			}
			return true;
		}, retries + 1);
	}

	public async Task PutDirectoryAsync(string sourceDirectoryPath, SnowflakeIdentifier targetStage, string targetDirectoryPath, Predicate<string>? filter = null, int retries = 2)
	{
		ConcurrentQueue<Func<Task>> subTasks = new ConcurrentQueue<Func<Task>>(CreateSubTasksForPuttingDirectory(sourceDirectoryPath, targetStage, targetDirectoryPath, filter));
		List<Task> list = new List<Task>();
		for (int i = 0; i < 5; i++)
		{
			list.Add(ConsumeAsync());
		}
		await Task.WhenAll(list);
		async Task ConsumeAsync()
		{
			Func<Task> result;
			while (subTasks.TryDequeue(out result))
			{
				await result();
			}
		}
	}

	private IEnumerable<Func<Task>> CreateSubTasksForPuttingDirectory(string sourceDirectoryPath, SnowflakeIdentifier targetStage, string targetDirectoryPath, Predicate<string>? filter = null, int retries = 2)
	{
		bool hasSubdirectories = false;
		foreach (string item in Directory.EnumerateDirectories(sourceDirectoryPath))
		{
			hasSubdirectories = true;
			string relativePath = Path.GetRelativePath(sourceDirectoryPath, item);
			string targetDirectoryPath2 = Path.Combine(targetDirectoryPath, relativePath);
			IEnumerable<Func<Task>> enumerable = CreateSubTasksForPuttingDirectory(item, targetStage, targetDirectoryPath2, filter);
			foreach (Func<Task> item2 in enumerable)
			{
				yield return item2;
			}
		}
		string[] array = Directory.EnumerateFiles(sourceDirectoryPath).ToArray();
		string[] array2 = ((filter == null) ? array : array.Where((string filePath) => filter(filePath)).ToArray());
		bool flag = array2.Length < array.Length;
		if (hasSubdirectories || flag)
		{
			string[] array3 = array2;
			foreach (string sourceFilePath in array3)
			{
				yield return () => PutFileAsync(sourceFilePath, targetStage, targetDirectoryPath, retries);
			}
		}
		else
		{
			yield return () => PutFlatDirectoryAsync(sourceDirectoryPath, targetStage, targetDirectoryPath, retries);
		}
	}

	private async Task PutFlatDirectoryAsync(string sourceDirectoryPath, SnowflakeIdentifier targetStage, string targetDirectoryPath, int retries = 2)
	{
		if (!Directory.Exists(sourceDirectoryPath))
		{
			throw new DirectoryNotFoundException("Directory not found: " + sourceDirectoryPath);
		}
		if (Directory.GetFiles(sourceDirectoryPath).Length == 0)
		{
			return;
		}
		string text = FormatPath(sourceDirectoryPath);
		string wildcardPath = text + "/*";
		await ErrorManagement.Retry(async delegate
		{
			string sql = $"PUT '{wildcardPath}' '{targetStage.AsIdentifierForStage}/{FileSystemUtils.FormatStagePathFragment(targetDirectoryPath)}/' " + "AUTO_COMPRESS=FALSE OVERWRITE=TRUE " + $"PARALLEL={10}";
			List<SnowflakePutResponseDto> source = ProcessPutResults(await dbExecutor.ExecuteQuery(sql));
			if (source.Any((SnowflakePutResponseDto r) => r.ResultStatus != "UPLOADED"))
			{
				string text2 = source.FirstOrDefault((SnowflakePutResponseDto r) => r.ErrorDetails != null)?.ErrorDetails;
				throw new Exception("PUT command failed. Error: " + text2);
			}
			return true;
		}, retries + 1);
	}

	private static List<SnowflakePutResponseDto> ProcessPutResults(List<Dictionary<string, object?>> results)
	{
		List<SnowflakePutResponseDto> list = new List<SnowflakePutResponseDto>();
		list.AddRange(results.Select((Dictionary<string, object> r) => new SnowflakePutResponseDto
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
		return list;
	}

	private static string FormatPath(string path)
	{
		string text = path.Replace("\\", "/");
		return "file://" + text;
	}
}
