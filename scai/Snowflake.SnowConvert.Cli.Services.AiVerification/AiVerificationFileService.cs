using System;
using System.IO;
using Microsoft.Extensions.Logging;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Cli.Services.AiVerification;

public class AiVerificationFileService : IAiVerificationFileService
{
	private readonly ILogger<AiVerificationFileService> _logger;

	public AiVerificationFileService(ILogger<AiVerificationFileService> logger)
	{
		_logger = logger;
	}

	public Result AcceptFix(AiVerificationCodeUnitStatus codeUnit)
	{
		if (string.IsNullOrEmpty(codeUnit.FixedCodePath))
		{
			return Result.Failure("AIV9999", ("message", "Missing fixed code path for " + codeUnit.Id));
		}
		if (string.IsNullOrEmpty(codeUnit.ConvertedCodePath))
		{
			return Result.Failure("AIV9999", ("message", "Missing converted code path for " + codeUnit.Id));
		}
		string fullPath = Path.GetFullPath(codeUnit.FixedCodePath);
		string fullPath2 = Path.GetFullPath(codeUnit.ConvertedCodePath);
		if (!File.Exists(fullPath))
		{
			return Result.Failure("AIV9999", ("message", "Fixed code file not found: " + fullPath));
		}
		try
		{
			string directoryName = Path.GetDirectoryName(fullPath2);
			if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			File.Copy(fullPath, fullPath2, overwrite: true);
			_logger.LogDebug("Copied AI fix from {Source} to {Target}", fullPath, fullPath2);
			return Result.Success();
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Failed to copy fixed code for {CodeUnit}", codeUnit.Id);
			return Result.Failure("AIV9999", ("message", ex.Message));
		}
	}

	public bool FilesAreIdentical(string path1, string path2)
	{
		if (!File.Exists(path1) || !File.Exists(path2))
		{
			return false;
		}
		FileInfo fileInfo = new FileInfo(path1);
		FileInfo fileInfo2 = new FileInfo(path2);
		if (fileInfo.Length != fileInfo2.Length)
		{
			return false;
		}
		if (fileInfo.Length == 0L)
		{
			return true;
		}
		using FileStream fileStream = File.OpenRead(path1);
		using FileStream fileStream2 = File.OpenRead(path2);
		byte[] array = new byte[81920];
		byte[] array2 = new byte[81920];
		int num;
		while ((num = fileStream.Read(array, 0, array.Length)) > 0)
		{
			fileStream2.ReadExactly(array2, 0, num);
			if (!array.AsSpan(0, num).SequenceEqual(array2.AsSpan(0, num)))
			{
				return false;
			}
		}
		return true;
	}
}
