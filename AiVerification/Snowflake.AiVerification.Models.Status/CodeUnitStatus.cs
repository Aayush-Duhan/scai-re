using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Newtonsoft.Json;

namespace Snowflake.AiVerification.Models.Status;

[Serializable]
public class CodeUnitStatus
{
	[JsonProperty(PropertyName = "id", Required = Required.Always)]
	public required string Id { get; set; }

	[JsonProperty(PropertyName = "type", Required = Required.Always)]
	public required string Type { get; set; }

	[JsonProperty(PropertyName = "timestamp", Required = Required.Always)]
	public required DateTime Timestamp { get; set; }

	[JsonProperty(PropertyName = "sourceCodePath")]
	public string? SourceCodePath { get; set; }

	[JsonProperty(PropertyName = "convertedCodePath")]
	public string? ConvertedCodePath { get; set; }

	[JsonProperty(PropertyName = "fixedCodePath")]
	public string? FixedCodePath { get; set; }

	[JsonProperty(PropertyName = "tests")]
	public required List<RegressionTestResult> Tests { get; set; }

	[JsonProperty(PropertyName = "uiStatus")]
	public required string UiStatus { get; set; }

	public static CodeUnitStatus CreatePendingCodeUnitStatus(string id, string type, DateTime timestamp, string? sourceCodePath = null, string? convertedCodePath = null)
	{
		CodeUnitStatus obj = new CodeUnitStatus
		{
			Id = id,
			Type = type,
			Timestamp = timestamp,
			SourceCodePath = sourceCodePath,
			ConvertedCodePath = convertedCodePath
		};
		int num = 1;
		List<RegressionTestResult> list = new List<RegressionTestResult>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<RegressionTestResult> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = RegressionTestResult.CreatePendingRegressionTest();
		obj.Tests = list;
		obj.UiStatus = "PENDING";
		return obj;
	}

	public static CodeUnitStatus CreateFailedCodeUnitStatus(string id, string type, DateTime timestamp, string? sourceCodePath = null, string? convertedCodePath = null)
	{
		CodeUnitStatus obj = new CodeUnitStatus
		{
			Id = id,
			Type = type,
			Timestamp = timestamp,
			SourceCodePath = sourceCodePath,
			ConvertedCodePath = convertedCodePath
		};
		int num = 1;
		List<RegressionTestResult> list = new List<RegressionTestResult>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<RegressionTestResult> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = RegressionTestResult.CreateFailedRegressionTest();
		obj.Tests = list;
		obj.UiStatus = "COULD_NOT_BE_PROCESSED";
		return obj;
	}

	public static CodeUnitStatus CreateCouldNotVerifyCodeUnitsStatus(string id, string type, DateTime timestamp, string? sourceCodePath = null, string? convertedCodePath = null)
	{
		CodeUnitStatus obj = new CodeUnitStatus
		{
			Id = id,
			Type = type,
			Timestamp = timestamp,
			SourceCodePath = sourceCodePath,
			ConvertedCodePath = convertedCodePath
		};
		int num = 1;
		List<RegressionTestResult> list = new List<RegressionTestResult>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<RegressionTestResult> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = RegressionTestResult.CreateCouldNotVerifyRegressionTest();
		obj.Tests = list;
		obj.UiStatus = "COULD_NOT_BE_PROCESSED";
		return obj;
	}

	public static CodeUnitStatus CreateInProgressCodeUnitStatus(string id, string type, DateTime timestamp, string? sourceCodePath = null, string? convertedCodePath = null)
	{
		CodeUnitStatus obj = new CodeUnitStatus
		{
			Id = id,
			Type = type,
			Timestamp = timestamp,
			SourceCodePath = sourceCodePath,
			ConvertedCodePath = convertedCodePath
		};
		int num = 1;
		List<RegressionTestResult> list = new List<RegressionTestResult>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<RegressionTestResult> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = RegressionTestResult.CreatePendingRegressionTest();
		obj.Tests = list;
		obj.UiStatus = "IN_PROGRESS";
		return obj;
	}
}
