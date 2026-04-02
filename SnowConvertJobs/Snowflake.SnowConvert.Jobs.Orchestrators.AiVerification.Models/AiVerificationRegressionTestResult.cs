using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;

[Serializable]
[ExcludeFromCodeCoverage]
public class AiVerificationRegressionTestResult
{
	public const string PendingOutcome = "PENDING";

	public const string FailedOutcome = "TEST_REPAIR_FAILURE";

	public const string FailedToVerifyOutcome = "TEST_GENERATION_FAILURE";

	[JsonProperty(PropertyName = "id")]
	public string Id { get; set; } = Guid.NewGuid().ToString();

	[JsonProperty(PropertyName = "sourceUnitTest")]
	public AiVerificationUnitTestResult? SourceUnitTest { get; set; }

	[JsonProperty(PropertyName = "targetUnitTest")]
	public AiVerificationUnitTestResult? TargetUnitTest { get; set; }

	[JsonProperty(PropertyName = "fixedUnitTest")]
	public AiVerificationUnitTestResult? FixedUnitTest { get; set; }

	[JsonProperty(PropertyName = "targetTestComparison")]
	public AiVerificationTestComparisonResult? TargetTestComparison { get; set; }

	[JsonProperty(PropertyName = "repairedTestComparison")]
	public AiVerificationTestComparisonResult? RepairedTestComparison { get; set; }

	[JsonProperty(PropertyName = "targetTestComparisonExplanation")]
	public string? TargetTestComparisonExplanation { get; set; }

	[JsonProperty(PropertyName = "repairedTestComparisonExplanation")]
	public string? RepairedTestComparisonExplanation { get; set; }

	[JsonProperty(PropertyName = "outcome", Required = Required.Always)]
	public required string Outcome { get; set; }

	[JsonProperty(PropertyName = "comment")]
	public string? Comment { get; set; }

	public static AiVerificationRegressionTestResult CreatePendingRegressionTest()
	{
		return new AiVerificationRegressionTestResult
		{
			Outcome = "PENDING"
		};
	}

	public static AiVerificationRegressionTestResult CreateFailedRegressionTest()
	{
		return new AiVerificationRegressionTestResult
		{
			Outcome = "TEST_REPAIR_FAILURE"
		};
	}

	public static AiVerificationRegressionTestResult CreateCouldNotVerifyRegressionTest()
	{
		return new AiVerificationRegressionTestResult
		{
			Outcome = "TEST_GENERATION_FAILURE"
		};
	}

	public AiVerificationRegressionTestResult Clone()
	{
		return new AiVerificationRegressionTestResult
		{
			Id = Id,
			SourceUnitTest = SourceUnitTest?.Clone(),
			TargetUnitTest = TargetUnitTest?.Clone(),
			FixedUnitTest = FixedUnitTest?.Clone(),
			TargetTestComparison = TargetTestComparison?.Clone(),
			RepairedTestComparison = RepairedTestComparison?.Clone(),
			TargetTestComparisonExplanation = TargetTestComparisonExplanation,
			RepairedTestComparisonExplanation = RepairedTestComparisonExplanation,
			Outcome = Outcome,
			Comment = Comment
		};
	}
}
