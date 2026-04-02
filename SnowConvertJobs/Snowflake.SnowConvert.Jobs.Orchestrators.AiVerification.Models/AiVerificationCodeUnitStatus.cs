using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.InteropServices;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;

[Serializable]
[ExcludeFromCodeCoverage]
public class AiVerificationCodeUnitStatus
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
	public required List<AiVerificationRegressionTestResult> Tests { get; set; }

	[JsonProperty(PropertyName = "uiStatus")]
	public required string UiStatus { get; set; }

	public AiVerificationCodeUnitStatus Clone()
	{
		return new AiVerificationCodeUnitStatus
		{
			Id = Id,
			Type = Type,
			Timestamp = Timestamp,
			SourceCodePath = SourceCodePath,
			ConvertedCodePath = ConvertedCodePath,
			FixedCodePath = FixedCodePath,
			Tests = Tests.Select((AiVerificationRegressionTestResult t) => t.Clone()).ToList(),
			UiStatus = UiStatus
		};
	}

	public static AiVerificationCodeUnitStatus CreatePending(AiVerificationCodeUnit codeUnit, DateTime timestamp)
	{
		return new AiVerificationCodeUnitStatus
		{
			Id = codeUnit.Id,
			Type = codeUnit.Type,
			Timestamp = timestamp,
			SourceCodePath = null,
			ConvertedCodePath = null,
			FixedCodePath = null,
			Tests = new List<AiVerificationRegressionTestResult>(),
			UiStatus = "PENDING"
		};
	}

	public static AiVerificationCodeUnitStatus CreatePendingCodeUnitStatus(string id, string type, DateTime timestamp, string? sourceCodePath = null, string? convertedCodePath = null)
	{
		return CreateBaseStatus(id, type, timestamp, "PENDING", AiVerificationRegressionTestResult.CreatePendingRegressionTest(), sourceCodePath, convertedCodePath);
	}

	public static AiVerificationCodeUnitStatus CreateInProgressCodeUnitStatus(string id, string type, DateTime timestamp, string? sourceCodePath = null, string? convertedCodePath = null)
	{
		return CreateBaseStatus(id, type, timestamp, "IN_PROGRESS", AiVerificationRegressionTestResult.CreatePendingRegressionTest(), sourceCodePath, convertedCodePath);
	}

	public static AiVerificationCodeUnitStatus CreateFailedCodeUnitStatus(string id, string type, DateTime timestamp, string? sourceCodePath = null, string? convertedCodePath = null)
	{
		return CreateBaseStatus(id, type, timestamp, "COULD_NOT_BE_PROCESSED", AiVerificationRegressionTestResult.CreateFailedRegressionTest(), sourceCodePath, convertedCodePath);
	}

	public static AiVerificationCodeUnitStatus CreateCouldNotVerifyCodeUnitsStatus(string id, string type, DateTime timestamp, string? sourceCodePath = null, string? convertedCodePath = null)
	{
		return CreateBaseStatus(id, type, timestamp, "COULD_NOT_BE_PROCESSED", AiVerificationRegressionTestResult.CreateCouldNotVerifyRegressionTest(), sourceCodePath, convertedCodePath);
	}

	private static AiVerificationCodeUnitStatus CreateBaseStatus(string id, string type, DateTime timestamp, string uiStatus, AiVerificationRegressionTestResult testResult, string? sourceCodePath = null, string? convertedCodePath = null)
	{
		AiVerificationCodeUnitStatus obj = new AiVerificationCodeUnitStatus
		{
			Id = id,
			Type = type,
			Timestamp = timestamp,
			SourceCodePath = sourceCodePath,
			ConvertedCodePath = convertedCodePath
		};
		int num = 1;
		List<AiVerificationRegressionTestResult> list = new List<AiVerificationRegressionTestResult>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<AiVerificationRegressionTestResult> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = testResult;
		obj.Tests = list;
		obj.UiStatus = uiStatus;
		return obj;
	}
}
