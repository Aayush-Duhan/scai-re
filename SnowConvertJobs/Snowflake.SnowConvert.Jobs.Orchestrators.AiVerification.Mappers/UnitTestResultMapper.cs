using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models.Raw;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Utils;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Mappers;

public static class UnitTestResultMapper
{
	private const string PendingOutcome = "PENDING";

	public static AiVerificationUnitTestResult? MapUnitTestResultFromRaw(string testCodeFilePath, string executionResultsFilePath, RawUnitTest? rawUnitTest, ILogger? logger = null)
	{
		if (rawUnitTest == null)
		{
			logger?.LogDebug("rawUnitTest is null for path {Path} - skipping test file write", testCodeFilePath);
			return null;
		}
		logger?.LogDebug("Attempting to write test file to: {Path}", testCodeFilePath);
		try
		{
			WriteTestCodeToFile(testCodeFilePath, rawUnitTest);
			WriteExecutionResultsToFile(executionResultsFilePath, rawUnitTest);
			bool flag = File.Exists(testCodeFilePath);
			logger?.LogInformation("Wrote test files to {TestCodePath} (file exists: {Exists})", testCodeFilePath, flag);
		}
		catch (Exception ex)
		{
			logger?.LogError(ex, "Failed to write unit test files to {Path}: {Message}", testCodeFilePath, ex.Message);
		}
		return new AiVerificationUnitTestResult
		{
			TestCodePath = testCodeFilePath,
			ExecutionResultsPath = executionResultsFilePath,
			GenerationOutcome = (rawUnitTest.GenerationOutcome ?? "PENDING"),
			Comment = rawUnitTest.Comment
		};
	}

	private static void WriteTestCodeToFile(string testCodeFilePath, RawUnitTest rawUnitTest)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("-- Dependencies");
		stringBuilder.AppendLine();
		foreach (string item in rawUnitTest.Script.Dependencies ?? new List<string>())
		{
			stringBuilder.AppendLine(item);
			stringBuilder.AppendLine();
		}
		stringBuilder.AppendLine("-- Object");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine(rawUnitTest.Script.Object);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("-- Generated inserts");
		stringBuilder.AppendLine();
		foreach (string item2 in rawUnitTest.Script.Inserts ?? new List<string>())
		{
			stringBuilder.AppendLine(item2);
		}
		stringBuilder.AppendLine("-- Generated calls");
		stringBuilder.AppendLine();
		foreach (string item3 in rawUnitTest.Script.Calls ?? new List<string>())
		{
			stringBuilder.AppendLine(item3);
			stringBuilder.AppendLine();
		}
		FileSystemUtils.CreateParentDirectoryIfNotExists(testCodeFilePath);
		File.WriteAllText(testCodeFilePath, stringBuilder.ToString());
	}

	private static void WriteExecutionResultsToFile(string executionResultsFilePath, RawUnitTest rawUnitTest)
	{
		string contents = JsonConvert.SerializeObject(new AiVerificationUnitTestExecutionResult
		{
			Dependencies = UnwrapExecutionResults(rawUnitTest.ExecutionResults?.Dependencies),
			Objects = UnwrapExecutionResults(rawUnitTest.ExecutionResults?.Object),
			Inserts = UnwrapExecutionResults(rawUnitTest.ExecutionResults?.Inserts),
			Calls = UnwrapExecutionResults(rawUnitTest.ExecutionResults?.Calls)
		}, Formatting.Indented);
		FileSystemUtils.CreateParentDirectoryIfNotExists(executionResultsFilePath);
		File.WriteAllText(executionResultsFilePath, contents);
	}

	private static RawStatementExecutionResults[] UnwrapExecutionResults(List<RawStatementExecutionResults>? statementResults)
	{
		return statementResults?.ToArray() ?? Array.Empty<RawStatementExecutionResults>();
	}
}
