using System;
using Newtonsoft.Json;

namespace Snowflake.AiVerification.Models.Status;

[Serializable]
public class RegressionTestResult
{
	public const string PendingOutcome = "PENDING";

	public const string FailedOutcome = "TEST_REPAIR_FAILURE";

	public const string FailedToVerifyOutcome = "TEST_GENERATION_FAILURE";

	[JsonProperty(PropertyName = "id")]
	public string Id { get; set; } = Guid.NewGuid().ToString();

	[JsonProperty(PropertyName = "sourceUnitTest")]
	public UnitTestResult? SourceUnitTest { get; set; }

	[JsonProperty(PropertyName = "targetUnitTest")]
	public UnitTestResult? TargetUnitTest { get; set; }

	[JsonProperty(PropertyName = "fixedUnitTest")]
	public UnitTestResult? FixedUnitTest { get; set; }

	[JsonProperty(PropertyName = "targetTestComparison")]
	public TestComparisonResult? TargetTestComparison { get; set; }

	[JsonProperty(PropertyName = "repairedTestComparison")]
	public TestComparisonResult? RepairedTestComparison { get; set; }

	[JsonProperty(PropertyName = "targetTestComparisonExplanation")]
	public string? TargetTestComparisonExplanation { get; set; }

	[JsonProperty(PropertyName = "repairedTestComparisonExplanation")]
	public string? RepairedTestComparisonExplanation { get; set; }

	[JsonProperty(PropertyName = "outcome", Required = Required.Always)]
	public required string Outcome { get; set; }

	[JsonProperty(PropertyName = "comment")]
	public string? Comment { get; set; }

	public static RegressionTestResult CreatePendingRegressionTest()
	{
		return new RegressionTestResult
		{
			Outcome = "PENDING"
		};
	}

	public static RegressionTestResult CreateFailedRegressionTest()
	{
		return new RegressionTestResult
		{
			Outcome = "TEST_REPAIR_FAILURE"
		};
	}

	public static RegressionTestResult CreateCouldNotVerifyRegressionTest()
	{
		return new RegressionTestResult
		{
			Outcome = "TEST_GENERATION_FAILURE"
		};
	}
}
